using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    
    public void StartGame(){
        Debug.Log("Star game");

        //Cargar una escena
        SceneManager.LoadScene("SampleScene");
    }
    
    
    public void ExitGame(){
        Debug.Log("Exit game");
        Application.Quit();

    }
}
