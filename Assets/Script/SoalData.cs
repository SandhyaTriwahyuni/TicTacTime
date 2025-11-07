using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Soal
{
    public enum JenisSoal { A, B }
    public JenisSoal jenis;
    public int jam;    
    public int menit;
    public bool sudahDipakai = false;
}

[CreateAssetMenu(fileName = "BankSoal", menuName = "Game/Bank Soal")]
public class SoalData : ScriptableObject
{
    public List<Soal> daftarSoal;
}
