using UnityEngine;
using UnityEngine.SceneManagement;
public class mainmenumanager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void startgame(){
        SceneManager.LoadScene("gamescene");
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
