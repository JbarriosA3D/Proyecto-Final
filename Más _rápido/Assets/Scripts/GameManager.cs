using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;


//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<04/12 - 1:23>******
//P.D: Si no lo poneis, ¡HAY TABLA!

public class GameManager : MonoBehaviour
{
    [Header("Cámara")]
    public CinemachineCamera Camera;


    int selectedCharacter;
    
    
    [Header("Lista de los prefabs")]
    public GameObject[] charactersList;
    
    
    [Header("Donde van a aparecer")]
    public Transform spawnPoint;
    
    
    GameObject characterModel;

    //public CameraController cameraController;
    //GameObject characterClon;

    void Start()
    {
        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log("Personaje elegido: " + selectedCharacter);

        //characterPrefab = charactersList[selectedCharacter];
        characterModel = Instantiate(charactersList[selectedCharacter], spawnPoint.position, spawnPoint.rotation);


        Camera.Follow = characterModel.transform;
        Camera.LookAt = characterModel.transform;

        //cameraController.playerPosition = characterModel.transform;
    }

    void Update()
    {

    }

}