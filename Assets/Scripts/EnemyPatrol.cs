using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float amplitude = 1.0f;
    public float speed = 1.5f;     

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = new Vector3(startPos.x + offset, startPos.y, startPos.z);
    }
}
