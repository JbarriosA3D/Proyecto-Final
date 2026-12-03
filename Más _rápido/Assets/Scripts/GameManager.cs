using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    int selectedCharacter;
    public GameObject[] charactersList;
    public Transform spawnPoint;
    GameObject characterModel;
    //GameObject characterClon;

    void Start()
    {
        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log("Personaje elegido: " + selectedCharacter);

        //characterPrefab = charactersList[selectedCharacter];
        characterModel = Instantiate(charactersList[selectedCharacter], spawnPoint.position, spawnPoint.rotation);
    }

    void Update()
    {

    }

}