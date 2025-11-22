using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // dùng Input System mới

public class DeathScreenController : MonoBehaviour
{
    bool isShowing = false;
    public AudioSource bgm; // nhạc nền
    void OnEnable()
    {
        isShowing = true;

        // dừng nhạc nền khi hiện death screen
        if (bgm != null)
            bgm.Pause(); // hoặc Stop() nếu muốn reset nhạc
    }

    void Update()
    {
        if (!isShowing) return;

        // bấm phím bất kỳ
        if (Keyboard.current.anyKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame ||
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    void RestartGame()
    {
        Time.timeScale = 1f; // quan trọng
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }



}
