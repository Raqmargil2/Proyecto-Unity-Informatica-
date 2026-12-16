using UnityEngine;

public class DetectorSuelo : MonoBehaviour
{
    public MovimientoJugador jugador;

    void OnTriggerEnter2D(Collider2D other){
        //La variable tocaSuelo de Movimientojugador sea true
        jugador.tocaSuelo = true;
    }

    void OnTriggerStay2D(Collider2D other) {
        jugador.tocaSuelo = true;

    }

    void OnTriggerExit2D(Collider2D other){
        //La variable tocaSuelo de Movimientojugador sea false
        jugador.tocaSuelo = false;
    }
  
}
