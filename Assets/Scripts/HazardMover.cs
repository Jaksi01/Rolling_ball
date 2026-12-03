using UnityEngine;

/// <summary>
/// Moves a hazard obstacle smoothly back and forth between two offsets.
/// </summary>
public class HazardMover : MonoBehaviour
{
    public Vector3 moveAxis = Vector3.right;
    public float distance = 4.5f;
    public float speed = 2.2f;
    public float phaseOffset = 0f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.Sin((Time.time + phaseOffset) * speed) * distance;
        transform.position = startPos + moveAxis.normalized * offset;
    }
}
