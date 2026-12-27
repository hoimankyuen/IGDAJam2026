using TMPro;
using UnityEngine;

public class MenuScreenTutorialText : MenuScreen
{
    [Header("Tutorial Text Components")]
    [SerializeField] private TMP_Text line1;
    [SerializeField] private GameObject line2Spacer;
    [SerializeField] private TMP_Text line2;
    [SerializeField] private GameObject iconsSpacer;
    [SerializeField] private GameObject icons;


    public void SetText(string line1Text, string line2Text, bool showIcons = false)
    {
        line1.text = line1Text;
        line2Spacer.SetActive(line2Text != "");
        line2.gameObject.SetActive(line2Text != "");
        line2.text = line2Text;
        iconsSpacer.SetActive(showIcons);
        icons.SetActive(showIcons);
    }
}
