using UnityEngine;

public class CogerArmas : MonoBehaviour
{
    public GameObject[] armas;

    //Animacion arma

    public PersonajePrincipal personajePrincipal;

    public float[] danos; //array para valores de daño
    public PruebaDano pruebaDano; //referencia al script PruebaDano

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (armas.Length > 0 && danos.Length > 0)
        {
            pruebaDano.dano = 10;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Función para desactivar armas, no necesaria en el juego por ahora
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            DesactivarArmas();
        }
    }

    public void ActivarArmas(int numero)
    {
        for (int i = 0; i < armas.Length; i++)
        {
            armas[i].SetActive(false);
        }
        armas[numero].SetActive(true);

        // Cambiar el daño según el arma equipada
        if (numero < danos.Length)
        {
            pruebaDano.dano = danos[numero];
        }

        //Animacion de espada
        personajePrincipal.conEspada = true;
    }
    
    private void DesactivarArmas()
    {
        for (int i = 0; i < armas.Length; i++)
        {
            armas[i].SetActive(false);
        }

        pruebaDano.dano = 10; //golpe normal

        //Animacion de espada
        personajePrincipal.conEspada = false;
    }

}
