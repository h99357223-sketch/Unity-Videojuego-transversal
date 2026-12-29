using UnityEngine;

public class Curacióndefogata : MonoBehaviour
{
    public GameObject Protagonista;
    public Vida_personaje vida_jugador;                 //Referenciar a la clase vida
    public float Curarse_por_segundo = 5f;

    public float Distancia_de_fogata = 2f;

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
            vida_jugador.Vida_del_protagonista += Curarse_por_segundo * Time.deltaTime;          //La vida que recupera es 5 por el deltatime para que se llene progresivamente en vez de a golpes

           
            
        }
    }
}
