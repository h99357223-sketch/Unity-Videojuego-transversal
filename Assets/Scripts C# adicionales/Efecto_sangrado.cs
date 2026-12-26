using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Efecto_sangrado : Barra_de_vida
{
    [SerializeField] private Barra_de_vida Barra_de_Vida;
    [SerializeField] private TMP_Text Cantidad_DE_vida;

   

    public float Sangrado_Maximo = 30f;

    public float Vida_actual = 100f;

    public Image efecto_sangre;

    public float Desangrarse = 0f;






    private void Awake()
    {
        GetComponent<Barra_de_vida>();

        if(Barra_de_Vida == null)
        {
            Color color_de_principio = efecto_sangre.color;
            color_de_principio.a = 0f;
            efecto_sangre.color = color_de_principio;
        }
    }
    
    void Start()
    {
        if(Barra_de_Vida != null)
        {
            Vida_actual = Barra_de_Vida.vida;
        }
    }
    

    // Update is called once per frame
    void Update()
    {
       
        if(Vida_actual < 0f)
        {
            Vida_actual = 0f;
        }

        if (Vida_actual <= Sangrado_Maximo && Sangrado_Maximo > 0f)
        {
            Desangrarse = (Sangrado_Maximo - Vida_actual)/Sangrado_Maximo;
            
        }else { Desangrarse = 0f; };

        if(Desangrarse < 0f)
        {
            Desangrarse = 0f;
        }
        if (Desangrarse > 1f)
        {
            Desangrarse = 1f;
        }

        

        Color Color = efecto_sangre.color;
   

        if(barra_de_vida.fillAmount < 0.3f)
        {
            Color.a = (0.3f - barra_de_vida.fillAmount) / 0.3f;
            
        }
        else
        {
            Color.a = 0f;
           
        }
        efecto_sangre.color = Color;

    } 
    
}
