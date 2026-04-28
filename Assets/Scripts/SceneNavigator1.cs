using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator1 : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene("MachineScene2");
    }
}