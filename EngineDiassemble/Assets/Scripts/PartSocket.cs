using UnityEngine;

public class PartSocket : MonoBehaviour
{
    [SerializeField] private string requiredTag;   // Example: "Piston"
    [SerializeField] private Transform snapPoint;  // Position where part should snap
    [SerializeField] private float snapSpeed = 5f; // Smooth snap speed

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredTag))
        {
            Debug.Log("working");
            // Stop physics movement
            Rigidbody rb = other.attachedRigidbody;
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            // Snap smoothly
            StartCoroutine(SnapPart(other.transform));
        }
    }

    private System.Collections.IEnumerator SnapPart(Transform part)
    {
        while (Vector3.Distance(part.position, snapPoint.position) > 0.01f)
        {
            part.position = Vector3.Lerp(part.position, snapPoint.position, Time.deltaTime * snapSpeed);
            part.rotation = Quaternion.Slerp(part.rotation, snapPoint.rotation, Time.deltaTime * snapSpeed);
            yield return null;
        }

        // Final snap
        part.position = snapPoint.position;
        part.rotation = snapPoint.rotation;
    }
}
