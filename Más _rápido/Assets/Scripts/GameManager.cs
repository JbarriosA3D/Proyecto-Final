using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    int selectedCharacter;
    public GameObject[] charactersList;
    public Transform spawnPoint;
    GameObject characterPrefab;
    GameObject characterClon;


    //int personajeGuardado = PlayerPrefs.GetInt("personajeElegido");
    //GameObject prefab = personajesPrefabs[personajeGuardado];
    //GameObject clon = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

    void Start()
    {
        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log("Personaje elegido: " + selectedCharacter);

        characterPrefab = charactersList[selectedCharacter];
        characterClon = Instantiate(characterPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    void Update()
    {

    }

}