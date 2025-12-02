using UnityEngine;

public class PruebaDano : MonoBehaviour
{

    public GameObject golpeMano;

    //public LogicaBarraVida logicaBarraVidaJugador;
    //public LogicaBarraVida logicaBarraVidaEnemigo;
    public float dano = 10.0f;
    private bool golpeActivo = false; // Bandera para controlar si el golpe está activo
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            //logicaBarraVidaJugador.vidaActual -= dano;
            golpeActivo = true;

            golpeMano.SetActive(true);
            // Desactiva el objeto después de un corto período de tiempo
            Invoke("DesactivarGolpeMano", 1f); // 1 segundo de duración del golpe
        }
    }

    void DesactivarGolpeMano()
    {
        golpeMano.SetActive(false);
        golpeActivo = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (golpeActivo)
        {
            LogicaBarraVida barraVida = other.GetComponent<LogicaBarraVida>();
            if (barraVida != null)
            {
                barraVida.vidaActual -= dano;
            }
        }
        
    }
}
