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
    
    //Plataforma con foce, 6 sigue en la plat cuando se mueve
}
