using UnityEngine;

public class DanoLava : MonoBehaviour
{
    public float danoPorSegundo = 10.0f; // Daño que hace la lava por segundo

    private void OnTriggerStay(Collider other)
    {
        // Verifica si el objeto que entra en contacto tiene el script LogicaBarraVida
        LogicaBarraVida barraVida = other.GetComponent<LogicaBarraVida>();
        if (barraVida != null)
        {
            // Resta vida al personaje según el daño por segundo
            barraVida.vidaActual -= danoPorSegundo * Time.deltaTime;
        }
    }
}
