using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;
using MoonlightTools.AudioSystem;

public class SpeechManager : MonoBehaviour
{
    [SerializeField] GameObject speechButtonPrefab;
    [SerializeField] Transform speechBubbleHolder;

    private List<Transform> speechBubbles = new List<Transform>();
    private Sequence _sequence;

    public void ShowSpeech(List<string> speech, string customerAudioName)
    {
        for (int i = 0; i < speech.Count; i++)
        {
            if (i >= speechBubbles.Count)
            {
                Transform speechBubble = Instantiate(speechButtonPrefab, speechBubbleHolder).transform;
                speechBubbles.Add(speechBubble);
            }

            speechBubbles[i].GetComponentInChildren<TextMeshProUGUI>().text = speech[i];
        }

        AnimateSpeech(speech, customerAudioName);
    }
    
    private void AnimateSpeech(List<string> speech, string customerAudioName)
    {
        if (_sequence != null) _sequence.Kill();
        _sequence = DOTween.Sequence();
        List<Transform> usedBubbles = new List<Transform>();

        for (int i = 0; i < speech.Count; i++)
        {
            Transform bubble = speechBubbles[i];
            Sequence show = DOTween.Sequence();

            TextMeshProUGUI text = bubble.GetComponentInChildren<TextMeshProUGUI>();
            CanvasGroup canvasGroup = bubble.GetComponent<CanvasGroup>();
            RectTransform rectTransform = bubble.GetComponent<RectTransform>();

            bubble.gameObject.SetActive(true);
            bubble.localPosition = new Vector3(0f, -rectTransform.rect.height / 2f * usedBubbles.Count, 0f);
            
            show.Insert(0, text.DOFade(1, 0.2f).From(0f));
            show.Insert(0, canvasGroup.DOFade(1, 0.2f).From(0f));
            show.Insert(0, bubble.DOScale(1.1f, 0.2f)
                .SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo));

            show.InsertCallback(0, () =>
            {
                int clipNumber = UnityEngine.Random.Range(1, 3);
                AudioManager.Instance.PlaySoundEffect($"vox_{customerAudioName}_0{clipNumber}");
                
                AudioManager.Instance.PlaySoundEffect("sfx_speech_bubble_pop");
            });

            foreach (Transform b in usedBubbles)
            {
                show.Insert(0, b.DOLocalMoveY(b.position.y + rectTransform.rect.height / 2f, 0.3f)
                    .SetRelative().SetEase(Ease.InOutQuad));
            }

            usedBubbles.Add(bubble);

            _sequence.Append(show);
            _sequence.AppendInterval(2.5f);
        }
    }

    public void HideSpeech()
    {
        foreach (Transform t in speechBubbles)
        {
            t.gameObject.SetActive(false);
            t.position = Vector3.zero;
        }
    }
}
