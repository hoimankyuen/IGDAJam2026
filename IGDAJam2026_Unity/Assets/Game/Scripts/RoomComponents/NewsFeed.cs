using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NewsFeed : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private TMP_Text text;

    [Header("Settings")]
    [SerializeField] private List<NewsLibrary> newsLibraries;
    [SerializeField] private int textCharacterCount;
    [SerializeField] private int textDotCount;
    [SerializeField] private int spacesBetweenNews;
    [SerializeField] private float textMoveSpeed; // per text dot

    private NewsLibrary _newsLibrary;
    
    private string _currentNews;
    private string _nextNews;
    private string _spaces;
    private int _characterOffset;
    private int _dotOffset;

    private float _lastMoveTime;
    
    // ======== Unity Messages ========

    private void Awake()
    {
        SetupSpaces();
        ResetNewsFeedAsDay(0);
    }
    
    private void Update()
    {
        AnimateText();
    }
    
    // ======== Resetting ========

    public void ResetNewsFeedAsDay(int day)
    {
        _newsLibrary = newsLibraries[day];
        SetupInitialNews();
    }
    
    // ======== Functionalities ========

    private void SetupSpaces()
    {
        _spaces = new string(' ', spacesBetweenNews);
    }
    
    private void SetupInitialNews()
    {
        _nextNews = _newsLibrary.GetNext();
        text.text = ReplaceAndRetrieveNews();
    }
    
    private int GetCurrentNewsLength()
    {
        return spacesBetweenNews + _currentNews.Length;
    }
    
    private string ReplaceAndRetrieveNews()
    {
        _currentNews = _nextNews;
        _nextNews = _newsLibrary.GetNext();
        return _spaces + _currentNews + _spaces + _nextNews;
    }
    
    // ======== Appearance ========

    private void AnimateText()
    {
        if (_newsLibrary == null)
            return;
        
        if (Time.time - _lastMoveTime < 1f / textMoveSpeed)
            return;

        _dotOffset++;
        if (_dotOffset >= textDotCount)
        {
            _dotOffset = 0;
            text.text = text.text[1..];
            
            _characterOffset++;
            if (_characterOffset >= GetCurrentNewsLength())
            {
                _characterOffset = 0;
                text.text = ReplaceAndRetrieveNews();
            }
        }
        float offset = _dotOffset * text.fontSize * 0.1f;
        text.rectTransform.anchoredPosition = new Vector2(-offset, 0);
        
        _lastMoveTime = Time.time;
    }
}
