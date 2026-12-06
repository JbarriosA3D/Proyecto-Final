using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "WinOrDeath", menuName = "Scriptable Objects/WinOrDeath")]
public class WinOrDeath : ScriptableObject
{
    [Header("Tittle")]
    public string tittle;

    [Header("Message")]
    public string message;

    [Header("Background Color")]
    public Color bgColor;

    [Header("Image")]
    public Sprite image;

}
