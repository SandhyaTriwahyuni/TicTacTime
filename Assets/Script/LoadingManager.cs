using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] private GameObject loadingScreen;


    [SerializeField] private Slider loadingSlider;
    // Start is called before the first frame update
    public void LoadLevelBTN(string LevelToLoad)
    {
        StartCoroutine(LoadLevelASync(LevelToLoad));
    }

    IEnumerator LoadLevelASync(string LevelToLoad)
    {

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(LevelToLoad);
        loadOperation.allowSceneActivation = false; 

        loadingScreen.SetActive(true);

        float fakeProgress = 0f;
        float minLoadTime = 3f; // detik
        float elapsedTime = 0f;

        while (!loadOperation.isDone)
        {
            // Progress asli dari Unity
            float realProgress = Mathf.Clamp01(loadOperation.progress / .9f);

            // Buat progress palsu yang jalan sesuai waktu minimum
            elapsedTime += Time.deltaTime;
            fakeProgress = Mathf.Clamp01(elapsedTime / minLoadTime);

            // Ambil nilai yang lebih kecil agar animasi tetap smooth
            loadingSlider.value = Mathf.Min(realProgress, fakeProgress);

            // Kalau progress asli sudah penuh dan waktu minimum terpenuhi → aktifkan scene
            if (loadingSlider.value >= 1f && elapsedTime >= minLoadTime)
            {
                loadOperation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
