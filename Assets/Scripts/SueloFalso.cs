using UnityEngine;

public class SueloFalso : MonoBehaviour
{
    //public MovimientoJugador jugador;

    void OnTriggerEnter2D(Collider2D other) {
        //jugador.tocaSuelo = true;
        gameObject.SetActive(false);
        
      
            // Destruir un objeto
            // Destroy(gameObject);
    }

    void OnTriggerExit2D(Collider2D other){
        //La variable tocaSuelo de Movimientojugador sea false
        //jugador.tocaSuelo = false;
    }
        
}
