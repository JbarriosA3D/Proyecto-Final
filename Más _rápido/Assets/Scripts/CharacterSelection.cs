using NUnit.Framework.Constraints;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;

//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<03/12 - 19:14>******
//P.D: Si no lo poneis, ¡HAY TABLA!
public class CharacterSelection : MonoBehaviour
{
    [Header("Board rotation")]
    public Transform board;
    Vector3 boardOrigin;
    float boardCurrentAngle;
    float boardTargetAngle;
    public float rotationsNumber = 1.0f;
    public float rotationDegrees = 1.0f;
    public float boardSpeedRot = 1.0f;


    [Header("Characters rotation")]
    Vector3 targetRot;
    Vector3 currentAngle;
    int currentCharacter;
    public float rotSpeed = 1.0f;
    public float rotationCooldown;


    bool readyToChange = true;


    [Header("Characters scale")]
    // Escalar el personaje que esta delante
    public Transform[] charactersList;
    public float selectedScale = 1.5f;
    public float normalScale = 0.7f;
    public float scaleSpeed = 5f;


    [Header("Camera changes")]
    // Cambio de interfaces
    public Transform camera;
    public GameObject selectorCanvas;
    public GameObject infoPanel;
    Vector3 cameraTargetRot;
    Vector3 cameraOriginRot;
    public float cameraRotSpeed = 1.0f;
    bool backIndicator = false;
    bool rotateIndicator = false;


    [Header("Selected character")]
    public Transform spawnPoint;
    GameObject clon;
    GameObject prefab;

    // Cambiar la información de la pizarra
    public CharacterDescriptions characterInfo;
    public TextMeshProUGUI description;



    private void Start()
    {
        //board.localEulerAngles = new Vector3(0,180,0);
        boardOrigin = board.localRotation.eulerAngles;
        boardCurrentAngle = boardOrigin.y;


        //SI LLEGAMOS A AÑADIR MAS PERSONAJES,TENDREMOS QUE CAMBIAR ESTO POR UN BUCLE PORQUE ME DA 
        //MUUUUUUUUUUUUUUUUUCHA PEREZA HACERLO AHORA ;)

        //Ponemos para que al empezar, solo el personaje 0, osea el primero, sea grande y el resto esten pequeños, es lo mismo de abajo pero sin bucle
        charactersList[0].localScale = new Vector3(1, 1, 1) * selectedScale;
        charactersList[1].localScale = new Vector3(1, 1, 1) * normalScale;
        charactersList[2].localScale = new Vector3(1, 1, 1) * normalScale;
        charactersList[3].localScale = new Vector3(1, 1, 1) * normalScale;

        //Ponemos que currentCharacter equivalga a 0, osea, el primero perosnaje
        currentCharacter = 0;

        //Solo para comprobar que se esta cambiando bien el currentCharacter
        Debug.Log(currentCharacter);


        //Ponemos la cámara a 0,0,0
        camera.eulerAngles = new Vector3(0, 0, 0);

        //Guardar la posicion original de la cámara
        cameraOriginRot = camera.eulerAngles;
        //cameraTargetRot = new Vector3(0, 180, 0);


        //Crear el clon que se verá en la segunda pantalla
        prefab = charactersList[currentCharacter].gameObject;
        clon = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        clon.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
    }


    private void Update()
    {
        //Rotar los personajes
        Rotation();

        //Escalar los personajes
        Scale();

        //Rotar la cámara
        CameraRotation();

        BoardRotation();
    }


    //Creamos las dos funciones de los botones para cambiar de personaje, Right & Left
    public void Right()
    {
        if (!readyToChange) return;
        readyToChange = false;

        currentCharacter++;
        if (currentCharacter >= charactersList.Length)
        {
            currentCharacter = 0;
        }
        Debug.Log(currentCharacter);
        Destroy(clon);
        ChangeModel();
        DescriptionsChanges();
        targetRot += new Vector3(0, 90, 0);
        Invoke(nameof(RotationCoolDown), rotationCooldown);
    }


    public void Left()
    {
        if (!readyToChange) return;
        readyToChange = false;

        currentCharacter--;
        if (currentCharacter < 0)
        {
            currentCharacter = charactersList.Length - 1;
        }
        Debug.Log(currentCharacter);
        Destroy(clon);
        ChangeModel();
        DescriptionsChanges();
        targetRot -= new Vector3(0, 90, 0);
        Invoke(nameof(RotationCoolDown), rotationCooldown);
    }


