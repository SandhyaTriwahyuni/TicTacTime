using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EvenMainMenu : MonoBehaviour
{
    [SerializeField] GameObject Setting;
    public void ModeBelajar()
    {
        SceneManager.LoadScene("ModeBelajar");
    }

    public void Latihan()
    {
        SceneManager.LoadScene("Latihan");
    }

    public void Pengaturan()
    {
        Setting.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
