using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   
    public float smooth = 5f;  

    float highestY;            

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        highestY = transform.position.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (target.position.y > highestY)
        {
            highestY = target.position.y;
        }

        Vector3 pos = transform.position;
        pos.y = Mathf.Lerp(pos.y, highestY, smooth * Time.deltaTime);
        transform.position = pos;
    }
}
