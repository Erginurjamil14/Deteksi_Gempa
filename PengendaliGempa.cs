using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
using TMPro; 
using UnityEngine.SceneManagement; 

namespace GameGempa
{
    public class PengendaliGempa : MonoBehaviour
    {
        private Rigidbody[] semuaPerabotan;
        private bool gempaSedangBerjalan = false;

        private Dictionary<Transform, Vector3> posisiAwalPerabotan = new Dictionary<Transform, Vector3>();
        private Dictionary<Transform, Quaternion> rotasiAwalPerabotan = new Dictionary<Transform, Quaternion>();

        private Vector3 posisiAwalKamera;
        private Transform transformKameraUtama;

        [Header("Referensi Script Lain")]
        public DetektorKasur scriptDeteksiKasur; 

        [Header("Referensi UI Status")]
        public TextMeshProUGUI teksStatusGempa;

        void Start()
        {
            Time.timeScale = 1f;
            PerbaruiDaftarPerabotan();

            if (Camera.main != null)
            {
                transformKameraUtama = Camera.main.transform;
                posisiAwalKamera = transformKameraUtama.position;
            }

            foreach (Rigidbody rb in semuaPerabotan)
            {
                if (rb == null) continue;

                if (rb.gameObject.name == "Main Camera" || 
                    rb.gameObject.name == "Floor" || 
                    rb.gameObject.name == "KasurAnak" ||
                    rb.gameObject.name == "LowPolyLivingRoomPack_URP_FREE" ||
                    rb.gameObject.name == "DeteksiGempa" ||
                    rb.gameObject.name == "PengendaliGempa" ||
                    rb.gameObject.name == "Plane" ||
                    rb.gameObject.name == "Plane (1)" ||
                    rb.gameObject.name == "Plane (2)")
                {
                    continue;
                }

                posisiAwalPerabotan[rb.transform] = rb.transform.position;
                rotasiAwalPerabotan[rb.transform] = rb.transform.rotation;

                rb.isKinematic = true;
            }
        }

        void PerbaruiDaftarPerabotan()
        {
            semuaPerabotan = FindObjectsByType<Rigidbody>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                MuatUlangGame();
            }

            if (gempaSedangBerjalan) return;

            if (Input.GetKeyDown(KeyCode.F))
            {
                AktifkanSaklarDanMulaiGempa(20f, 0.01f, "Status:\nDeteksi Gempa Kecil");
            }
            else if (Input.GetKeyDown(KeyCode.G))
            {
                AktifkanSaklarDanMulaiGempa(110f, 0.06f, "Status:\nDeteksi Gempa Sedang");
            }
            else if (Input.GetKeyDown(KeyCode.H))
            {
                AktifkanSaklarDanMulaiGempa(230f, 0.15f, "Status:\nDeteksi Gempa Tinggi");
            }
        }

        void AktifkanSaklarDanMulaiGempa(float kekuatan, float guncanganKamera, string statusTeks)
        {
            if (scriptDeteksiKasur != null)
            {
                scriptDeteksiKasur.gempaSudahMulai = true;
            }

            PerbaruiDaftarPerabotan();

            if (transformKameraUtama != null)
            {
                posisiAwalKamera = transformKameraUtama.position;
            }

            foreach (Rigidbody rb in semuaPerabotan)
            {
                if (rb == null) continue;
                
                if (rb.gameObject.name == "Main Camera" || 
                    rb.gameObject.name == "Floor" || 
                    rb.gameObject.name == "KasurAnak" ||
                    rb.gameObject.name == "LowPolyLivingRoomPack_URP_FREE" ||
                    rb.gameObject.name == "DeteksiGempa" ||
                    rb.gameObject.name == "PengendaliGempa" ||
                    rb.gameObject.name == "Plane" ||
                    rb.gameObject.name == "Plane (1)" ||
                    rb.gameObject.name == "Plane (2)")
                {
                    continue;
                }

                posisiAwalPerabotan[rb.transform] = rb.transform.position;
                rotasiAwalPerabotan[rb.transform] = rb.transform.rotation;
            }

            StartCoroutine(MulaiSimulasiGempa(kekuatan, guncanganKamera, statusTeks));
        }

