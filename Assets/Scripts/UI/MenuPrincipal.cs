using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    
    public void Play()
    {
        SceneManager.LoadScene("Game");  
    }

    
    public void Options()
    {
        SceneManager.LoadScene("");  
    }

    
    public void Exit()
    {
        
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
