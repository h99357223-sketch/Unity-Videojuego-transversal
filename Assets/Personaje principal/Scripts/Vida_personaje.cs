using UnityEngine;

public class Vida_personaje : MonoBehaviour
{
    [SerializeField] private Barra_de_vida barra_de_vida;

    private void Awake()
    {
     GetComponent<Barra_de_vida>();

    }
    

    void Start()
    {
        barra_de_vida.vida = barra_de_vida.Vida_Maxima;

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

    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
