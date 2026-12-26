
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] float velocidad_eje_x = 3f;
    [SerializeField] float velocidad_eje_z = 3f;

    [SerializeField] float atacar = 5f;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference attack;


    CharacterController characterController;
    Rigidbody RB;

    private void Awake()
    {
        RB = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();

    }

    private void OnEnable()
    {
        move.action.Enable();
        attack.action.Enable();



        attack.action.started += OnAttack;

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movimiento = new Vector3 (rawInput.x,0f,rawInput.y);

        characterController.Move(rawInput.x * velocidad_eje_x * Time.deltaTime * Vector3.right);
        characterController.Move(rawInput.y * velocidad_eje_z * Time.deltaTime * Vector3.forward);
        
    }
    

    private void OnDisable()
    {
        move.action.Disable();
        attack.action.Disable();


        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        attack.action.started -= OnAttack;
    }
    Vector2 rawInput;

    private void OnMove(InputAction.CallbackContext personaje)
    {
        rawInput = personaje.ReadValue<Vector2>();
    }
    private void OnAttack(InputAction.CallbackContext personaje)
    {
  
    }
}