    private void RotationCoolDown()
    {
        readyToChange = true;
    }


    void Rotation()
    {
        currentAngle = new Vector3(0, Mathf.LerpAngle(currentAngle.y, targetRot.y, Time.deltaTime * rotSpeed), 0);
        transform.eulerAngles = currentAngle;
    }


    void Scale()
    {
        //Creamos un bucle para escalar o deescdalar los personajes. Esto comprobará personaje por personaje y verá si coincide con el current character
        //Si coincide, lo agrandará, si no, lo dejará en pequeño
        for (int i = 0; i < charactersList.Length; i++)
        {
            if (i == currentCharacter)
            {
                charactersList[i].localScale = Vector3.Lerp(charactersList[i].localScale, new Vector3(1, 1, 1) * selectedScale, scaleSpeed * Time.deltaTime);
            }
            else
            {
                charactersList[i].localScale = Vector3.Lerp(charactersList[i].localScale, new Vector3(1, 1, 1) * normalScale, scaleSpeed * Time.deltaTime);
            }
        }
    }


    public void Selection()
    {
        //comprobar
        Debug.Log(currentCharacter);

        //Desactivar canvas de selector
        selectorCanvas.SetActive(false);

        //Rotar cámara
        rotateIndicator = true;

        //Activar info
        infoPanel.SetActive(true);
        cameraTargetRot = new Vector3(0, 180, 0);
        //boardTarget = new Vector3(0,360,0);

        boardTargetAngle += rotationDegrees * rotationsNumber;
    }


    public void ChangeModel()
    {
        prefab = charactersList[currentCharacter].gameObject;
        clon = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    }


    public void DescriptionsChanges()
    {
        description.text = characterInfo.descriptions[currentCharacter].description;
    }


    void BoardRotation()
    {
        boardCurrentAngle = Mathf.Lerp(boardCurrentAngle, boardTargetAngle, Time.deltaTime * boardSpeedRot);
        board.localEulerAngles = new Vector3(0, boardCurrentAngle, 0);
    }


    void CameraRotation()
    {
        if (rotateIndicator || backIndicator)
        {
            camera.eulerAngles = Vector3.Lerp(camera.eulerAngles, cameraTargetRot, Time.deltaTime * cameraRotSpeed);
        }

        if (Quaternion.Angle(camera.rotation, Quaternion.Euler(cameraTargetRot)) < 1f && backIndicator)
        {
            selectorCanvas.SetActive(true);
        }

        if (Quaternion.Angle(camera.rotation, Quaternion.Euler(cameraTargetRot)) < 0.1f)
        {
            //camera.eulerAngles = cameraTargetRot;
            rotateIndicator = false;
            backIndicator = false;
        }
    }


    public void ComeBack()
    {
        backIndicator = true;
        rotateIndicator = false;
        cameraTargetRot = cameraOriginRot;

        boardTargetAngle = boardOrigin.y;

        infoPanel.SetActive(false);
    }


    public void ConfirmSelection()
    {
        PlayerPrefs.SetInt("selectedCharacter", currentCharacter);
        SceneManager.LoadScene("GAME");
    }
















    //public void DescriptionsChanges()
    //{
    //    description.text = characterInfo.descriptions[currentCharacter].description;
    //}

    //public void ChangeModel()
    //{
    //    prefab = charactersList[currentCharacter].gameObject;
    //    clon = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
    //}


    ////Creamos las dos funciones de los botones para cambiar de personaje, Right & Left
    //public void Right()
    //{
    //    if (!readyToChange) return;
    //    readyToChange = false;


    //    pressRight = true;
    //    currentCharacter++;
    //    if (currentCharacter >= charactersList.Length)
    //    {
    //        currentCharacter = 0;
    //    }
    //    Debug.Log(currentCharacter);
    //    Destroy(clon);
    //    ChangeModel();
    //    DescriptionsChanges();
    //    targetRot += new Vector3(0, 90, 0);
    //    Invoke(nameof(RotationCoolDown), rotationCooldown);
    //}
    //public void Left()
    //{
    //    if (!readyToChange) return;
    //    readyToChange = false;

