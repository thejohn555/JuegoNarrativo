using System;
using System.Collections.Generic;
using Managers;
using Navigation;
using Player;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovementSystem : PlayerSystem
{
    private static readonly int Moving = Animator.StringToHash("IsMoving");

    [Header("Movement")]
    [SerializeField] private float minVelocity = 1f;
    [FormerlySerializedAs("Velocity")]
    [SerializeField] private float maxVelocity = 3f;
    [SerializeField] private float distanceForMinVelocity = 3f;
    [SerializeField] private float distanceForMaxVelocity = 5f;

    [Header("Scale By Grid Height")]
    [Min(0f)]
    [SerializeField] private float scaleLerpSpeed = 8f;

    [Header("Pathfinding")]
    private Pathfinding2D pathfinding;

    private float stoppingDistance;
    private float currentVelocity;
    private Vector2 destinationPoint;

    private List<NodeGrid> currentPath;
    private int currentWaypointIndex;
    private bool isMoving;
    private bool destinationReached;
    private Vector3 baseScale;

    public bool IsMoving => isMoving;
    public bool DestinationReached => destinationReached;

    private void Start()
    {
        CachePathfinding();
        baseScale = transform.localScale;
    }
    
    private void OnDisable() //Nuevo
    {
        FinishMovement(reached: false);
    }

    public void SetNewDestination(Vector3 destination, float stoppingDistance, bool recalculateVelocity = true)
    {
        //Debug.Log($"PRUEBA 4: SetNewDestination; grid={pathfinding?.Grid != null}", this);

        // Cancelamos la ruta anterior.
        isMoving = false;
        destinationReached = false;
        currentPath = null;

        this.stoppingDistance = stoppingDistance;
        destinationPoint = destination;

        if (pathfinding == null || pathfinding.Grid == null || pathfinding.Grid.Grid == null)
            CachePathfinding();

        if (pathfinding == null || pathfinding.Grid == null || pathfinding.Grid.Grid == null)
        {
            //Debug.LogError("Cannot set destination because pathfinding or its grid is not initialized.", this);
            return;
        }

        if (recalculateVelocity)
        {
            float initialDistance = Vector2.Distance(
                transform.position,
                destinationPoint
            );
            currentVelocity = CalculateVelocity(initialDistance);
        }

        // Calculamos la ruta desde la posición actual.
        currentPath = pathfinding.FindPathToInteractionRange(
            transform.position,
            destinationPoint,
            stoppingDistance,
            out _
        );

        //Debug.Log($"PRUEBA 5: ruta con {currentPath?.Count ?? 0} nodos", this);

        // No existe una ruta válida.
        if (currentPath == null || currentPath.Count == 0)
        {
            isMoving = false;
            UpdateMovingAnimation();
            return;
        }

        currentWaypointIndex = 0;
        isMoving = true;
        UpdateMovingAnimation();
    }

    private void CachePathfinding()
    {
        NavigationManager manager = NavigationManager.Instance;
        pathfinding = manager != null ? manager.Pathfinding : null;
    }

    private float CalculateVelocity(float distance)
    {
        if (distance <= distanceForMinVelocity)
            return minVelocity;

        if (distanceForMaxVelocity <= distanceForMinVelocity ||
            distance >= distanceForMaxVelocity)
            return maxVelocity;

        float speedFactor = Mathf.InverseLerp(
            distanceForMinVelocity,
            distanceForMaxVelocity,
            distance
        );

        return Mathf.Lerp(minVelocity, maxVelocity, speedFactor);
    }

    private void Update()
    {
        UpdateScaleForPosition();

        if (!isMoving || currentPath == null)
            return;

        MoveAlongPath();
    }

    private void UpdateScaleForPosition()
    {
        if (pathfinding == null || pathfinding.Grid == null)
            CachePathfinding();

        if (pathfinding == null || pathfinding.Grid == null)
            return;

        float scaleFactor = pathfinding.Grid.GetScaleAtWorldY(transform.position.y);
        float lerpFactor = 1f - Mathf.Exp(-scaleLerpSpeed * Time.deltaTime);
        Vector3 targetScale = new Vector3(
            baseScale.x * scaleFactor,
            baseScale.y * scaleFactor,
            baseScale.z
        );
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, lerpFactor);
    }

    private void MoveAlongPath()
    {
        Vector2 currentPosition = transform.position;

        // Si ya hemos llegado al destino, terminamos.
        if (Vector2.Distance(currentPosition, destinationPoint)
            <= stoppingDistance)
        {
            FinishMovement(reached: true);
            return;
        }

        // Avanzamos por los puntos de la ruta.
        while (currentWaypointIndex < currentPath.Count)
        {
            Vector2 waypoint =
                currentPath[currentWaypointIndex].WorldPosition;

            if (Vector2.Distance(currentPosition, waypoint) > 0.05f)
                break;

            currentWaypointIndex++;
        }

        // Hemos recorrido todos los nodos.
        if (currentWaypointIndex >= currentPath.Count)
        {
            // Comprobamos si ya estamos suficientemente cerca.
            if (Vector2.Distance(currentPosition, destinationPoint)
                <= stoppingDistance)
            {
                FinishMovement(reached: true);
                return;
            }

            // El último nodo puede no coincidir con el clic exacto.
            // Por ahora, no continuamos fuera de la ruta calculada.
            FinishMovement(reached: false);
            return;
        }

        Vector2 target =
            currentPath[currentWaypointIndex].WorldPosition;

        Vector2 nextPosition = Vector2.MoveTowards(
            currentPosition,
            target,
            this.currentVelocity * Time.deltaTime
        );

        float horizontalDelta = nextPosition.x - currentPosition.x;
        if (Mathf.Abs(horizontalDelta) > Mathf.Epsilon)
        {
            Vector3 eulerAngles = main.transform.eulerAngles;
            eulerAngles.y = horizontalDelta < 0f ? 180f : 0f;
            main.transform.eulerAngles = eulerAngles;
        }

        main.transform.position = new Vector3(
            nextPosition.x,
            nextPosition.y,
            main.transform.position.z
        );
    }

    private void FinishMovement(bool reached)
    {
        isMoving = false;
        destinationReached = reached;
        currentPath = null;
        UpdateMovingAnimation();
    }

    private void UpdateMovingAnimation()
    {
        if (main.animator != null)
            main.animator.SetBool(Moving, isMoving);
    }

    public bool ReacheDestination()
    {
        return !isMoving;
    }
}
