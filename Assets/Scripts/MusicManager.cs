using UnityEngine;

public class MusicManager : MonoBehaviour
{
    void Awake()
    {
        var managers = FindObjectsOfType<MusicManager>();
        if (managers.Length > 1)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
    }
}
