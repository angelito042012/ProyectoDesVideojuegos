using UnityEngine;

public class LogicaCabeza : MonoBehaviour
{
    public int contadorDeColision = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    // - != "npc" es para que no detecte colisiones con npcs

    void OnTriggerEnter(Collider other)
    {
        if (other.tag != "NPC")
        {
            contadorDeColision++;
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.tag != "NPC")
        {
            contadorDeColision--;
        }
    }
}
