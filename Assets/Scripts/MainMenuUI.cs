using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void LoadDriving() { SceneManager.LoadScene("Driving"); }
    public void LoadFlying() { SceneManager.LoadScene("Flying"); }
    public void LoadSumo() { SceneManager.LoadScene("Sumo"); }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}