using UnityEngine;

public class PlataformaMove : MonoBehaviour
{
    public float minPlatX;
    public float frecuencia;
    public float amplitud;
        
    void Update(){
        //DecidirDireccion();
        Move();
    }

    void Move(){
        transform.position = new Vector3 (minPlatX + amplitud * Mathf.Cos( frecuencia * Time.time), transform.position.y, 0);
    }

    /*void DecidirDireccion(){
        if (transform.position.x >= minPlatX){
            int direccion = 1;
            transform.position += new Vector3(velocidad * Time.deltaTime, 0, 0);
        }

        if (transform.position.x >= maxPlatX){
            int direccion = -1;
            transform.position += new Vector3(velocidad * Time.deltaTime, 0, 0);
        } 
        
    }*/
}
