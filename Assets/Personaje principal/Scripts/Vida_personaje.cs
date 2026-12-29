using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Vida_personaje : MonoBehaviour
{

    [SerializeField] public NewMonoBehaviourScript personaje_principal;     //Referencias a las clases
    [SerializeField] private Barra_de_vida barra_de_vida;

    [SerializeField] public Efecto_sangrado Efecto_Sangrado;
    
    private void Awake()
    {
     GetComponent<Barra_de_vida>();
        FindAnyObjectByType<Barra_de_vida>();
        GetComponent<Efecto_sangrado>();

        Efecto_Sangrado.gameObject.SetActive(true);
        
    }
    public float Vida_del_protagonista;
 
    public GameObject Camaraprincipal_del_protagonista;    //GameObjects 
    public GameObject Pantalla_de_muerte;

    public Transform Ir_al_respawn;                        
    float Tiempo_en_reaparecer = 0f;


    void Start()
    {
        transform.position = Ir_al_respawn.transform.position;         //Empezar juego en el respawn

        barra_de_vida.vida = barra_de_vida.Vida_Maxima;

        barra_de_vida.vida = Mathf.Clamp(barra_de_vida.vida, 0f, barra_de_vida.Vida_Maxima); //Establecerle unos limites a la barra de vida entre 0 y el máximo

        Vida_del_protagonista = barra_de_vida.vida;

        //Ifs de limites por si acaso

        if (barra_de_vida.Vida_Maxima > 100){         //Si la vida máxima es mayor a 100, es igual a 100
            barra_de_vida.Vida_Maxima = 100;

        }
        if (barra_de_vida.vida < 0)          //Si la vida es menor que 0, se queda en 0
        {
            barra_de_vida.vida = 0;

        }
        if (barra_de_vida.vida > 100)
        {
            barra_de_vida.vida = 100;

        }

        Pantalla_de_muerte.SetActive(false);      //Empezar juego con la pantalla de muerte apagada



    }

    // Update is called once per frame
    void Update()
    {
        Vida_del_protagonista = Mathf.Clamp(Vida_del_protagonista, 0f, barra_de_vida.Vida_Maxima);
        barra_de_vida.vida = Vida_del_protagonista;


        if(Vida_del_protagonista <= 0f && Pantalla_de_muerte.activeSelf == false) //Si la vida es igual o inferior a 0 y la pantalla de muerte está desactivada
        {
            Pantalla_de_muerte.SetActive(true);   //Activar pantalla de muerte


            Tiempo_en_reaparecer = Time.time + 5f;     //Reaparecer en 5 segundos

           

          
        }

        if(Pantalla_de_muerte.activeSelf == true && Time.time >= Tiempo_en_reaparecer) //Si la pantalla de muerte está activa
        {

            GetComponent<CharacterController>().enabled = false;      //Deshabilitar los controles

            transform.position = Ir_al_respawn.position;              //Ir al respawn

            GetComponent<CharacterController>().enabled = true;       //Rehabilitar los controles

            Vida_del_protagonista = 100f;                             //Subirle la vida al protagonista a 100 otra vez

            Pantalla_de_muerte.SetActive(false);                      //Desactivar pantalla de muerte

        }



    }
    public void Recibir_daño(float Daño_recibido)           //Función de recibir daño
    {
        Vida_del_protagonista -= Daño_recibido;
    }

    
}
