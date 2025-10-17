using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class Rocket : MonoBehaviour
{
    public float launchSpeed = 5f;             // how fast the rocket moves upward
    public float delayBeforeSceneChange = 2f;  // delay before loading the next scene
    public string nextSceneName = "Scene2";    // name of the next scene
    public Sprite launchSprite;                // the sprite to switch to when launching

    private bool launching = false;
    private GameObject player;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        // Ensure the collider is a trigger and Rigidbody2D exists
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only trigger when player touches rocket
        if (launching || !other.CompareTag("Player")) return;

        launching = true;
        player = other.gameObject;

        // Hide player
        player.SetActive(false);

        // Swap to the launch sprite
        if (sr != null && launchSprite != null)
        {
            sr.sprite = launchSprite;
        }

        // Start the launch sequence
        StartCoroutine(LaunchAndChangeScene());
    }

    private IEnumerator LaunchAndChangeScene()
    {
        float timer = 0f;

        while (timer < delayBeforeSceneChange)
        {
            transform.Translate(Vector3.up * launchSpeed * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        int totalScenes = SceneManager.sceneCountInBuildSettings;
        if (nextIndex >= totalScenes)
        {
            UIManager.Instance.ShowWin();
        }
        else
        {
            UIManager.Instance.ShowLevelComplete();
        }
        // Load the next scene
        
        //SceneManager.LoadScene(nextSceneName);
    }
}