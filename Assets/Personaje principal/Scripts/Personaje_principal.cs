
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]

public class NewMonoBehaviourScript : MonoBehaviour
{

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
    [SerializeField] InputActionReference attack;                //Input actions

    [SerializeField] InputActionReference bloquear_ataque;


    [Header("Imagenes,GameObjects y arrays")]
    public GameObject Borde_barra_enemigos_normales;

    public GameObject Borde_barra_enemigos_jefes;

    public Image barra_de_vida_del_enemigo_normal;                //Imagenes, GameObjects y arrays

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

        GetComponent<Daño_enemigos_normales>();                      //Buscar componentes de las clases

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
        Vector3 movimiento = new Vector3 (rawInput.x,0f,rawInput.y);     //Vector de movimiento

        //El eje y no tiene control ni se mueve porque sería acercarse o alejarse de la cámara, y eso no es necesario, por lo que vale 0

        characterController.Move(rawInput.x * velocidad_eje_x * Time.deltaTime * Vector3.right);  //Cuando se mueva en el eje x dirigir el vector hacia arriba o abajo
        characterController.Move(rawInput.y * velocidad_eje_z * Time.deltaTime * Vector3.forward); //Cuando se mueva en el eje z dirigir el vector hacia izquierda o derecha

        
        //ENEMIGOS NORMALES

        Estar_cerca_de_enemigo = false;               //Empezar estando lejos

        for(int i = 0; i < enemigos.Length; i++)      //Bucle for para leer el array de todos los enemigos de forma individual
        {
            if (enemigos[i]) {                        //Si el enemigo con el que te topas no está destruido

                float distancia = Vector3.Distance(transform.position, enemigos[i].transform.position); //Distancia del jugador al enemigo normal

                if (distancia <= Distancia_al_enemigo_normal)     //Si el jugador está cerca del enemigo normal
                {
                    Estar_cerca_de_enemigo = true;                //Activar el estar cerca

                    Enemigo_concreto = i;                         //El enemigo específico con el que estás luchando

                    barra_de_vida_del_enemigo_normal.fillAmount = enemigos[i].Vida_enemigo_normal / enemigos[i].Vida_MAXenemigo_normal;  //Control de la barra de vida de ese enemigo específico

                    break;  //Salir del bucle
                }

            }
            
            
        }

        Borde_barra_enemigos_normales.SetActive(Estar_cerca_de_enemigo); //La barra de vida y la imagen de ese enemigo específico se activa (aparece) o se desactiva (desaparece) en función de si el jugador esta cerca del enemigo o no

        //ENEMIGOS JEFES

        Estar_cerca_de_enemigo_jefe = false;                   //Empezar estando lejos

        for (int i = 0; i < enemigos_jefes.Length; i++)        //Bucle for para leer el array de todos los enemigos de forma individual
        {
            if (enemigos_jefes[i])                             //Si el jefe con el que te topas no está destruido
            {

                float distancia = Vector3.Distance(transform.position, enemigos_jefes[i].transform.position); //Distancia del jugador al jefe

                if (distancia <= Distancia_al_enemigo_jefes)       //Si el jugador está cerca del jefe
                {
                    Estar_cerca_de_enemigo_jefe = true;            //Activar el estar cerca

                    Jefe_concreto = i;                             //El jefe específico con el que estás luchando

                    barra_de_vida_del_enemigo_jefe.fillAmount = enemigos_jefes[i].Vida_enemigo_jefes / enemigos_jefes[i].Vida_MAXenemigo_jefes; //Control de la barra de vida de ese jefe específico

                    break;  //Salir del bucle
                }

            }


        }

        Borde_barra_enemigos_jefes.SetActive(Estar_cerca_de_enemigo_jefe);   //La barra de vida y la imagen de ese jefe específico se activa (aparece) o se desactiva (desaparece) en función de si el jugador esta cerca del jefe o no
    }
    

    private void OnDisable()
    {
        move.action.Disable();
        attack.action.Disable();
        bloquear_ataque.action.Disable();


        move.action.started -= OnMove;
        move.action.performed -= OnMove;  //Moverse
        move.action.canceled -= OnMove;

        attack.action.started -= OnAttack;  //Atacar

        bloquear_ataque.action.started -= OnBloquear_ataque;   //Protegerse
        bloquear_ataque.action.canceled -= OnSoltar_ataque;  
    }
    Vector2 rawInput;

    private void OnMove(InputAction.CallbackContext personaje)
    {
        rawInput = personaje.ReadValue<Vector2>();                //Leer valor del vector 2
    }
    private void OnAttack(InputAction.CallbackContext personaje)                  //Acción de atacar
    {
        
        
        if(estamina_de_ataque.Estas_cansado == false && Protegerse == false) //Si la estamina de ataque no está gastada y el personaje no se está protegiendo, habilitar la acción de ataque
        {
            estamina_de_ataque.Gastar_la_estamina(Estamina_gastada);         //Referencia al gastar estamina
            //ENEMIGOS NORMALES
            if (Estar_cerca_de_enemigo == true)                              //Si estar cerca está activado
            {
                enemigos[Enemigo_concreto].Vida_enemigo_normal -= atacar;    //Restarle vida al enemigo concreto al que estás atacando
                proximo_ataque = Time.time + tiempo_para_atacar_de_nuevo;    //Esperar al siguiente ataque para poder volver a atacar

                if (enemigos[Enemigo_concreto].Vida_enemigo_normal <= 0f)    //Si la vida de ese enemigo especifico llega a 0
                {
                    Destroy(enemigos[Enemigo_concreto].gameObject);          //Destruir ese GameObject

                    Borde_barra_enemigos_normales.SetActive(false);          //Desaparecer su barra de vida de la pantalla

                    Estar_cerca_de_enemigo = false;                          //Dejar de estar cerca debido a que ha sido destruido

                }

            }
            //ENEMIGOS JEFES

            if (Estar_cerca_de_enemigo_jefe == true)                         //Si estar cerca está activado
            {
                enemigos_jefes[Jefe_concreto].Vida_enemigo_jefes -= atacar;  //Restarle vida al jefe concreto al que estás atacando
                proximo_ataque = Time.time + tiempo_para_atacar_de_nuevo;    //Esperar al siguiente ataque para poder volver a atacar

                if (enemigos_jefes[Jefe_concreto].Vida_enemigo_jefes <= 0f)  //Si la vida de ese enemigo especifico llega a 0
                {
                    Destroy(enemigos_jefes[Jefe_concreto].gameObject);       //Destruir ese GameObject

                    Borde_barra_enemigos_jefes.SetActive(false);             //Desaparecer su barra de vida de la pantalla

                    Estar_cerca_de_enemigo_jefe = false;                     //Dejar de estar cerca debido a que ha sido destruido


                }
            }
           

        }


    }
    private void OnBloquear_ataque(InputAction.CallbackContext personaje)    //Bloquear realiza la acción activa
    {
        Protegerse = true;

    }      //Protegerse solo tiene 2 momentos, cuando se aprieta el boton para realizar la acción y cuando se suelta para terminarla

    private void OnSoltar_ataque(InputAction.CallbackContext personaje)      //Soltar la desactiva
    {
        Protegerse = false;

    }

}

