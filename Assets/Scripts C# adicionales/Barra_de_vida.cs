using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JetBrains.Annotations;

public class Barra_de_vida : MonoBehaviour
{
    
    [SerializeField] private TMP_Text Cantidad_de_vida;

    public Image barra_de_vida;

    public float vida = 100f;

  

    public float Vida_Maxima = 100f;

    void Start()
    { 
        if (vida < 0f)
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
    public void ActualizarCantidad_de_vida() {
        Cantidad_de_vida.text = Mathf.RoundToInt(vida).ToString();

         Cantidad_de_vida.text = "Vida:" +Mathf.RoundToInt(vida);
    }
    
     
    void Update()
    {
        barra_de_vida.fillAmount = vida / Vida_Maxima;

        vida = Mathf.Clamp(vida, 0f, Vida_Maxima);

        ActualizarCantidad_de_vida();

       
    }
   
}