    //    pressLeft = true;
    //    currentCharacter--;
    //    if (currentCharacter < 0)
    //    {
    //        currentCharacter = charactersList.Length - 1;
    //    }
    //    Debug.Log(currentCharacter);
    //    Destroy(clon);
    //    ChangeModel();
    //    DescriptionsChanges();
    //    targetRot -= new Vector3(0, 90, 0);
    //    Invoke(nameof(RotationCoolDown), rotationCooldown);
    //}

    //private void RotationCoolDown()
    //{
    //    readyToChange = true;
    //}



    ////Creamos la funcion elegir personaje
    //public void Selection()
    //{
    //    //comprobar
    //    Debug.Log(currentCharacter);

    //    //Desactivar canvas de selector
    //    selectorCanvas.SetActive(false);

    //    //Rotar cámara
    //    rotateIndicator = true;

    //    //Activar info
    //    infoPanel.SetActive(true);
    //    cameraTargetRot = new Vector3(0, 180, 0);
    //    //boardTarget = new Vector3(0,360,0);

    //    boardTargetAngle += rotationDegrees * rotationsNumber;
    //}

    ////Creamos la funcion para confirmar la selección de personaje
    //public void ConfirmSelection()
    //{
    //    PlayerPrefs.SetInt("selectedCharacter", currentCharacter);
    //    SceneManager.LoadScene("GAME");
    //}

    ////Botón para volver atras
    //public void ComeBack()
    //{
    //    backIndicator = true;
    //    rotateIndicator = false;
    //    cameraTargetRot = cameraOriginRot;


    //    boardTargetAngle = boardOrigin.y;

    //    infoPanel.SetActive(false);


    //}

    ////Funcion que se encarga de la rotación del personaje
    //void Rotation()
    //{
    //    currentAngle = new Vector3(0, Mathf.LerpAngle(currentAngle.y, targetRot.y, Time.deltaTime * rotSpeed), 0);
    //    transform.eulerAngles = currentAngle;
    //}


    //void BoardRotation()
    //{
    //    boardCurrentAngle = Mathf.Lerp(boardCurrentAngle, boardTargetAngle,  Time.deltaTime * boardSpeedRot);
    //    board.localEulerAngles = new Vector3(0, boardCurrentAngle, 0);
    //}
    ////Funcion que se encarga de la rotación de la cámara
    //void CameraRotation()
    //{
    //    if (rotateIndicator || backIndicator)
    //    {
    //        camera.eulerAngles = Vector3.Lerp(camera.eulerAngles, cameraTargetRot, Time.deltaTime * cameraRotSpeed);
    //    }

    //    if (Quaternion.Angle(camera.rotation, Quaternion.Euler(cameraTargetRot)) < 1f && backIndicator)
    //    {
    //        selectorCanvas.SetActive(true);
    //    }


    //    if (Quaternion.Angle(camera.rotation, Quaternion.Euler(cameraTargetRot)) < 0.1f)
    //    {
    //        //camera.eulerAngles = cameraTargetRot;
    //        rotateIndicator = false;
    //        backIndicator = false;
    //    }
    //}

    ////Función que se encarga de escalar a los personajes
    //void Scale()
    //{
    //    //Creamos un bucle para escalar o deescdalar los personajes. Esto comprobará personaje por personaje y verá si coincide con el current character
    //    //Si coincide, lo agrandará, si no, lo dejará en pequeño
    //    for (int i = 0; i < charactersList.Length; i++)
    //    {
    //        if (i == currentCharacter)
    //        {
    //            charactersList[i].localScale = Vector3.Lerp(charactersList[i].localScale, new Vector3(1, 1, 1) * selectedScale, scaleSpeed * Time.deltaTime);
    //        }
    //        else
    //        {
    //            charactersList[i].localScale = Vector3.Lerp(charactersList[i].localScale, new Vector3(1, 1, 1) * normalScale, scaleSpeed * Time.deltaTime);
    //        }
    //    }

    //}


    //private void Update()
    //{
    //    //Rotar los personajes
    //    Rotation();

    //    //Escalar los personajes
    //    Scale();

    //    //Rotar la cámara
    //    CameraRotation();
    //    BoardRotation();
    //}
}
