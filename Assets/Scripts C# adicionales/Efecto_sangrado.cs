using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Efecto_sangrado : MonoBehaviour
{
    [SerializeField] private Barra_de_vida Barra_de_Vida;

    public float Sangrado_Maximo = 30f;

    public float Vida_actual;

    public Image efecto_sangre;

    public float Desangrarse = 0f;
    private void Awake()
    {
        GetComponent<Barra_de_vida>();

    }
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vida_actual = Barra_de_Vida.vida;
        if(Vida_actual < 0f)
        {
            Vida_actual = 0f;
        }

        if (Vida_actual <= Sangrado_Maximo)
        {
            Desangrarse = Sangrado_Maximo - Vida_actual/Sangrado_Maximo;
            
        }
        

        Color color_momentaneo = efecto_sangre.color;
        color_momentaneo.a = Desangrarse;
        efecto_sangre.color = color_momentaneo;
    }
}
