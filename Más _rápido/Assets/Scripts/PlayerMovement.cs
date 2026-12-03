using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;


    [Header("Orientation")]
    public Transform orientation;


    float horizontalInput;
    float verticalInput;


    Vector3 moveDirection;


    Rigidbody rb;


    [Header("Lista de datos")]
    public CharacterData[] characterData;
    int selectedCharacter;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;


        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log(characterData[selectedCharacter].characterName);
    }

    //void Update()
    //{
    //    Vector3 moviment = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
    //    //rb.AddForce(moviment);
    //    rb.AddForce(moviment * moveSpeed);
    //}

    private void Update()
    {
        MyInput();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        horizontalInput = Input.GetAxis("Vertical");
    }
    private void MovePlayer()
    {
        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;
        rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
    }
}