        IEnumerator MulaiSimulasiGempa(float kekuatan, float guncanganKamera, string teksStatus)
        {
            gempaSedangBerjalan = true;

            if (teksStatusGempa != null)
            {
                teksStatusGempa.text = teksStatus;
                teksStatusGempa.color = Color.yellow;
            }

            float durasi = 10f;
            float timer = 0f;
            float jedaDetak = 0.03f; 

            foreach (Rigidbody rb in semuaPerabotan)
            {
                if (rb == null) continue;

                if (rb.gameObject.name == "Main Camera" || 
                    rb.gameObject.name == "Floor" || 
                    rb.gameObject.name == "KasurAnak" ||
                    rb.gameObject.name == "LowPolyLivingRoomPack_URP_FREE" ||
                    rb.gameObject.name == "DeteksiGempa" ||
                    rb.gameObject.name == "PengendaliGempa" ||
                    rb.gameObject.name == "Plane" ||
                    rb.gameObject.name == "Plane (1)" ||
                    rb.gameObject.name == "Plane (2)")
                {
                    continue;
                }

                rb.isKinematic = false;

                rb.constraints = RigidbodyConstraints.FreezePositionY | 
                                 RigidbodyConstraints.FreezeRotationX | 
                                 RigidbodyConstraints.FreezeRotationZ;
            }

            while (timer < durasi)
            {
                if (transformKameraUtama != null)
                {
                    float camX = Random.Range(-guncanganKamera, guncanganKamera);
                    float camY = Random.Range(-guncanganKamera, guncanganKamera);
                    transformKameraUtama.position = posisiAwalKamera + new Vector3(camX, camY, 0f);
                }

                foreach (Rigidbody rb in semuaPerabotan)
                {
                    if (rb == null) continue;

                    if (rb.gameObject.name == "Main Camera" || 
                        rb.gameObject.name == "Floor" || 
                        rb.gameObject.name == "KasurAnak" ||
                        rb.gameObject.name == "LowPolyLivingRoomPack_URP_FREE" ||
                        rb.gameObject.name == "DeteksiGempa" ||
                        rb.gameObject.name == "PengendaliGempa" ||
                        rb.gameObject.name == "Plane" ||
                        rb.gameObject.name == "Plane (1)" ||
                        rb.gameObject.name == "Plane (2)")
                    {
                        continue;
                    }

                    float gayaX = Random.Range(-kekuatan, kekuatan);
                    float gayaZ = Random.Range(-kekuatan, kekuatan);
                    Vector3 arahGaya = new Vector3(gayaX, 0f, gayaZ);

                    rb.AddForce(arahGaya, ForceMode.Force);

                    float gayaTorsiY = Random.Range(-(kekuatan * 0.1f), (kekuatan * 0.1f));
                    rb.AddTorque(new Vector3(0f, gayaTorsiY, 0f), ForceMode.Force);
                }

                timer += jedaDetak;
                yield return new WaitForSeconds(jedaDetak); 
            }

            if (teksStatusGempa != null)
            {
                teksStatusGempa.text = "Status:\nAman / Normal";
                teksStatusGempa.color = Color.green;
            }

            if (transformKameraUtama != null)
            {
                transformKameraUtama.position = posisiAwalKamera;
            }

            foreach (Rigidbody rb in semuaPerabotan)
            {
                if (rb == null) continue;

                if (rb.gameObject.name == "Main Camera" || 
                    rb.gameObject.name == "Floor" || 
                    rb.gameObject.name == "KasurAnak" ||
                    rb.gameObject.name == "LowPolyLivingRoomPack_URP_FREE" ||
                    rb.gameObject.name == "DeteksiGempa" ||
                    rb.gameObject.name == "PengendaliGempa" ||
                    rb.gameObject.name == "Plane" ||
                    rb.gameObject.name == "Plane (1)" ||
                    rb.gameObject.name == "Plane (2)")
                {
                    continue;
                }

                rb.constraints = RigidbodyConstraints.None;

                if (posisiAwalPerabotan.ContainsKey(rb.transform))
                {
                    rb.isKinematic = true; 
                    rb.transform.position = posisiAwalPerabotan[rb.transform];
                    rb.transform.rotation = rotasiAwalPerabotan[rb.transform];
                }

                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            gempaSedangBerjalan = false;

            if (scriptDeteksiKasur != null)
            {
                scriptDeteksiKasur.gempaSudahMulai = false;
                scriptDeteksiKasur.MunculkanPanelHasil();
            }
        }

        public void MuatUlangGame()
        {
            string namaSceneAktif = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(namaSceneAktif);
        }
    }
}