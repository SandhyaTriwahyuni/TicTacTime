using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JamComponentButton : MonoBehaviour
{
    [System.Serializable]
    public class KomponenJam
    {
        public Button button;
        public Sprite deskripsiSprite;
    }

    public List<KomponenJam> semuaKomponen;
    public Image deskripsiImage;
    public BD_ClockInteraction clockManager;

    private bool sedangTerseleksi = false;
    private float waktuTidakKlik = 0f;
    public float waktuTungguLanjut = 3f; // dalam detik

    void Start()
    {
        foreach (KomponenJam komponen in semuaKomponen)
        {
            komponen.button.onClick.AddListener(() => OnKomponenKlik(komponen));
        }

        if (deskripsiImage != null)
        {
            deskripsiImage.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Jika ada komponen yang sedang terseleksi
        if (sedangTerseleksi)
        {
            waktuTidakKlik += Time.deltaTime;
            if (waktuTidakKlik >= waktuTungguLanjut)
            {
                // Lanjutkan jarum jika tidak ada interaksi
                clockManager.SetRunning(true);
                deskripsiImage.gameObject.SetActive(false);
                sedangTerseleksi = false;
                waktuTidakKlik = 0f;
            }
        }
    }

    void OnKomponenKlik(KomponenJam komponen)
    {
        Debug.Log("Komponen diklik: " + komponen.button.gameObject.name);

        if (deskripsiImage != null && komponen.deskripsiSprite != null)
        {
            deskripsiImage.sprite = komponen.deskripsiSprite;
            deskripsiImage.gameObject.SetActive(true);
        }

        clockManager.SetRunning(false);
        sedangTerseleksi = true;
        waktuTidakKlik = 0f;
    }
}
