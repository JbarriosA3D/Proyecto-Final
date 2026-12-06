using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;


//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<04/12 - 1:23>******
//P.D: Si no lo poneis, ¡HAY TABLA!

public class PlayerManager : MonoBehaviour
{
    [Header("Game Manager")]
    public GameManager gameManager;


    [Header("Camera")]
    public CinemachineCamera Camera;
    PlayerMovement playerMovement;

    [Header("Player")]
    public int selectedCharacter;
    GameObject characterModel;


    [Header("Prefabs array")]
    public GameObject[] charactersList;
    
    
    [Header("Spawn location")]
    public Transform spawnPoint;
    
    
    

    //public CameraController cameraController;
    //GameObject characterClon;

    void Start()
    {
        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log("Personaje elegido: " + selectedCharacter);

        //characterPrefab = charactersList[selectedCharacter];
        characterModel = Instantiate(charactersList[selectedCharacter], spawnPoint.position, spawnPoint.rotation);
        playerMovement = characterModel.GetComponent<PlayerMovement>();
        playerMovement.gameManager = gameManager;

        playerMovement.playerManager = this;
        playerMovement.gameManager = gameManager;

        Camera.Follow = characterModel.transform;
        Camera.LookAt = characterModel.transform;

        //cameraController.playerPosition = characterModel.transform;
    }
}