using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    //简单的场景跳转
    public static void LoadScenne()
    {
        SceneManager.LoadScene("Office");//跳转到办公室场景
    }
}
