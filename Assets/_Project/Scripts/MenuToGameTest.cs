using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuToGameTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("MenuToGameTest: Starting game transition test...");
       
        Invoke("ForceLoadGameplay", 2f);
    }

    private void ForceLoadGameplay()
    {
        Debug.Log("MenuToGameTest: Time finished. attempting to switch screens");
        
        SceneManager.LoadScene("Scene02_GameplayGrid");
    }


}
