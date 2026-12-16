using System;
using System.Collections.Generic;
using DG.Tweening;
using MoonlightTools.AudioSystem;
using UnityEngine;
using UnityEngine.InputSystem;

public class Hand : MonoBehaviour
{
    [Header("Components")] 
    [SerializeField] private Rigidbody2D rigidbody;
    [SerializeField] private List<Collider2D> colliders;
    [SerializeField] private SpriteRenderer frontRenderer;
    [SerializeField] private SpriteRenderer backRenderer;
    
    public HashSet<Jam> CollectedJams { get; } = new HashSet<Jam>();
    public event Action JamCollected;
    
    // ======== Unity Events ========

    private void Start()
    {
        SetAlpha(0f);
        CollectedJams.Clear();
        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            rigidbody.MovePosition(transform.position + Vector3.right * (-2f * Time.fixedDeltaTime));
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            rigidbody.MovePosition(transform.position + Vector3.right * (2f * Time.fixedDeltaTime));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Jam jam = collision.gameObject.GetComponentInParent<Jam>();
        if (jam != null)
        {
            CollectedJams.Add(jam);
            JamCollected?.Invoke();
            AudioManager.Instance.PlaySoundEffect("sfx_jam_splat_hand");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Jam jam = collision.gameObject.GetComponentInParent<Jam>();
        if (jam != null)
        {
            CollectedJams.Remove(jam);
            JamCollected?.Invoke();
        }
    }
    
    // ======== Appearance ========
    
    private void SetAlpha(float alpha)
    {
        Color c = Color.white;
        c.a = alpha;

        frontRenderer.color = c;
        backRenderer.color = c;
    }

    // ======== Show & Hide ========

    public void Show()
    {
        DOTween.To(() => frontRenderer.color.a, SetAlpha, 1f, 0.5f).OnComplete(() =>
        {
            foreach (Collider2D collider in colliders)
            {
                collider.enabled = true;
            }
        });
    }

    public void Hide()
    {
        List<Jam> jamToRemove = new List<Jam>(CollectedJams);
        foreach (Jam jam in jamToRemove)
        {
            jam.DespawnJam();
        }
        CollectedJams.Clear();
        JamCollected?.Invoke();
        
        foreach (Collider2D collider in colliders)
        {
            collider.enabled = false;
        }
        DOTween.To(() => frontRenderer.color.a, SetAlpha, 0f, 0.5f);
    }
}
