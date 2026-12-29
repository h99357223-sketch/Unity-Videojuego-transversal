using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Estamina_de_ataque : MonoBehaviour
{
    public Image Barra_de_estamina_de_ataque;
    public float Estamina = 100f;
    public float Estamina_MAX = 100f;

    public float Recuperar_estamina = 25f;

    public bool Estas_cansado = false;               //Estar cansado se activa al llegar a 0 y se desactiva al llegar a 100
   
    
    void Update()
    {
        if(Estamina < Estamina_MAX)                                  //Si se gasta, que suba un poco con el tiempo todo el rato
        {
            Estamina += Recuperar_estamina * Time.deltaTime;
        }

        if(Estamina >= Estamina_MAX) {

            Estamina = Estamina_MAX;               //Si ha llegado al máximo, esta cargada y rehabilita la acion de atacar
            Estas_cansado = false;
        }

        if(Estamina <= 0f)
        {                                      //Si esta gastada al máximo, que se cancele la acción hasta llegar al maximo
            Estamina = 0f;
            Estas_cansado = true;
        }

        Barra_de_estamina_de_ataque.fillAmount = Estamina / Estamina_MAX;     //Control visual de barra de estamina
    }

    public void Gastar_la_estamina (float cantdad_de_gastado) {              //Cuanto de estamina se gasta cada rato

        Estamina -= cantdad_de_gastado;
    
    }
}
