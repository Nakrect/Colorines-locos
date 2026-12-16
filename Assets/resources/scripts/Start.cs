using UnityEngine;
using UnityEngine.SceneManagement;

public class Start : MonoBehaviour

{
    //funcion=Void, en este caso para cambiar de escena
    public void IrGameplay()
    {
        //cambia a gameplay
        SceneManager.LoadScene("Gameplay");
        //mensajes de comprovaccion
        Debug.Log("He cambiado de escena");
     }


}
