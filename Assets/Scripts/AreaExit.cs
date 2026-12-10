using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaExit : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnPoint;
    public GameObject SpawnPoint { get { return spawnPoint; } }

    [SerializeField]
    private string newScene;

    [SerializeField]
    private int enterPointId;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(newScene);
            Settings.enterPointId = enterPointId;
            Settings.isWarping = true;
            
        }
    }
}
