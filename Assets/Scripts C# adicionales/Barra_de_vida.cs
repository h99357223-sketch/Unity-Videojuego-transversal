using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Barra_de_vida : MonoBehaviour
{
    public Image barra_de_vida;

    public float vida = 100f;

  

    public float Vida_Maxima = 100f;
   

   
    void Update()
    {
        barra_de_vida.fillAmount = vida / Vida_Maxima;
    }
}
