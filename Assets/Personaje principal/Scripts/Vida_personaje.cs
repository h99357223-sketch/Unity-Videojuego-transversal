using UnityEngine;

public class Vida_personaje : MonoBehaviour
{
    [SerializeField] private Barra_de_vida barra_de_vida;
    
    private void Awake()
    {
     GetComponent<Barra_de_vida>();
        FindAnyObjectByType<Barra_de_vida>();
        
    }
    public float Vida_del_protagonista;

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

    }

    // Update is called once per frame
    void Update()
    {
        Vida_del_protagonista = Mathf.Clamp(Vida_del_protagonista, 0f, barra_de_vida.Vida_Maxima);
        barra_de_vida.vida = Vida_del_protagonista;
    }
    public void Recibir_daño(float Daño_recibido)
    {
        Vida_del_protagonista -= Daño_recibido;
    }
}
