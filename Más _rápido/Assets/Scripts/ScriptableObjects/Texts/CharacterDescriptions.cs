using UnityEngine;

[CreateAssetMenu(fileName = "CharacterDescriptions", menuName = "Scriptable Objects/CharacterDescriptions")]
public class CharacterDescriptions : ScriptableObject
{
    [System.Serializable]
    public struct Descriptions
    {
        public string description;
    }
    public Descriptions[] descriptions;
}
