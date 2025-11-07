using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClockManager : MonoBehaviour
{
    public RectTransform JarumJam;
    public RectTransform JarumMenit;
    public TMP_Text TextJam;
    public TMP_Text TextMenit;
    public TMP_Text KeteranganJam;

    public void UpdateTimeFromRotation()
    {
        float rotJam = JarumJam.eulerAngles.z;
        float rotMenit = JarumMenit.eulerAngles.z;

        int jam_mb = Mathf.RoundToInt(-rotJam / 30f) % 12;
        int menit_mb = Mathf.RoundToInt(-rotMenit / 6f) % 60;
        menit_mb = (menit_mb % 60 + 60) % 60;

        if (jam_mb <= 0) jam_mb += 12;

        TextJam.text = jam_mb.ToString("D2");
        TextMenit.text = menit_mb.ToString("D2");

        if (menit_mb == 0)
        {
            KeteranganJam.text = $"Pukul {jam_mb:D2}";
        }
        else
        {
            KeteranganJam.text = $"Pukul {jam_mb:D2} lewat {menit_mb} menit";
        }
    }
}
