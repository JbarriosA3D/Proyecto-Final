using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FinalScreen : MonoBehaviour
{
    [Header("ScriptableObjects")]
    public WinOrDeath[] winOrDeath;
    int finalID;

    [Header("GUI")]
    public TextMeshProUGUI tittle;
    public Image image;
    public TextMeshProUGUI message;
    public Image panelColor;


    private void Start()
    {
        finalID = PlayerPrefs.GetInt("final");
        Debug.Log(finalID);
        Change();
    }
    private void Update()
    {
        Change();
    }

    private void Change()
    {
        tittle.text = winOrDeath[finalID].tittle;
        image.sprite = winOrDeath[finalID].image;
        message.text = winOrDeath[finalID].message;
        panelColor.color = winOrDeath[finalID].bgColor;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }


    public void Restart()
    {
        SceneManager.LoadScene("CharacterSelector");
    }
}
