using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] float velocidad_eje_x = 3f;
    [SerializeField] float velocidad_eje_z = 3f;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;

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



        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }
    Vector2 rawInput;

    private void OnMove(InputAction.CallbackContext personaje)
    {
        rawInput = personaje.ReadValue<Vector2>();
    }
}
