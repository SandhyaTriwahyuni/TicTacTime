using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSFX : MonoBehaviour
{
    
    public void HoverSound()
    {
        SoundManager.Instance.PlaySound2D("Hover");
        //Debug.Log("Kepanggil Soun hover");
    }

    public void ClickSound()
    {
        SoundManager.Instance.PlaySound2D("Klik");
        //Debug.Log("Kepanggil Soun klick");
    }

    public void UpSound()
    {
        SoundManager.Instance.PlaySound2D("Up");
        //Debug.Log("Kepanggil Soun Up");
    }


    public void JamKlik()
    {
        SoundManager.Instance.PlaySound2D("KlikJam");
        //Debug.Log("Kepanggil Soun JamKlik");
    }

    public void JamHover()
    {
        SoundManager.Instance.PlaySound2D("HoverJam");
        //Debug.Log("Kepanggil Soun JamHover");
    }

}
