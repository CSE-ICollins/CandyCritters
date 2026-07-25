using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuToGameTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("MenuToGameTest: Starting game transition test...");
       // Invoke("GoToGameplay", 2f);
        Invoke("ForceLoadGameplay", 2f); // Reduced delay for quicker testing
    }

    private void ForceLoadGameplay()
    {
        Debug.Log("MenuToGameTest: Time finished. attempting to switch screens");
        
        SceneManager.LoadScene("Scene02_GameplayGrid");
    }


}
