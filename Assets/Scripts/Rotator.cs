using UnityEngine;

/// <summary>
/// Continuously rotates a pickup object around all three axes.
/// </summary>
public class Rotator : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
