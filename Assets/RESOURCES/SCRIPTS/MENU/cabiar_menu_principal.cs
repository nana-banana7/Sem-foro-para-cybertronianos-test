using UnityEngine;
using UnityEngine.SceneManagement;

public class cambiar_menu_principal : MonoBehaviour
{
    //Funcion para ir al menú
    public void IrMenu()
    {
        SceneManager.LoadScene("Interfaz");
    }
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }
}