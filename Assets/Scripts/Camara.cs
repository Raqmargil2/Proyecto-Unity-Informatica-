using UnityEngine;


public class MovimientoCamara : MonoBehaviour
{
    public MovimientoJugador jugador;
    public MovimientoJugador jugador2;

    public float zCamara = -10;

    public float FieldOfView;
    public float maxFOV = 90;
    public float minFOV = 20;

    public float maxDistancia = 10;
    public float minDistancia = 0;
    
    void Start() {
        //Para empezar con el zoom de la camara 
        FieldOfView = 60.0f;
    }

    
    void LateUpdate(){
        float x_centro = (jugador.transform.position.x + jugador2.transform.position.x)/2;
        float y_centro = (jugador.transform.position.y + jugador2.transform.position.y)/2;

        Vector3 destino = new Vector3 (x_centro, y_centro, zCamara);
        Vector3 origen = transform.position;

        // Recorrer solo un 10% de la distancia entre la posicion original y el destino
        transform.position = Vector3.Lerp (origen, destino, 0.05f);
        
        // TODO: calcular distancia
        float distancia = Vector3.Distance(jugador.transform.position, jugador2.transform.position);
        Camera.main.fieldOfView = CalcularFOV(distancia); 
    }

    float CalcularFOV(float distanciaEntreJugadores) {
        float fov = ((maxFOV - minFOV)/(maxDistancia - minDistancia) * distanciaEntreJugadores + minFOV);
        return fov;
    }
    


    // Para haver pruebas de valores que vengan bien:
    /*void OnGUI()
    {
        //Set up the maximum and minimum values the Slider can return (you can change these)
        float max, min;
        max = 150.0f;
        min = 20.0f;
        //This Slider changes the field of view of the Camera between the minimum and maximum values
        m_FieldOfView = GUI.HorizontalSlider(new Rect(20, 20, 100, 40), m_FieldOfView, min, max);
    }
    */
}
