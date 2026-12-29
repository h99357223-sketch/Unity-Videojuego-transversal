using UnityEngine;

public class Curacióndefogata : MonoBehaviour
{
    public GameObject Protagonista;
    public Vida_personaje vida_jugador;                 //Referenciar a la clase vida
    public float Curarse_por_segundo = 5f;

    public float Distancia_de_fogata = 3f;

    float Vida_con_numeros_enteros;   //Para que la fogata no me cure con decimales, porque sino podría poner la vida en 0, porque sería por ejemplo 0,32

    void Start()
    {
        GetComponent<Vida_personaje>();
    }

    // Update is called once per frame
    void Update()
    {
        float distancia = Vector3.Distance(transform.position, Protagonista.transform.position);  //Distancia

        if(distancia <= Distancia_de_fogata && vida_jugador.Vida_del_protagonista < 100f)        //Si el jugador está creca de la fogata y su vida es inferior a 100
        {
            Vida_con_numeros_enteros += Curarse_por_segundo * Time.deltaTime;          //La vida que recupera es 5 por el deltatime para que se llene progresivamente en vez de a golpes

            vida_jugador.Vida_del_protagonista = Mathf.RoundToInt(Vida_con_numeros_enteros);  //Redondea los valores decimales que da a números enteros

        }
        else
        {
            Vida_con_numeros_enteros = vida_jugador.Vida_del_protagonista;
        }
    }
}
