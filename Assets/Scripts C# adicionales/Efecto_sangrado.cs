using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Efecto_sangrado : Barra_de_vida
{
    [SerializeField] private Barra_de_vida Barra_de_Vida;      //Referencias a las clases
    [SerializeField] private TMP_Text Cantidad_DE_vida;

   

    public float Sangrado_Maximo = 30f;

    public float Vida_actual = 100f;

    public Image efecto_sangre;

    public float Desangrarse = 0f;






    private void Awake()
    {
        GetComponent<Barra_de_vida>();

        if(Barra_de_Vida == null)       //Si aún no se ha detectado la barra de vida hacer una comprobación
        {
            Color color_de_principio = efecto_sangre.color;
            color_de_principio.a = 0f;
            efecto_sangre.color = color_de_principio;
        }
    }
    
    void Start()
    {
        if(Barra_de_Vida != null)    //Comprobación al empezar partida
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

        

        Color Color = efecto_sangre.color;     //Color es igual a la imagen de la sangre
   

        if(barra_de_vida.fillAmount < 0.3f)    //Si la barra de vida baja de 0.3 (lo que en el juego sería 30) 
        {
            Color.a = (0.3f - barra_de_vida.fillAmount) / 0.3f;  //Aumenta la opacidad de la imagen con el alpha que representa su opacidad conforme más baja la vida de 30
            
        }
        else
        {
            Color.a = 0f;   //Si no, la opacidad de la imagen es 0
           
        }
        efecto_sangre.color = Color;    //La imagen de la sangre es igual a color

    } 
    
}
