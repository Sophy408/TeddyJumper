using System.Collections;
using UnityEngine;

public class BreakablePlatform : MonoBehaviour
{
    public float breakDelay = 0.1f;
    public float fadeTime = 0.5f;

    bool isBreaking = false;

    void OnTriggerEnter(Collider other)
    {
        if (isBreaking) return;
        if (!other.CompareTag("Player")) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && rb.linearVelocity.y <= 0f)
        {
            StartCoroutine(FadeAway());
        }
    }

    IEnumerator FadeAway()
    {
        isBreaking = true;

        yield return new WaitForSeconds(breakDelay);

        var col = GetComponent<Collider>();
        if (col) col.enabled = false;

        var rend = GetComponent<Renderer>();
        if (rend == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Material mat = rend.material;
        Color startColor = mat.color;

        float t = 0f;
        Vector3 startScale = transform.localScale;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / fadeTime);

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, p);
            mat.color = c;

            float scaleFactor = 1f + 0.1f * p;
            transform.localScale = startScale * scaleFactor;

            yield return null;
        }

        Destroy(gameObject);
    }
}
