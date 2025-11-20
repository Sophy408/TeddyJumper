using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    public Transform cam;   
    public float height = 26f;  

    void Start()
    {

        if (cam == null)
        {
            cam = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (!cam) return;

        if (cam.position.y - transform.position.y > height)
        {
            transform.position += new Vector3(0f, height * 2f, 0f);
        }
    }
}
