
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] float velocidad_eje_x = 3f;
    [SerializeField] float velocidad_eje_z = 3f;

    [SerializeField] public bool Protegerse = false;
    [SerializeField] float atacar = 5f;

    public float tiempo_para_atacar_de_nuevo = 1.2f;

    float proximo_ataque = 0f;

    public Estamina_de_ataque estamina_de_ataque;
    public float Estamina_gastada = 10f;                //Estamina de ataque

    Daño_enemigos_normales enemigos_proximos;

    public float Distancia_al_enemigo_normal = 1.5f;

    public float Distancia_al_enemigo_jefes = 3f;

    bool Estar_cerca_de_enemigo = false;
    bool Estar_cerca_de_enemigo_jefe = false;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference attack;

    [SerializeField] InputActionReference bloquear_ataque;


    [Header("Imagenes y arrays")]
    public GameObject Borde_barra_enemigos_normales;

    public GameObject Borde_barra_enemigos_jefes;

    public Image barra_de_vida_del_enemigo_normal;

    public Image barra_de_vida_del_enemigo_jefe;

    public Daño_enemigos_normales[] enemigos;

    public Daño_enemigos_jefes[] enemigos_jefes;

    int Enemigo_concreto = 0;
    int Jefe_concreto = 0;

    CharacterController characterController;
    Rigidbody RB;

    private void Awake()
    {
        RB = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();

        GetComponent<Daño_enemigos_normales>();

        GetComponent<Daño_enemigos_jefes>();

        GetComponent<Vida_personaje>();

        GetComponent<Estamina_de_ataque>();

    }

    private void OnEnable()
    {
        move.action.Enable();
        attack.action.Enable();
        bloquear_ataque.action.Enable();
        

        move.action.started += OnMove;
        move.action.performed += OnMove;        //Moverse
        move.action.canceled += OnMove;

        attack.action.started += OnAttack;      //Atacar


        bloquear_ataque.action.started += OnBloquear_ataque;       //Protegerse
        bloquear_ataque.action.canceled += OnSoltar_ataque;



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

        //ENEMIGOS JEFES

        Estar_cerca_de_enemigo_jefe = false;

        for (int i = 0; i < enemigos_jefes.Length; i++)
        {
            if (enemigos_jefes[i])
            {

                float distancia = Vector3.Distance(transform.position, enemigos_jefes[i].transform.position);

                if (distancia <= Distancia_al_enemigo_jefes)
                {
                    Estar_cerca_de_enemigo_jefe = true;

                    Jefe_concreto = i;

                    barra_de_vida_del_enemigo_jefe.fillAmount = enemigos_jefes[i].Vida_enemigo_jefes / enemigos_jefes[i].Vida_MAXenemigo_jefes;

                    break;
                }

            }


        }

        Borde_barra_enemigos_jefes.SetActive(Estar_cerca_de_enemigo_jefe);
    }
    

    private void OnDisable()
    {
        move.action.Disable();
        attack.action.Disable();
        bloquear_ataque.action.Disable();


        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        attack.action.started -= OnAttack;

        bloquear_ataque.action.started -= OnBloquear_ataque;
        bloquear_ataque.action.canceled -= OnSoltar_ataque;
    }
    Vector2 rawInput;

    private void OnMove(InputAction.CallbackContext personaje)
    {
        rawInput = personaje.ReadValue<Vector2>();
    }
    private void OnAttack(InputAction.CallbackContext personaje)                  //Acción de atacar
    {
        
        
        if(estamina_de_ataque.Estas_cansado == false && Protegerse == false)
        {
            estamina_de_ataque.Gastar_la_estamina(Estamina_gastada);
            //ENEMIGOS NORMALES
            if (Estar_cerca_de_enemigo == true)
            {
                enemigos[Enemigo_concreto].Vida_enemigo_normal -= atacar;
                proximo_ataque = Time.time + tiempo_para_atacar_de_nuevo;

                if (enemigos[Enemigo_concreto].Vida_enemigo_normal <= 0f)
                {
                    Destroy(enemigos[Enemigo_concreto].gameObject);

                    Borde_barra_enemigos_normales.SetActive(false);

                    Estar_cerca_de_enemigo = false;

                }

            }
            //ENEMIGOS JEFES

            if (Estar_cerca_de_enemigo_jefe == true)
            {
                enemigos_jefes[Jefe_concreto].Vida_enemigo_jefes -= atacar;
                proximo_ataque = Time.time + tiempo_para_atacar_de_nuevo;

                if (enemigos_jefes[Jefe_concreto].Vida_enemigo_jefes <= 0f)
                {
                    Destroy(enemigos_jefes[Jefe_concreto].gameObject);

                    Borde_barra_enemigos_jefes.SetActive(false);

                    Estar_cerca_de_enemigo_jefe = false;

                }
            }
           

        }


    }
    private void OnBloquear_ataque(InputAction.CallbackContext personaje)
    {
        Protegerse = true;

    }

    private void OnSoltar_ataque(InputAction.CallbackContext personaje)
    {
        Protegerse = false;

    }

}

