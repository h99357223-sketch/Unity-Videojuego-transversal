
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
    public float tiempo_para_atacar_de_nuevo = 1.2f;

    float proximo_ataque = 0f;

    Daño_enemigos_normales enemigos_proximos;

    public float Distancia_al_enemigo_normal = 1.5f;

    bool Estar_cerca_de_enemigo = false;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference attack;

    public GameObject Borde_barra_enemigos_normales;
    public Image barra_de_vida_del_enemigo_normal;

    public Daño_enemigos_normales[] enemigos;

    int Enemigo_concreto = 0;

    CharacterController characterController;
    Rigidbody RB;

    private void Awake()
    {
        RB = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();

        GetComponent<Daño_enemigos_normales>();

        GetComponent<Vida_personaje>();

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


        //ENEMIGOS NORMALES

        Estar_cerca_de_enemigo = false;

        for(int i = 0; i < enemigos.Length; i++)
        {
            if (enemigos[i]) {

                float distancia = Vector3.Distance(transform.position, enemigos[i].transform.position);

                if (distancia <= Distancia_al_enemigo_normal)
                {
                    Estar_cerca_de_enemigo = true;

                    Enemigo_concreto = i;

                    barra_de_vida_del_enemigo_normal.fillAmount = enemigos[i].Vida_enemigo_normal / enemigos[i].Vida_MAXenemigo_normal;

                    break;
                }

            }
            
            
        }

        Borde_barra_enemigos_normales.SetActive(Estar_cerca_de_enemigo);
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
      if(Estar_cerca_de_enemigo == true)
        {
            enemigos[Enemigo_concreto].Vida_enemigo_normal -= atacar;
            proximo_ataque = Time.time + tiempo_para_atacar_de_nuevo;
        }
        if (enemigos[Enemigo_concreto].Vida_enemigo_normal <= 0f)
        {
            Destroy(enemigos[Enemigo_concreto].gameObject);

            Borde_barra_enemigos_normales.SetActive(false);

            Estar_cerca_de_enemigo = false;

        }
    }


    
}

