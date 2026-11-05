using System.Collections;
using UnityEngine;

public class LavaTrap : MonoBehaviour
{
    public float FlowSpeed = 1f;
    public void StartTrap()
    {
        gameObject.SetActive(true);
        StartCoroutine(LavaFlow());
    }
    private IEnumerator LavaFlow()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 originalPosition = transform.position;

        float originalY = originalScale.y;
        float startY = 0.00001f;

        transform.localScale = new Vector3(originalScale.x, startY, originalScale.z);
        // Prevents the the object from moving in relation to the scale, since the pivot is the center
        transform.position = originalPosition + transform.up * (originalY - startY) / 2f;

        while (transform.localScale.y < originalY)
        {
            float previousY = transform.localScale.y;
            float newY = Mathf.MoveTowards(previousY, originalY, FlowSpeed * Time.deltaTime);

            transform.localScale = new Vector3(originalScale.x, newY, originalScale.z);
            // Again, adjusting the position base on the new scale
            transform.position -= transform.up * (newY - previousY) / 2f;

            yield return null;
        }
    }
}
