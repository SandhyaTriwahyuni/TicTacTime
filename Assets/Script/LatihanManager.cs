using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class LatihanManager : MonoBehaviour
{
    // Referensi data soal dan panel UI
    public SoalData bankSoal;
    public GameObject panelSoalA;
    public GameObject panelSoalB;
    public Slider timeSliderA;
    public Slider timeSliderB;
    public TMP_Text levelText;
    public TMP_Text skorText;

    // Controller untuk soal A dan B
    public SoalAController soalAController;
    public SoalBController soalBController;

    // Variabel level, indeks soal, skor, dan waktu per soal
    private int levelSekarang = 1;
    private int indexSoal = 0;
    private int skor = 0;
    private float waktuPerSoal;

    // Panel feedback benar/salah
    public GameObject panelBenar;
    public GameObject panelSalah;

    // List soal untuk level saat ini
    private List<Soal> soalLevel;

    // Panel hasil akhir level
    public GameObject panelHasil;
    public TMP_Text textNilai;
    public TMP_Text textBenar;
    public TMP_Text textSalah;

    private int totalBenar = 0;
    private int totalSalah = 0;

    // Tombol navigasi hasil
    public GameObject buttonUlangLevel;
    public GameObject buttonLanjutLevel;

    // Panel khusus untuk level terakhir (selesai)
    public GameObject panelLevelSelesai;
    public TMP_Text textLSNilai;
    public TMP_Text textLSBenar;
    public TMP_Text textLSSalah;

    // Variabel kontrol timer
    private bool isPaused = false;
    private Coroutine currentTimer;


    void Start()
    {
        // Mulai dari level 1 saat game dimulai
        MulaiLevel(1);
    }

    public void MulaiLevel(int level)
    {
        // Set level dan reset variabel
        levelSekarang = level;
        levelText.text = "Level " + level;

        soalLevel = AmbilSoalUntukLevel(level);
        indexSoal = 0;
        skor = 0;
        totalBenar = 0;
        totalSalah = 0;

        SetWaktuLevel(level);
        MulaiSoal();
    }

    // Set waktu per soal sesuai tingkat level
    void SetWaktuLevel(int level)
    {
        if (level == 1) waktuPerSoal = 60;
        else if (level == 2) waktuPerSoal = 45;
        else waktuPerSoal = 30;
    }

    // Ambil kumpulan soal untuk tiap level
    List<Soal> AmbilSoalUntukLevel(int level)
    {
        List<Soal> list = new List<Soal>();
        if (level == 1)
        {
            list.AddRange(AmbilSoal(Soal.JenisSoal.A, 3));
            list.AddRange(AmbilSoal(Soal.JenisSoal.B, 3));
        }
        else if (level == 2)
        {
            list.AddRange(AmbilSoal(Soal.JenisSoal.A, 5));
            list.AddRange(AmbilSoal(Soal.JenisSoal.B, 5));
        }
        else
        {
            list.AddRange(AmbilSoal(Soal.JenisSoal.A, 7));
            list.AddRange(AmbilSoal(Soal.JenisSoal.B, 8));
        }
        return list;
    }

    // Ambil soal acak dari bank soal
    List<Soal> AmbilSoal(Soal.JenisSoal jenis, int jumlah)
    {
        // Filter soal berdasarkan jenis dan belum dipakai
        List<Soal> list = bankSoal.daftarSoal.FindAll(s => s.jenis == jenis && !s.sudahDipakai);

        // Acak urutan soal (Fisher-Yates shuffle sederhana)
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            Soal temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }

        // Ambil sejumlah soal sesuai parameter
        List<Soal> soalTerpilih = list.GetRange(0, Mathf.Min(jumlah, list.Count));

        // Tandai soal sudah dipakai
        foreach (var soal in soalTerpilih)
        {
            soal.sudahDipakai = true;
        }

        return soalTerpilih;
    }

    // Mulai soal berdasarkan index saat ini
    void MulaiSoal()
    {
        if (indexSoal >= soalLevel.Count)
        {
            SelesaiLevel();
            return;
        }

        Soal soal = soalLevel[indexSoal];

        // Aktifkan panel sesuai jenis soal
        bool soalA = soal.jenis == Soal.JenisSoal.A;
        panelSoalA.SetActive(soalA);
        panelSoalB.SetActive(!soalA);

        // Reset slider waktu
        timeSliderA.gameObject.SetActive(soalA);
        timeSliderB.gameObject.SetActive(!soalA);

        // Set soal dan mulai timer
        if (soalA)
        {
            soalAController.SetSoal(soal.jam, soal.menit);
            currentTimer = StartCoroutine(TimeAttack(timeSliderA));
        }
        else
        {
            soalBController.SetSoal(soal.jam, soal.menit);
            currentTimer = StartCoroutine(TimeAttack(timeSliderB));
        }
    }

    // Coroutine timer untuk soal
    IEnumerator TimeAttack(Slider slider)
    {
        float waktu = waktuPerSoal;
        slider.maxValue = waktuPerSoal;

        while (waktu > 0)
        {
            if (!isPaused)
            {
                waktu -= Time.deltaTime;
                slider.value = waktu;
            }
            yield return null;
        }

        // Jika waktu habis otomatis periksa jawaban
        if (!isPaused)
            PeriksaJawaban();
    }

    public void PauseTimer() { isPaused = true; }
    public void ResumeTimer() { isPaused = false; }

    // Mengecek jawaban pemain
    public void PeriksaJawaban()
    {
        if (indexSoal < 0 || indexSoal >= soalLevel.Count)
            return;

        StopAllCoroutines(); // stop timer

        Soal soal = soalLevel[indexSoal];
        bool benar = false;

        if (soal.jenis == Soal.JenisSoal.A)
            benar = soalAController.CekJawaban(soal.jam, soal.menit);
        else
            benar = soalBController.CekJawaban(soal.jam, soal.menit);

        // Feedback benar/salah
        if (benar)
        {
            totalBenar++;
            skor = HitungNilai();
            StartCoroutine(TampilkanPanel(panelBenar, 3f));
            SoundManager.Instance.PlaySound2D("Benar");
        }
        else
        {
            totalSalah++;
            skor = HitungNilai();
            StartCoroutine(TampilkanPanel(panelSalah, 3f));
            SoundManager.Instance.PlaySound2D("Salah");
        }
    }

    // Eksekusi saat semua soal selesai
    void SelesaiLevel()
    {
        Debug.Log("Level selesai! Skor akhir: " + skor);
        TampilkanHasil();
    }

    // Coroutine menampilkan panel feedback beberapa detik
    private IEnumerator TampilkanPanel(GameObject panel, float durasi)
    {
        panel.SetActive(true);
        yield return new WaitForSeconds(durasi);
        panel.SetActive(false);

        indexSoal++;
        Debug.Log($"Index soal sekarang: {indexSoal} / {soalLevel.Count}");

        if (indexSoal < soalLevel.Count)
        {
            MulaiSoal();
        }
        else
        {
            Debug.Log("Semua soal selesai, tampilkan hasil");
            TampilkanHasil();
        }
    }

    // Menampilkan hasil akhir level
    private void TampilkanHasil()
    {
        panelSoalA.SetActive(false);
        panelSoalB.SetActive(false);

        int nilai = HitungNilai();

        // Kondisi khusus: level 3 dengan nilai >= 70
        if (levelSekarang == 3 && nilai >= 70)
        {
            panelLevelSelesai.SetActive(true);
            textLSNilai.text = "Nilai: " + nilai;
            textLSBenar.text = "Benar: " + totalBenar;
            textLSSalah.text = "Salah: " + totalSalah;
            return;
        }

        panelHasil.SetActive(true);
        textNilai.text = "Nilai: " + nilai;
        textBenar.text = "Benar: " + totalBenar;
        textSalah.text = "Salah: " + totalSalah;

        // Tentukan tombol yang aktif berdasarkan nilai
        if (nilai >= 70)
        {
            buttonLanjutLevel.SetActive(true);
            buttonUlangLevel.SetActive(false);
        }
        else
        {
            buttonLanjutLevel.SetActive(false);
            buttonUlangLevel.SetActive(true);
        }
    }

    // Hitung nilai berdasarkan level
    int HitungNilai()
    {
        switch (levelSekarang)
        {
            case 1: return Mathf.RoundToInt(((float)totalBenar / soalLevel.Count) * 100);
            case 2: return totalBenar * 10;
            case 3: return Mathf.RoundToInt(((totalBenar + 5) / 2f) * 10);
        }
        return 0;
    }

    public void UlangLevel()
    {
        panelHasil.SetActive(false);
        MulaiLevel(levelSekarang);
    }

    public void LanjutLevel()
    {
        // Jika belum di level terakhir, lanjut
        if (levelSekarang < 3)
        {
            panelHasil.SetActive(false);
            MulaiLevel(levelSekarang + 1);
        }
        else
        {
            Debug.Log("Sudah di level terakhir!");
        }
    }

    // Reset status soal saat object hancur/nonaktif
    private void OnDestroy() { ResetSoal(); }
    private void OnDisable() { ResetSoal(); }

    void ResetSoal()
    {
        foreach (var soal in bankSoal.daftarSoal)
        {
            soal.sudahDipakai = false;
        }
    }
}
