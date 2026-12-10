using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Camera cam;
    [SerializeField]
    private Transform target;

    public static CameraController instance;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        cam = Camera.main;
        target = MapManager.instance.Playe.transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void LateUpdate()
    {
        cam.transform.position = new Vector3(target.position.x,
                                             target.position.y, 
                                             cam.transform.position.z);
    }
}
