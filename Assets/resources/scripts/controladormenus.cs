using UnityEngine;

public class controladormenus : MonoBehaviour
{
    public GameObject panel;
    public bool estaOn;
    void start()
    {
        panel.SetActive(false);


    }
    public void controlPanel()
    { 
        if(estaOn==false)
        {
            estaOn = true;
            panel.SetActive(true);
            Debug.Log("He abierto el panel");
        }
        else 
        {
            estaOn = false;
            panel.SetActive(false);
            Debug.Log("He abierto el panel");
        }



    }

}

    
