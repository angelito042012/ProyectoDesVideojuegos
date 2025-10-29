using UnityEngine;

public class CameraMouse : MonoBehaviour
{
    public float sensibilidad = 2.0f;
    public Transform objetivo; // El personaje al que sigue la cámara
    private float rotacionX = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Oculta y bloquea el cursor

    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidad;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -60f, 60f); // Limita el ángulo vertical

        // Rota alrededor del objetivo (personaje)
        transform.LookAt(objetivo);
        objetivo.Rotate(0, mouseX, 0);
        transform.rotation = Quaternion.Euler(rotacionX, objetivo.eulerAngles.y, 0);
    }
}
