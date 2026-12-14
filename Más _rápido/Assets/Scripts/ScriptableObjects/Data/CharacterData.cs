using UnityEngine;


//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<03/12 - 19:14>******
//P.D: Si no lo poneis, ¡HAY TABLA!

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Identification")]
    public string characterName;

    [Header("Movement")]
    public float walkSpeed;
    public float verticalSpeed;
    public float horizontalSpeed;
    public float jumpForce;

    [Header("Reputation")]
    public float reputation;

    [Header("Luck")]
    public float luck;
}
