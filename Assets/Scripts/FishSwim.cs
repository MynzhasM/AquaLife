using UnityEngine;

public class FishSwim : MonoBehaviour
{
    public Transform[] swimPoints;

    public float swimSpeed = 0.5f;
    public float turnSpeed = 3f;
    public float pointReachDistance = 0.2f;

    public Vector3 rotationOffset = Vector3.zero;

    private Transform targetPoint;

    void Start()
    {
        ChooseNewPoint();
    }

    void Update()
    {
        if (targetPoint == null || swimPoints.Length == 0)
            return;

        Vector3 direction = targetPoint.position - transform.position;

        if (direction.magnitude <= pointReachDistance)
        {
            ChooseNewPoint();
            return;
        }

        // Move directly toward target point
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPoint.position,
            swimSpeed * Time.deltaTime
        );

        // Rotate visually toward movement direction
        Quaternion lookRotation = Quaternion.LookRotation(direction.normalized);
        Quaternion fixedRotation = lookRotation * Quaternion.Euler(rotationOffset);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            fixedRotation,
            turnSpeed * Time.deltaTime
        );
    }

    void ChooseNewPoint()
    {
        targetPoint = swimPoints[Random.Range(0, swimPoints.Length)];
    }
}