
using UnityEngine;
using System.Collections.Generic;

public class FlockManager : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject boidPrefab;
    public int boidCount = 20;
    public float spawnRadius = 5f;

    [Header("Distances")]
    public float neighborDistance = 3f;
    public float separationDistance = 0.5f;

    [Header("Flocking Weights")]
    public float separationWeight = 2f;
    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;

    [Header("Movement")]
    public float speed = 2f;
    public float turnSpeed = 180f;

    [Header("Target")]
    public Transform target;
    public float targetWeight = 1f;

    [HideInInspector]
    public List<Boid> boids = new List<Boid>();

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        SpawnBoids();
    }
    public void RemoveBoid(Boid boid)
    {
        boids.Remove(boid);
    }
    void SpawnBoids()
    {

        for (int i = 0; i < boidCount; i++)
        {
            Vector2 randomOffset =
                Random.insideUnitCircle * spawnRadius;

            Vector3 spawnPosition =
                transform.position +
                new Vector3(randomOffset.x, randomOffset.y, 0);

            GameObject newBoid = Instantiate(
                boidPrefab,
                spawnPosition,
                Quaternion.Euler(0, 0, Random.Range(0, 360))
            );

            Boid boid = newBoid.GetComponent<Boid>();

            if (boid != null)
            {
                boid.manager = this;
                boids.Add(boid);
            }
        }
    }
}
