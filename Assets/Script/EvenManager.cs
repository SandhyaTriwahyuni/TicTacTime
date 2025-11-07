using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EvenManager : MonoBehaviour
{
    [SerializeField] GameObject BedahJam;
    [SerializeField] GameObject Setting;
    [SerializeField] GameObject ModeBelajar;


    public void KembaliBD()
    {
        ModeBelajar.SetActive(true);
        BedahJam.SetActive(false);
        Setting.SetActive(false);
    }

    public void KembaliMB()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Latihan_MB()
    {
        SceneManager.LoadScene("Latihan");
    }

    public void Pengaturan()
    {
        Setting.SetActive(true);
    }

    public void ModeBedah()
    {
        BedahJam.SetActive(true) ;
        ModeBelajar.SetActive(false) ;
        Setting.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
