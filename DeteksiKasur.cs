using UnityEngine;

namespace GameGempa
{
    public class DetektorKasur : MonoBehaviour
    {
        // Saklar utama: Baru bernilai true jika tombol gempa sudah ditekan pemain
        [HideInInspector]
        public bool gempaSudahMulai = false;

        [Header("Referensi UI Layar")]
        public GameObject panelGameOverLayar; // Tempat menarik objek UI Panel Game Over di Inspector

        void Start()
        {
            // Pastikan panel Game Over tersembunyi dengan aman di awal permainan
            if (panelGameOverLayar != null)
            {
                panelGameOverLayar.SetActive(false);
            }
        }

        // Menggunakan OnTriggerEnter karena 'Is Trigger' dicentang di Inspector kamu!
        void OnTriggerEnter(Collider other)
        {
            // Jika gempa belum dimulai, abaikan semua sentuhan awal perabotan
            if (!gempaSudahMulai) return;

            // Cek nama objek yang masuk area kasur
            string namaObjek = other.gameObject.name;
            if (namaObjek == "Floor" || 
                namaObjek == "Plane" || 
                namaObjek == "Plane (1)" || 
                namaObjek == "Plane (2)" || 
                namaObjek == "KasurAnak" ||
                namaObjek == "Main Camera")
            {
                return;
            }

            // JIKA YANG MASUK ADALAH PERABOTAN -> LANGSUNG GAME OVER!
            PemicuGameOver(namaObjek);
        }

        void PemicuGameOver(string namaBenda)
        {
            Debug.Log("GAME OVER! Kasur anak kejatuhan/tertabrak: " + namaBenda);
            
            // 1. Munculkan UI Panel Game Over ke layar
            if (panelGameOverLayar != null)
            {
                panelGameOverLayar.SetActive(true);
            }

            // 2. Hentikan total pergerakan fisika dan waktu game
            Time.timeScale = 0f;
        }

        // Fungsi pembantu ketika durasi gempa 10 detik selesai dengan aman
        public void MunculkanPanelHasil()
        {
            Debug.Log("Simulasi Selesai! Kamar Anak Aman.");
        }
    }
}