using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator2 : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene("MachineScene1");
    }
}