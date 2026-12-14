using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

//                                        ******IMPORTANTE****** 
//*******PONER DEBAJO DE ESTO FECHA Y HORA DE LA ÚLTIMA EDICIÓN, PARA EVITAR CONFUSIONES. GRACIAS :D*****
//                                       ******<04/12 - 1:23>******
//P.D: Si no lo poneis, ¡HAY TABLA!
public class PlayerMovement : MonoBehaviour
{
    [Header("Game maager")]
    public GameManager gameManager;


    [Header("Player manager")]
    public PlayerManager playerManager;


    [Header("Movement")]
    //public float groundDrag;
    public float brakeForce;
    float moveSpeed;
    float jumpForce = 7f;
    public float jumpCooldown;
    public KeyCode jumpKey = KeyCode.Space;
    bool readyToJump = true;
    bool grounded;


    [Header("Sensitivity")]
    public float sens;


    [Header("Data array")]
    public CharacterData[] characterData;
    int selectedCharacter;


    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Debug.Log(characterData[selectedCharacter].characterName);


        moveSpeed = characterData[selectedCharacter].walkSpeed;
        jumpForce = characterData[selectedCharacter].jumpForce;
    }


    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, 1.5f, LayerMask.GetMask("Ground"));
        Debug.DrawRay(transform.position, Vector3.down * 1.5f, Color.red);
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

        if (Input.GetKeyDown(jumpKey) && grounded && readyToJump)
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }


    private void MovePlayer()
    {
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

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }


    private void ResetJump()
    {
        readyToJump = true;
    }


    void OnLook(InputValue input)
    {
        transform.Rotate(0f, input.Get<Vector2>().x * sens * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FinishLine"))
        {
            gameManager.Win();
        }
        if (other.CompareTag("CarKill"))
        {
            gameManager.RunOver();
        }
        if (other.CompareTag("Money"))
        {
            float randomAmount = UnityEngine.Random.Range(1f, 11f); //No sé porque no me deja simplemente poner Random.Range, me obliga a usar el UnityEngine a pesar de tenerlo puesto arriba del todo :/
            gameManager.money += randomAmount;
            Debug.Log("Has conseguido " + randomAmount + "$");
            other.gameObject.SetActive(false);

        }

    }




}
