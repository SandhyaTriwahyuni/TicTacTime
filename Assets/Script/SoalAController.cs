using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SoalAController : MonoBehaviour
{
    public TMP_Text textJam;
    public TMP_Text textMenit;
    public RectTransform jarumJam;
    public RectTransform jarumMenit;

    private int jawabanJam;
    private int jawabanMenit;

    private float rotasiAwalJam;
    private float rotasiAwalMenit;

    private Vector2 dragStartPos;
    private bool dragJarumJam;
    private bool dragJarumMenit;

    public void SetSoal(int jam, int menit)
    {
        textJam.text = jam.ToString("D2");
        textMenit.text = menit.ToString("D2");
    }

    public void MulaiDragJarumJam()
    {
        dragStartPos = Input.mousePosition;
        rotasiAwalJam = jarumJam.eulerAngles.z;
        dragJarumJam = true;
    }

    public void DragJarumJam()
    {
        if (!dragJarumJam) return;

        Vector2 dir = (Vector2)Input.mousePosition - (Vector2)jarumJam.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        jarumJam.rotation = Quaternion.Euler(0, 0, angle - 90);
    }

    public void MulaiDragJarumMenit()
    {
        dragStartPos = Input.mousePosition;
        rotasiAwalMenit = jarumMenit.eulerAngles.z;
        dragJarumJam = false; 
    }

    public void DragJarumMenit()
    {
        Vector2 dir = (Vector2)Input.mousePosition - (Vector2)jarumMenit.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        jarumMenit.rotation = Quaternion.Euler(0, 0, angle - 90);
    }


    public void SelesaiDrag()
    {
        dragJarumJam = false;
        dragJarumMenit = false;
    }


    public bool CekJawaban(int jamBenar, int menitBenar)
    {
        int jamPlayer = Mathf.RoundToInt((-jarumJam.eulerAngles.z + 360) % 360 / 30) % 12;
        if (jamPlayer == 0) jamPlayer = 12;

        int menitPlayer = Mathf.RoundToInt((-jarumMenit.eulerAngles.z + 360) % 360 / 6) % 60;

        return jamPlayer == jamBenar && menitPlayer == menitBenar;
    }
}
