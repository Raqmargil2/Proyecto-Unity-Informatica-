using UnityEngine;
using TMPro;
using System.Collections;

public class Moneda : MonoBehaviour
{
    public TextMeshProUGUI texto;
    public ParticleSystem particles;
    public SpriteRenderer sprite;

    void Start(){
        particles.Stop();
    }

    void CogerMoneda(){
        particles.Play();
        sprite.enabled = false;

        // Ejecutar un metodo dentro de 1 segundo
        //Invoke("ActualizarTexto", 1);

        // Tambien se puede hacer en una corrutina
        StartCoroutine("ActualizarTextoCoroutine");

        // Destruir un objeto despues de 3 segundos
        Destroy(gameObject, 3);

    }
    
    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player")){
            CogerMoneda();
        }        
    }

    // La corrutina
    IEnumerator ActualizarTextoCoroutine() {
        yield return new WaitForSeconds(10);
        texto.text = "1";
    }


    void ActualizarTexto(){
        texto.text = "1";
    }

    void OnTriggerExit2D(Collider2D other) {
    }

    void OnTriggerStay2D(Collider2D other) {

    }



}

