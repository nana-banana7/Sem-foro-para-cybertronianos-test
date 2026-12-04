using UnityEngine;
using System.Collections;
public class modoauto : MonoBehaviour
{
    public GameObject[] bloquecolores;
    public bool flag;
    private Coroutine miCorrutina;

   private IEnumerator CorrutinaRotarAutomatico()
   {
        CambiarARojo();
        yield return new WaitForSeconds(2.5F);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5F);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5F);
        flag = false;
        RotarAutomatico();
   }
   public void RotarAutomatico()
   {
        if (flag == false)
        {
            flag = true;
         StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    public void DetenerModoAuto()
    {
        //Detengo todas las corrutinas
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        //Detener en concreto una corrutina que se llama miCorrutina
        StopCoroutine(miCorrutina);
        //Buena práctica,vacío la variable de la corrutina
        miCorrutina = null;
    }


    public void CambiarARojo()
    {
        //Enciendo el indice del array de bloques, que es el rojo
        bloquecolores[0].SetActive(true);
        bloquecolores[1].SetActive(false);
        bloquecolores[2].SetActive(false);

    }

    public void CambiarAAmarillo()
    {
        bloquecolores[1].SetActive(true);
        bloquecolores[0].SetActive(false);
        bloquecolores[2].SetActive(false);
    }

    public void CambiarAVerde()
    {
        bloquecolores[2].SetActive(true);
        bloquecolores[0].SetActive(false);
        bloquecolores[1].SetActive(false);
    }
}