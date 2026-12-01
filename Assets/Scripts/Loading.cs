using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;
using TMPro;
using System.Collections;

public class Loading : MonoBehaviour
{
    public static Loading Instance;

    [Header("UI")]
    [SerializeField] private GameObject blackScreen;
    [SerializeField] private TMP_Text deathText;

    [Header("Death Settings")]
    [SerializeField] private float deathScreenDuration = 3f;

    private XROrigin xrOrigin;

    public bool IsReloading { get; private set; }

    public Transform PlayerCamera
    {
        get
        {
            if (xrOrigin != null && xrOrigin.Camera != null)
                return xrOrigin.Camera.transform;

            return null;
        }
    }

    private void Awake()
    {
        Instance = this;

        xrOrigin = GetComponentInParent<XROrigin>();

        Hide();

        if (deathText != null)
            deathText.gameObject.SetActive(false);
    }

    public void Show()
    {
        if (blackScreen != null)
        {
            blackScreen.transform.SetAsFirstSibling();
            blackScreen.SetActive(true);
        }
    }

    public void Hide()
    {
        if (blackScreen != null)
            blackScreen.SetActive(false);
    }

    public bool RestartLevel()
    {
        if (IsReloading)
            return false;

        int sceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (sceneIndex < 0 || PlayerCamera == null ||
            blackScreen == null || deathText == null)
        {
            Debug.LogError("Loading: Missing references or scene build index.");
            return false;
        }

        IsReloading = true;

        StartCoroutine(DeathRoutine(sceneIndex));

        return true;
    }

    private IEnumerator DeathRoutine(int sceneIndex)
    {
        Show();

        deathText.text = "YOU DIED";
        deathText.transform.SetAsLastSibling();
        deathText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(
            deathScreenDuration
        );

        // Reload the current level.
        yield return SceneManager.LoadSceneAsync(sceneIndex);

        // Allow the new scene to initialize.
        yield return null;

        RespawnPlayer();

        deathText.gameObject.SetActive(false);

        Hide();

        IsReloading = false;
    }

    private void RespawnPlayer()
    {
        GameObject spawn = GameObject.Find("SpawnPoint");

        if (spawn == null || xrOrigin == null)
        {
            Debug.LogError("Loading: Missing PlayerSpawn or XR Origin.");
            return;
        }

        CharacterController controller =
            xrOrigin.GetComponentInChildren<CharacterController>();

        bool controllerWasEnabled =
            controller != null && controller.enabled;

        if (controllerWasEnabled)
            controller.enabled = false;

        xrOrigin.MatchOriginUpCameraForward(
            Vector3.up,
            spawn.transform.forward
        );

        Vector3 spawnPosition =
            spawn.transform.position +
            Vector3.up * xrOrigin.CameraInOriginSpaceHeight;

        xrOrigin.MoveCameraToWorldLocation(spawnPosition);

        if (controllerWasEnabled)
            controller.enabled = true;

        Physics.SyncTransforms();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}