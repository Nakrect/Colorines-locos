using UnityEngine;
using UnityEngine.SceneManagement;

public class goback : MonoBehaviour

{
    //funcion=Void, en este caso para cambiar de escena
    public void Irmenu()
    {
        //cambia a gameplay
        SceneManager.LoadScene("menu");
        //mensajes de comprovaccion
        Debug.Log("He cambiado de escena");
    }


}
