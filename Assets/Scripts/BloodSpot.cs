using System.Collections;
using UnityEngine;

public class BloodSpot : MonoBehaviour
{
    IEnumerator Start()
    {
        SpriteRenderer stain = GetComponent<SpriteRenderer>();
        stain.flipX = Random.value < 0.5f;
        stain.flipY = Random.value < 0.5f;
        yield return new WaitForSecondsRealtime(1.2f);

        Color color = stain.color;
        while (color.a > 0)
        {
            color.a -= Time.unscaledDeltaTime;
            stain.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
