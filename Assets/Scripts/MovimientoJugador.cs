using UnityEngine;
using UnityEditor.Animations;  //Para que funcione AnimatorVontroller

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad;
    public float fuerzaSalto;
    
    // Referencia al Rigidbody
    public Rigidbody2D rb; 

    public bool tocaSuelo;

    public Animator animator;


    // Start is called once 
    void Start()
    {
        Debug.Log("Start Llamado");
    }


    // Update is called todo el rato
    void Update()
    {
        Move();
        Jump();
    }


    void Move(){
        bool caminando = false;
        int direccion = +1; //+1 o -1 segun donde mire

        //Mover a la derecha      
        if (Input.GetKey("d")){
        caminando = true;
        transform.position += new Vector3(velocidad * Time.deltaTime, 0, 0);
        }

        //Mover a la izquierda
        if (Input.GetKey("a")){
        caminando = true;
        direccion = -1;
        transform.position += new Vector3(-velocidad * Time.deltaTime, 0, 0);
        }

       

        
        animator.SetBool("caminando", caminando);
        transform.localScale = new Vector3(direccion, 1, 1);
    }


    void Jump(){
        //Saltar con fisicas
        if (Input.GetKeyDown("space") && tocaSuelo){
            rb.AddForce(transform.up * fuerzaSalto);
        }
    }

    
}

// Como deberia ser el final del juego
//DataPersistente.haGanado = true;
// SceneManager.LoadScene("FinalScene");
