using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EvenLatihan : MonoBehaviour
{
    [SerializeField] GameObject Setting;

    public void Pengaturan()
    {
        Setting.SetActive(true);
    }

    public void KembaliMB()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
