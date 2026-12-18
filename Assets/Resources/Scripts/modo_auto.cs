using UnityEngine;
using System.Collections;

public class modo_auto : MonoBehaviour
{
    //Bloque de Variables
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine miCorrutina;


    //Corrutina
    private IEnumerator FuncionAutomatico()
    {
        CambiarRojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        //Bajo la bandera para volver a entrar en la función
        flag = false;
        IniciarAutomatico();
    }
    //Función que inicia la corrutina
    public void IniciarAutomatico()
    {
        if (flag == false)
        {
            //Subo la bandera para no poder entrar
            flag = true;
            //Llama a la corrutina
            miCorrutina = StartCoroutine(FuncionAutomatico());
        }
    }
 
    public void DetenerUnaCorrutina()
    {
       //Detiene la corrutina que le he especificado, en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Luego tiene que borrarse
        miCorrutina = null;
    }

    public void CambiarRojo()
    {
        //Cojo el índice 0 del array que sé que es el rojo y lo enciendo
        BloquesColores[0].SetActive(true);
        //Cojo los índices 1 y 2 que son el bloque amarillo y el bloque verde y los apago
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde ()
    {
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
   
    
 






}
