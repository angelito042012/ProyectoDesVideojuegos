using UnityEngine;
using UnityEngine.UI;

public class LogicaBarraVida : MonoBehaviour
{
    public int vidaMaxima = 100;
    public float vidaActual;
    public Image imagenBarraDeVida;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vidaActual = vidaMaxima;
        //falta colocar condicion que si la vida actual supera la vida maxima, se iguale a la vida maxima
    }

    // Update is called once per frame
    void Update()
    {
        RevisarVida();

        if (vidaActual <= 0)
        {
            gameObject.SetActive(false);
            //Destroy(gameObject);

            //o una funcion de muerte
        }
    }

    void RevisarVida()
    {
        imagenBarraDeVida.fillAmount = vidaActual / vidaMaxima;
    }
}
