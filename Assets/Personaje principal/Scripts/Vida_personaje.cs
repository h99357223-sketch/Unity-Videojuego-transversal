using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Vida_personaje : MonoBehaviour
{

    [SerializeField] public NewMonoBehaviourScript personaje_principal;
    [SerializeField] private Barra_de_vida barra_de_vida;
    
    private void Awake()
    {
     GetComponent<Barra_de_vida>();
        FindAnyObjectByType<Barra_de_vida>();
        
    }
    public float Vida_del_protagonista;
 
    public GameObject Camaraprincipal_del_protagonista;
    public GameObject Pantalla_de_muerte;

    public Transform Ir_al_respawn;
    float Tiempo_en_reaparecer = 0f;


    void Start()
    {
        barra_de_vida.vida = barra_de_vida.Vida_Maxima;

        barra_de_vida.vida = Mathf.Clamp(barra_de_vida.vida, 0f, barra_de_vida.Vida_Maxima);

        Vida_del_protagonista = barra_de_vida.vida;

        if (barra_de_vida.Vida_Maxima > 100){
            barra_de_vida.Vida_Maxima = 100;

        }
        if (barra_de_vida.vida < 0)
        {
            barra_de_vida.vida = 0;

        }
        if (barra_de_vida.vida > 100)
        {
            barra_de_vida.vida = 100;

        }

        Pantalla_de_muerte.SetActive(false);



    }

    // Update is called once per frame
    void Update()
    {
        Vida_del_protagonista = Mathf.Clamp(Vida_del_protagonista, 0f, barra_de_vida.Vida_Maxima);
        barra_de_vida.vida = Vida_del_protagonista;


        if(Vida_del_protagonista <= 0f && Pantalla_de_muerte.activeSelf == false)
        {
            Pantalla_de_muerte.SetActive(true);


            Tiempo_en_reaparecer = Time.time + 5f;

           

          
        }

        if(Pantalla_de_muerte.activeSelf == true && Time.time >= Tiempo_en_reaparecer)
        {
            Camaraprincipal_del_protagonista.SetActive(false);

            GetComponent<CharacterController>().enabled = false;

            transform.position = Ir_al_respawn.position;

            GetComponent<CharacterController>().enabled = true;

            Vida_del_protagonista = 100f;

            Pantalla_de_muerte.SetActive(false);

            Camaraprincipal_del_protagonista.SetActive(true);
        }



    }
    public void Recibir_daño(float Daño_recibido)
    {
        Vida_del_protagonista -= Daño_recibido;
    }

    
}
