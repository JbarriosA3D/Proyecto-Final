using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Identification")]
    public string characterName;

    [Header("Movement")]
    public float walkSpeed;
    public float jumpForce;

    [Header("Reputation")]
    public float reputation;
}
