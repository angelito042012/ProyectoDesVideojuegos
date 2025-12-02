using UnityEngine;

public class PersonajePrincipal : MonoBehaviour
{
    // Los valores que son public pueden ser editados desde el Inspector de Unity
    // Los que son private no

    //Valores altos por ahora para la T2
    public float velMovimiento = 5.0f;
    public float velStrafe = 5.0f;

    //private float velMovimiento = 2.0f;
    // No utilizamos velRotacion
    public float velRotacion = 100.0f;

    //cambio de collider
    public CapsuleCollider colParado;
    public CapsuleCollider colAgachado;
    public GameObject cabeza;
    public LogicaCabeza logicaCabeza;
    public bool estoyAgachado;

    
    public float ejeX, ejeY;

    public Rigidbody rb;

    //Fuerza para saltar
    public float fuerzaDeSalto = 7.0f;
    public bool puedoSaltar;

    // Caer mas rapido
    public float fuerzaExtra = 0.35f;

    // Agachado
    public float velocidadInicial;
    public float velocidadAgachado;

    // Atacar con la mano

    public bool estoyAtacando;
    public bool avanzoSolo;
    public float impulsoDeGolpe = 10f;

    //Correr
    public int velCorrer = 10;

    //Con Espada

    public bool conEspada;

    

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
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puedoSaltar = false;
        animator = GetComponent<Animator>();

        velocidadInicial = velMovimiento;
        velocidadAgachado = velMovimiento * 0.5f;

    }

    void FixedUpdate()
    {
        if (!estoyAtacando)
        {
            // Movimiento hacia adelante/atrás
            Vector3 movimiento = new Vector3(0, 0, ejeY) * velMovimiento * Time.deltaTime;
            // Movimiento lateral (strafe)
            Vector3 strafe = new Vector3(ejeX, 0, 0) * velStrafe * Time.deltaTime;

            transform.Translate(movimiento + strafe);
        }
        

        if (avanzoSolo)
        {
            rb.linearVelocity = transform.forward * impulsoDeGolpe;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift) && !estoyAgachado && puedoSaltar && !estoyAtacando)
        {
            velMovimiento = velCorrer;
            if (ejeY > 0)
            {
                animator.SetBool("correr", true);
            }
            else
            {
                animator.SetBool("correr", false);
            }
        }
        else
        {
            animator.SetBool("correr", false);

            if (estoyAgachado)
            {
                //Mover:
                velMovimiento = velocidadAgachado;
            }
            else if (puedoSaltar)
            {
                //Mover:
                velMovimiento = velocidadInicial;
            }
        }

        ejeX = Input.GetAxis("Horizontal"); // A (-1) y D (1)
        ejeY = Input.GetAxis("Vertical"); // W (1) y S (-1)

        // Detectar ataque (P)
        if (Input.GetKeyDown(KeyCode.P) && puedoSaltar && !estoyAtacando)
        {
            if (conEspada)
            {
                animator.SetTrigger("golpeoEspada");
                estoyAtacando = true;
            }
            else
            {
                animator.SetTrigger("golpeo");
                estoyAtacando = true;
            }
            
        }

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

            if (!estoyAtacando)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    animator.SetBool("saltar", true);
                    rb.AddForce(new Vector3(0, fuerzaDeSalto, 0), ForceMode.Impulse);
                }

                // Se debe mantener presionada la tecla control izquierdo para agacharse
                if (Input.GetKey(KeyCode.LeftControl))
                {
                    animator.SetBool("agachado", true);
                    //velMovimiento = velocidadAgachado;

                    //cambio de collider
                    colAgachado.enabled = true;
                    colParado.enabled = false;

                    cabeza.SetActive(true);
                    estoyAgachado = true;
                }
                else
                {
                    if(logicaCabeza.contadorDeColision <= 0)
                    {
                        animator.SetBool("agachado", false);
                        //velMovimiento = velocidadInicial;

                        //cambio de collider
                        cabeza.SetActive(false);
                        colAgachado.enabled = false;
                        colParado.enabled = true;
                        estoyAgachado = false;
                    }
                    
                }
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

    public void DejeDeGolpear()
    {
        estoyAtacando = false;
        //avanzoSolo = false;
    }

    public void AvanzoSolo()
    {
        avanzoSolo = true;

    }
    
    public void DejoDeAvanzar()
    {
        avanzoSolo = false;
    }
}
