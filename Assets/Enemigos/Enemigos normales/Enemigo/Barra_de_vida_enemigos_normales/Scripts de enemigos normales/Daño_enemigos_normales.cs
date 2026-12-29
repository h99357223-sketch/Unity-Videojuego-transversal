using UnityEngine;
using UnityEngine.UI;

public class Daño_enemigos_normales : MonoBehaviour
{
    public GameObject Protagonista;               //GameObject del jugador

    public float Daño_de_ataque = 4f;
    public float Vida_enemigo_normal = 100f;
    public float Vida_MAXenemigo_normal = 100f;

    public float Tiempo_entre_ataques = 3f;

    public float Siguiente_ataque = 0f;

    public float Distancia_del_enemigo = 2f;

    public Vida_personaje vida_del_jugador;              //Referencias a las clases vida del jugador y personaje principal

    public NewMonoBehaviourScript personaje_principal;



void Start()
    {

        GetComponent<Vida_personaje>();                 //Busca los componentes de esas clases
        GetComponent<NewMonoBehaviourScript>();

        if (Vida_enemigo_normal < 0f)                   //Si su vida es menor a 0, su vida no será negativa, será 0
        {
            Vida_enemigo_normal = 0f;

        }
        if (Vida_enemigo_normal > 100f)                 //Si su vida es mayor a 100, será igual a la máxima
        {
            Vida_enemigo_normal = Vida_MAXenemigo_normal;
        }
        if (Vida_MAXenemigo_normal > 100f)                 //Si la vida maxima es mayor que 100, es igual a 100
        {
            Vida_MAXenemigo_normal = 100f;
        }
    }

    // Update is called once per frame
    void Update()
    {
    

        float distancia = Vector3.Distance(transform.position, Protagonista.transform.position);   //Distancia del jugador

        
     if(personaje_principal.Protegerse == false)     //Si el jugador no se está protegiendo
        {

            if (distancia <= Distancia_del_enemigo)  //Si la distancia del jugador es menor al valor de la distancia del enemigo
            {

                if (Time.time >= Siguiente_ataque)   //Si el tiempo es mayor al siguiente ataque, que es 0
                {

                    vida_del_jugador.Vida_del_protagonista -= Daño_de_ataque;           //Le resta vida

                    Siguiente_ataque = Time.time + Tiempo_entre_ataques;                //Suma el tiempo para el siguiente ataque
                }
            }

        }   
}
}
