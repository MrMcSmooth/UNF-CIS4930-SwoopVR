using UnityEngine;

public class SceneTransport : MonoBehaviour
{
    public string loadScene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadingScreen.Instance.LoadScene(loadScene);
        }
    }
}