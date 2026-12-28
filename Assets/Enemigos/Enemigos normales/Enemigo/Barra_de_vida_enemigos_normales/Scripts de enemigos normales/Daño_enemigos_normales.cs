using UnityEngine;
using UnityEngine.UI;

public class Daño_enemigos_normales : MonoBehaviour
{
    public GameObject Protagonista;

    public float Daño_de_ataque = 4f;
    public float Vida_enemigo_normal = 100f;
    public float Vida_MAXenemigo_normal = 100f;

    public float Tiempo_entre_ataques = 3f;

    public float Siguiente_ataque = 0f;

    public float Distancia_del_enemigo = 2f;

    public Vida_personaje vida_del_jugador;

    public NewMonoBehaviourScript personaje_principal;



void Start()
    {

        GetComponent<Vida_personaje>();
        GetComponent<NewMonoBehaviourScript>();

        if (Vida_enemigo_normal < 0f)
        {
            Vida_enemigo_normal = 0f;

        }
        if (Vida_enemigo_normal > 100f)
        {
            Vida_enemigo_normal = Vida_MAXenemigo_normal;
        }
        if (Vida_MAXenemigo_normal > 100f)
        {
            Vida_MAXenemigo_normal = 100f;
        }
    }

    // Update is called once per frame
    void Update()
    {
    

        float distancia = Vector3.Distance(transform.position, Protagonista.transform.position);

        
     if(personaje_principal.Protegerse == false)
        {

            if (distancia <= Distancia_del_enemigo)
            {

                if (Time.time >= Siguiente_ataque)
                {

                    vida_del_jugador.Vida_del_protagonista -= Daño_de_ataque;

                    Siguiente_ataque = Time.time + Tiempo_entre_ataques;
                }
            }

        }   
}
}
