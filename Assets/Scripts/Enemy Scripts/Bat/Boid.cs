
using UnityEngine;
// 2D Adaptation of the original Boid algorithm from Craig Reynolds
public class Boid : MonoBehaviour
{
    public FlockManager manager;

    void Update()
    {
        if (manager == null) return;

        Vector2 separation = Vector2.zero;
        Vector2 alignment = Vector2.zero;
        Vector2 cohesion = Vector2.zero;

        int neighbors = 0;

        foreach (Boid other in manager.boids)
        {
            if (other == this) continue;

            Vector2 difference =
                (Vector2)other.transform.position -
                (Vector2)transform.position;

            float distance = difference.magnitude;

            if (distance < manager.neighborDistance)
            {
                alignment += other.GetDirection();

                cohesion += (Vector2)other.transform.position;

                neighbors++;

                if (distance < manager.separationDistance &&
                    distance > 0.001f)
                {
                    separation -= difference /
                                  (distance * distance);
                }
            }
        }

        Vector2 direction = GetDirection();

        if (neighbors > 0)
        {
            alignment /= neighbors;

            cohesion = (cohesion / neighbors) -
                       (Vector2)transform.position;

            direction +=
                separation * manager.separationWeight +
                alignment * manager.alignmentWeight +
                cohesion * manager.cohesionWeight;
        }

        if (manager.target != null)
        {
            Vector2 towardTarget =
                (Vector2)manager.target.position -
                (Vector2)transform.position;

            if (towardTarget.sqrMagnitude > 0.001f)
            {
                direction += towardTarget.normalized *
                             manager.targetWeight;
            }
        }

        if (direction.sqrMagnitude > 0.001f)
        {
            float targetAngle =
                Mathf.Atan2(direction.y, direction.x) *
                Mathf.Rad2Deg;

            float currentAngle = transform.eulerAngles.z;

            float newAngle = Mathf.MoveTowardsAngle(
                currentAngle,
                targetAngle,
                manager.turnSpeed * Time.deltaTime
            );

            transform.rotation =
                Quaternion.Euler(0, 0, newAngle);
        }

        transform.position +=
            (Vector3)(GetDirection() *
            manager.speed * Time.deltaTime);
    }

    Vector2 GetDirection()
    {
        float angle = transform.eulerAngles.z *
                      Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        );
    }

    void OnDestroy()
    {
        if (manager != null)
        {
            manager.RemoveBoid(this);
        }
    }
}
