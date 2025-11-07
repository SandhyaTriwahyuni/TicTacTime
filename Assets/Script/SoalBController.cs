using UnityEngine;
using TMPro;

public class SoalBController : MonoBehaviour
{
    public RectTransform jarumJam;
    public RectTransform jarumMenit;
    public TMP_Text textJam;
    public TMP_Text textMenit;

    private int jamPlayer;
    private int menitPlayer;

    public void SetSoal(int jam, int menit)
    {
        jarumJam.localEulerAngles = new Vector3(0, 0, -((jam % 12) * 30));
        jarumMenit.localEulerAngles = new Vector3(0, 0, -(menit * 6));
    }

    public void UpJam()
    {
        jamPlayer++;
        if (jamPlayer > 12) jamPlayer = 1;
        UpdateJamText();
    }

    public void DownJam()
    {
        jamPlayer--;
        if (jamPlayer < 1) jamPlayer = 12;
        UpdateJamText();
    }

    public void UpMenit()
    {
        menitPlayer += 5;
        if (menitPlayer >= 60) menitPlayer = 0;
        UpdateMenitText();
    }

    public void DownMenit()
    {
        menitPlayer -= 5;
        if (menitPlayer < 0) menitPlayer = 55;
        UpdateMenitText();
    }

    private void UpdateJamText()
    {
        textJam.text = jamPlayer.ToString("D2");
    }

    private void UpdateMenitText()
    {
        textMenit.text = menitPlayer.ToString("D2");
    }

    public bool CekJawaban(int jamBenar, int menitBenar)
    {
        return jamPlayer == jamBenar && menitPlayer == menitBenar;
    }
}
