using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstruksiManager : MonoBehaviour
{
    public GameObject background;
    public GameObject instruksiA;
    public GameObject instruksiB;
    public GameObject buttonNextA;
    public GameObject buttonNextB;
    public GameObject buttonTutup;

    private bool fromClue = false;

    public LatihanManager latihanManager;

    void Start()
    {
        ShowInstruksiA(false); 
    }

    public void ShowInstruksiA(bool isFromClue)
    {
        latihanManager.PauseTimer();
        fromClue = isFromClue;
        background.SetActive(true);
        instruksiA.SetActive(true);
        instruksiB.SetActive(false);
        buttonTutup.SetActive(true);

        // Jika dari Clue → hilangkan tombol Next
        buttonNextA.SetActive(!isFromClue);
        buttonNextB.SetActive(false);
    }

    public void ShowInstruksiB(bool isFromClue)
    {
        latihanManager.PauseTimer();
        fromClue = isFromClue;
        background.SetActive(true);
        instruksiA.SetActive(false);
        instruksiB.SetActive(true);
        buttonTutup.SetActive(true);

        buttonNextA.SetActive(false);
        buttonNextB.SetActive(!isFromClue);
    }

    public void NextToB()
    {
        ShowInstruksiB(false);
    }

    public void NextToA()
    {
        ShowInstruksiA(false);
    }


    public void CloseInstruksi()
    {
        latihanManager.ResumeTimer();
        background.SetActive(false);
        instruksiA.SetActive(false);
        instruksiB.SetActive(false);
        buttonNextA.SetActive(false);
        buttonNextB.SetActive(false);
        buttonTutup.SetActive(false);
    }
}
