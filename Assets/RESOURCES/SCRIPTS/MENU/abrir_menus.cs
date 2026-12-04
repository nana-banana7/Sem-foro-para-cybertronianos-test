using UnityEngine;

public class abrir_menus : MonoBehaviour
{
    //bloque de variables
    public bool estaAbierto = false;
    //= significa asignación
    public GameObject PanelOpciones;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void AbrirMenuOpciones()
    {
        //== significa comprovacion
        if (estaAbierto == true)
        {
            //aqui solo entra si se cumple la condicion del if
            //cambio de valor el bool
            estaAbierto = false;
            //desactivo el Gameobget que he pasado por referencia arrastrado en Unity 
            Debug.Log("El menu esta cerrado");
            //lanzo un mensaje en la consola
            PanelOpciones.SetActive(false);

        }
        //else si lo de ariva no se cumple
        else
        {
            estaAbierto = true;
            Debug.Log("El menu esta abierto");
            PanelOpciones.SetActive(true);
        }



        //aqui salta si no se cumple la conficion
    }
}