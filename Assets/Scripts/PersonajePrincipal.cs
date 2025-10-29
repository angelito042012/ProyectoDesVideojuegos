using UnityEngine;

public class PersonajePrincipal : MonoBehaviour
{
    // Los valores que son public pueden ser editados desde el Inspector de Unity
    // Los que son private no

    //Valores altos por ahora para la T2
    private float velMovimiento = 10.0f;
    private float velStrafe = 7.0f;

    //private float velMovimiento = 2.0f;
    // No utilizamos velRotacion
    private float velRotacion = 100.0f;
    //private float velStrafe = 2.0f;
    private float ejeX, ejeY;

    public Rigidbody rb;
    public float fuerzaDeSalto = 0;
    public bool puedoSaltar;

    // Caer mas rapido
    public int fuerzaExtra = 5;
    
    //Correr
    //public int velCorrer;

    

    // Collider para Parado y Agachado
    // public CapsuleCollider colParado;
    // public CapsuleCollider colAgachado;

    

    // Parámetros para correr
    /*public float sprintMultiplier = 1.8f; // cuánto más rápido al correr
    private bool estoyCorriendo = false;


    public bool estoyAgachado;

    public bool estoyAtacando;

    public bool quieto;

    public float velInicial;
    public float velAgachado;*/



    // Referencia al componente Animator para cambiar animaciones
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puedoSaltar = false;
        animator = GetComponent<Animator>();

        //velInicial = velMovimiento;
        //velAgachado = velMovimiento * 0.5f;
    }

    void FixedUpdate()
    {
        // Movimiento hacia adelante/atrás
        Vector3 movimiento = new Vector3(0, 0, ejeY) * velMovimiento * Time.deltaTime;
        // Movimiento lateral (strafe)
        Vector3 strafe = new Vector3(ejeX, 0, 0) * velStrafe * Time.deltaTime;

        transform.Translate(movimiento + strafe);
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKey(KeyCode.LeftShift) && !estoyAgachado && puedoSaltar && !estoyAtacando)
        {
            velMovimiento = velCorrer;
            if (ejeY > 0)
            {
                animator.SetBool("isRunning", true);
            }
            else
            {
                animator.SetBool("isRunning", false);
            }
        }
        else
        {
            animator.SetBool("isRunning", false);

            if (estoyAgachado)
            {
                //Mover
                velMovimiento = velAgachado;
            }
            else if (puedoSaltar)
            {
                //Mover:
                velMovimiento = velInicial;
            }
        }*/

        ejeX = Input.GetAxis("Horizontal"); // A (-1) y D (1)
        ejeY = Input.GetAxis("Vertical"); // W (1) y S (-1)

        // Detectar si se está corriendo (Left Shift)
        //estoyCorriendo = Input.GetKey(KeyCode.LeftShift) && Mathf.Abs(ejeY) > 0.01f;





        /*
        Vector3 movimiento = new Vector3(0, 0, ejeY) * velMovimiento * Time.deltaTime;
        transform.Translate(movimiento);

        Vector3 rotacion = new Vector3(0, ejeX, 0) * velRotacion * Time.deltaTime;
        transform.Rotate(rotacion);
        */

        animator.SetFloat("VelX", ejeX);
        animator.SetFloat("VelY", ejeY);

        //animator.SetBool("estoyCorriendo", estoyCorriendo);

        if (puedoSaltar)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                animator.SetBool("saltar", true);
                rb.AddForce(new Vector3(0, fuerzaDeSalto, 0), ForceMode.Impulse);
            }
            animator.SetBool("tocoSuelo", true);
        }
        else
        {
            EstoyCayendo();
        }
    }
    
    public void EstoyCayendo()
    {
        //Caer mas rapido
        rb.AddForce(fuerzaExtra * Physics.gravity);
        //
        animator.SetBool("tocoSuelo", false);
        animator.SetBool("saltar", false);
    }
}
