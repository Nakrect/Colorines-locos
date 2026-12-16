using UnityEngine;
using System.Collections;

public class modoautomatico : MonoBehaviour
{
    public GameObject[] BloquesColores;
    public bool flag;
    public bool flag2;
    public Coroutine miCorrutina;

    //Corrutina, normalmente privada
    private IEnumerator CorrutinaRotarAutomatico()
    {
        
        cambiarrojo();
        yield return new WaitForSeconds(1.5f);
        cambiaramarillo();
        yield return new WaitForSeconds(1.5f);
        cambiarverde();
        yield return new WaitForSeconds(1.5f);
        flag = false;
        RotarAutomatico();
        




    }
     //ARREGLAR FLAG 2
    //llamada corrutina
    public void RotarAutomatico()

    {
        if (flag == false)
        { 
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());

        }



     
      
    }
      public void DetenerCorrutinas()
      {
        StopAllCoroutines();
      }

      public void DetenerUnaCorrutina()
      {
        StopCoroutine(miCorrutina);
        miCorrutina = null;
        flag = false;
      }



  
    public void cambiarrojo()
    {   //enciendo el indice 0(rojo en este caso) 
        BloquesColores[0].SetActive(true);



        BloquesColores[1].SetActive(false);





        BloquesColores[2].SetActive(false);

    }
    public void cambiaramarillo()
    {   //enciendo el indice 0(amarillo en este caso)
        BloquesColores[1].SetActive(true);



        BloquesColores[0].SetActive(false);





        BloquesColores[2].SetActive(false);

    }
    public void cambiarverde()
    {   //enciendo el indice 0(verde em este caso)
        BloquesColores[2].SetActive(true);



        BloquesColores[1].SetActive(false);





        BloquesColores[0].SetActive(false);

    }



}
