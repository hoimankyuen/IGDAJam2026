using UnityEngine;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class SpeechManager : MonoBehaviour
{
    [SerializeField] GameObject speechButtonPrefab;
    [SerializeField] Transform speechBubbleHolder;

    private List<Transform> speechBubbles = new List<Transform>();
    private Sequence _sequence;

    public void ShowSpeech(List<string> speech)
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

        AnimateSpeech(speech);
    }

    private void AnimateSpeech(List<string> speech)
    {
        if (_sequence != null) _sequence.Kill();
        _sequence = DOTween.Sequence();
        List<Transform> usedBubbles = new List<Transform>();

        for (int i = 0; i < speech.Count; i++)
        {
            Transform bubble = speechBubbles[i];
            Sequence show = DOTween.Sequence();

            TextMeshProUGUI text = bubble.GetComponentInChildren<TextMeshProUGUI>();
            Image img = bubble.GetComponentInChildren<Image>();
            RectTransform imgRect = img.GetComponent<RectTransform>();

            bubble.gameObject.SetActive(true);
            bubble.localPosition = Vector3.zero;

            int bubbleIndex = bubble.GetSiblingIndex() - 1;

            show.Insert(0, text.DOFade(1, 0.2f).From(0f));
            show.Insert(0, img.DOFade(1, 0.2f).From(0f));
            show.Insert(0, bubble.DOScale(1.1f, 0.2f)
                .SetEase(Ease.InOutSine).SetLoops(2, LoopType.Yoyo));

            foreach (Transform b in usedBubbles)
            {
                show.Insert(0, b.DOLocalMoveY(b.position.y + imgRect.rect.height, 0.3f)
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
