using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JetBrains.Annotations;

public class Barra_de_vida : MonoBehaviour
{
    
    [SerializeField] private TMP_Text Cantidad_de_vida;     //Texto para la vida

    public Image barra_de_vida;                             //Imagen de la vida

    public float vida = 100f;

  

    public float Vida_Maxima = 100f;

    void Start()
    { 
        if (vida < 0f)                   //Condiciones de vida para no pasar del 100 y tampoco irse a los números negativos
        {
            vida = 0f;

        }
        if (vida > 100f)
        {
            vida = Vida_Maxima;
        }
        if(Vida_Maxima > 100f)
        {
            Vida_Maxima = 100f;
        }
    }
    public void ActualizarCantidad_de_vida() {                     //Actualiza la vida para que los valores cambien en función de su estado
        Cantidad_de_vida.text = Mathf.RoundToInt(vida).ToString(); //Redondear los numeros decimales a enteros para no mostrar números con decimales todo el rato

         Cantidad_de_vida.text = "Vida:" +Mathf.RoundToInt(vida);  //Mostrar la cantidad de vida en el texto en la pantalla de la barra de vida
    }
    
     
    void Update()
    {
        barra_de_vida.fillAmount = vida / Vida_Maxima;       //La barra de vida para actualizar su estado

        vida = Mathf.Clamp(vida, 0f, Vida_Maxima);           //Limites para la vida para que no se pase del maximo que es 100 y tampoco se vaya a los números negativos

        ActualizarCantidad_de_vida();                        //Actualizar los valores constantemente

       
    }
   
}
