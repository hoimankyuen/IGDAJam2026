using System.Collections.Generic;
using MoonlightTools.MathTools;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/NewsLibrary", fileName = "new NewsLibrary")]
public class NewsLibrary : ScriptableObject
{
    public List<string> News;

    private readonly List<string> _runtimeNews = new List<string>();

    public string GetNext()
    {
        if (_runtimeNews.Count == 0)
        {
            _runtimeNews.AddRange(News);
            //_runtimeNews.Shuffle();
        }
        string result = _runtimeNews[0];
        _runtimeNews.RemoveAt(0);
        return result;
    }
}
