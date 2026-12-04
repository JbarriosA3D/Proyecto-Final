using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<04/12 - 1:23>******
//P.D: Si no lo poneis, ¡HAY TABLA!
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    //public float groundDrag;
    public float brakeForce;

    [Header("Jump")]
    public float jumpForce = 7f;

    [Header("Sensibilidad")]
    public float sens = 50f;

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

    private void Update()
    {

        MyInput();
        SpeedControl();

    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }
    private void MovePlayer()
    {
        //moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;
        //rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        if (moveDirection.magnitude > 0.1f)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else
        {
            // Frenar cuando no se pulsa ninguna tecla
            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = new Vector3(velocity.x * brakeForce, velocity.y, velocity.z * brakeForce);
        }

    }


    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
    void OnLook(InputValue input)
    {
        transform.Rotate(0f, input.Get<Vector2>().x * sens * Time.deltaTime, 0f);
    }
}
