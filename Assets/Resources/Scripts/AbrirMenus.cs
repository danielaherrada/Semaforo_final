using UnityEngine;

public class AbrirMenus : MonoBehaviour
{
    //Bloque de variables
    public bool estaAbierto = false;
    public bool estaAbiertoAuto = false;
    public bool esta_Abierto_Manual = false;
    // = significa asiganción
    public GameObject panelOpciones;
    public GameObject Boton_Auto;
    public GameObject Boton_Manual;

    void Start()
    {
        estaAbierto = false;
        panelOpciones.SetActive(false);
        estaAbiertoAuto = false;
        Boton_Auto.SetActive(false);
        esta_Abierto_Manual = false;
        Boton_Manual.SetActive(false);
    }


    public void FuncionAbrirMenuOpciones()
    {
        // == significa comprobación
        if(estaAbierto == false)
        {
            //Aquí solo entra si se cumple la condición del if
            
            //Cambio el valor de bool
            estaAbierto = true;
            //Desactivo el GameObject del panel que he pasado por referencia arrastrando en Unity
            panelOpciones.SetActive(true);
            //Lanzo un mensaje en la consola
            Debug.Log("El menú está abierto");
            
        }
        else //Si la condición del if no se cumple entra aquí
        {
            //Cambio el valor de bool
            estaAbierto = false;
            //Desactivo el GameObject del panel que he pasado por referencia arrastrando en Unity
            panelOpciones.SetActive(false);
            //Lanzo un mensaje en la consola
            Debug.Log("El menú está cerrado");
        }
    }

    public void Funcion_mostrar_auto()
    {
        if (estaAbiertoAuto == false)
        {
            estaAbiertoAuto = true;
            esta_Abierto_Manual = false;
            Boton_Auto.SetActive(true);
            Boton_Manual.SetActive(false);
            Debug.Log("El botón está abierto");
        }
        else 
        {
            estaAbiertoAuto = false;
            esta_Abierto_Manual = true;
            Boton_Auto.SetActive(false);
            Boton_Manual.SetActive(true);
            Debug.Log("El botón está cerrado");
        }
    }

    public void Funcion_mostrar_manual()
    {
        if (esta_Abierto_Manual == false)
        {
            esta_Abierto_Manual = true;
            estaAbiertoAuto = false;
            Boton_Manual.SetActive(true);
            Boton_Auto.SetActive(false);
            Debug.Log("El botón está abierto");

        }
        else 
        {
            esta_Abierto_Manual = false;
            estaAbiertoAuto = true;
            Boton_Manual.SetActive(false);
            Boton_Auto.SetActive(true);
            Debug.Log("El botón está cerrado");
        }
    }

}
