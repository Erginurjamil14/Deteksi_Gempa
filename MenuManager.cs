using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void MulaiGame()
    {
        // Membuka scene utama sesuai nama aslinya
        SceneManager.LoadScene("LowPolyLivingRoomPack_DemoFree");
    }
}