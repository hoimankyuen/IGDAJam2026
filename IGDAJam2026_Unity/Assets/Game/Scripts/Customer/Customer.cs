using System.Collections;
using DG.Tweening;
using MoonlightTools.AudioSystem;
using UnityEngine;

public class Customer : MonoBehaviour
{
    [Header("Components")] 
    [SerializeField] private SpriteRenderer headRenderer;
    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private SpriteRenderer eyeRenderer;
    [SerializeField] private SpriteRenderer hairFrontRenderer;
    [SerializeField] private SpriteRenderer hairBackRenderer;
    [SerializeField] private SpriteRenderer accessoryRenderer;

    [Header("Settings")] 
    [SerializeField] private CustomerAppearanceData appearanceData;
    [SerializeField] private float queuePositionXOffset;
    [SerializeField] private float queuePositionScaleOffset;
        
    public RequestData RequestData { get; private set; }
    
    private CustomerManager _manager;
    
    private Vector3 _startingPosition;
    private Vector3 _startingScale;
    private int _queuePosition;
    
    // ======== Unity Events ========

    private void Start()
    {
    }

    // ======== Appearance ========

    private void RandomiseAppearance()
    {
        AppearanceResult result = appearanceData.GetRandomisedAppearance();

        headRenderer.sprite = result.Head;
        headRenderer.enabled = result.Head != null;

        bodyRenderer.sprite = result.Body;
        bodyRenderer.enabled = result.Body != null;

        eyeRenderer.sprite = result.Eye;
        eyeRenderer.enabled = result.Eye != null;

        hairFrontRenderer.sprite = result.HairFront;
        hairFrontRenderer.enabled = result.HairFront != null;

        hairBackRenderer.sprite = result.HairBack;
        hairBackRenderer.enabled = result.HairFront != null && result.HairBack != null;

        accessoryRenderer.sprite = result.Accessory;
        accessoryRenderer.enabled = result.Accessory != null;
    }

    private void SetAlpha(float alpha)
    {
        Color c = Color.white;
        c.a = alpha;

        headRenderer.color = c;
        bodyRenderer.color = c;
        eyeRenderer.color = c;
        hairFrontRenderer.color = c;
        hairBackRenderer.color = c;
        accessoryRenderer.color = c;
    }

    // ======== Functionalities ========

    public void Setup(CustomerManager manager, Vector3 position, Vector3 scale,  RequestData requestData, bool randomise)
    {
        _manager = manager;
        _startingPosition = position;
        _startingScale = scale;

        this.RequestData = requestData;
        
        if (randomise)
        {
            RandomiseAppearance();
        }
    }

    private Vector3 GetPositionForQueuePosition(int position)
    {
        return _startingPosition + Vector3.right * (queuePositionXOffset * position) + Vector3.forward * position;
    }

    private Vector3 GetScaleForQueuePosition(int position)
    {
        return _startingScale + Vector3.one * (queuePositionScaleOffset * position);
    }
    
    public void EnterQueue(int enterPosition)
    {
        _queuePosition = enterPosition;
        SetAlpha(0f);
        transform.position = GetPositionForQueuePosition(_queuePosition);
        transform.localScale = GetScaleForQueuePosition(_queuePosition);
        DOTween.To(() => headRenderer.color.a, SetAlpha, 1f, 0.75f);

    }
    
    public void MoveForward()
    {
        _queuePosition--;
        transform.DOJump(GetPositionForQueuePosition(_queuePosition), 0.25f, 4, 1.5f).PrependInterval(0.2f * _queuePosition);
        transform.DOScale(GetScaleForQueuePosition(_queuePosition), 1.5f).OnComplete(() =>
        {
            if (_queuePosition == 0)
            {
                if (!RequestData.IsDialogueOnly)
                {
                    _manager.ShowHand();
                }
                _manager.ShowSpeech(RequestData.Dialogue, RequestData.AssociatedCustomerAudioName);
                
                if (RequestData.IsDialogueOnly)
                {
                    StartCoroutine(WaitForDialogueOnly());
                }
            }
        });
        
        AudioManager.Instance.PlaySoundEffect("sfx_customer_step");
    }

    private IEnumerator WaitForDialogueOnly()
    {
        yield return new WaitForSeconds(RequestData.DialogueOnlyWait);
        _manager.ExitFirstCustomer();
    }
    
    public void ExitQueue()
    {
        if (_queuePosition == 0)
        {
            if (!RequestData.IsDialogueOnly)
            {
                _manager.HideHand();
            }
            _manager.HideSpeech();
        }
        
        transform.DOJump(_startingPosition + Vector3.right * -5f, 0.25f, 4, 1.5f);
        DOTween.To(() => headRenderer.color.a, SetAlpha, 0f, 1.5f).OnComplete(() =>
        {
            Destroy(gameObject);
        });

        AudioManager.Instance.PlaySoundEffect("sfx_customer_step");

    }
}
