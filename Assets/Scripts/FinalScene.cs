using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class FinalScene : MonoBehaviour
{
    public TextMeshProUGUI texto;

    void Start(){
        if (DataPersistente.haGanado == true){
            texto.text = "Felicidades, Six está con Seven";
            texto.text = "Has ganado con " + 1 + "monedas";
        }else{
            texto.text = "Game Over, Six no está con Seven";

        }
    }

    public void StartGame(){
        Debug.Log("Star game");

        //Cargar una escena
        DataPersistente.monedas = 0;
        SceneManager.LoadScene("SampleScene");
    }
    
    
    public void ExitGame(){
        Debug.Log("Exit game");
        Application.Quit();

    }
}
