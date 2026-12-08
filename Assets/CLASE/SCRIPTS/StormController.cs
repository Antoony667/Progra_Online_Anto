using Fusion;
using UnityEngine;

public class StormController : NetworkBehaviour
{
    [Header("Walls")]
    [SerializeField] private Transform northWall;
    [SerializeField] private Transform southWall;
    [SerializeField] private Transform eastWall;
    [SerializeField] private Transform westWall;

    [Header("Storm Timing")]
    [SerializeField] private float waitBeforeClosing = 30f;
    [SerializeField] private float closingDuration = 180f;

    [Header("Final Safe Zone")]
    [SerializeField] private float finalDistanceFromCenter = 5f;

    [Header("Storm Damage")]
    [SerializeField] private int damage = 5;
    [SerializeField] private float damageInterval = 1f;

    [Networked]
    private TickTimer WaitTimer { get; set; }
    [Networked]
    private NetworkBool stormTimerStarted { get; set; }

    [Networked]
    private float ClosingProgress { get; set; }

    private Vector3 northStart;
    private Vector3 southStart;
    private Vector3 eastStart;
    private Vector3 westStart;

    private float nextDamageTime;

    public override void Spawned()
    {      
        if (northWall == null ||
            southWall == null ||
            eastWall == null ||
            westWall == null)
        {
            Debug.LogError(
                "StormController: falta asignar una o más paredes en el Inspector."
            );

            return;
        }
        
        northStart = northWall.localPosition;
        southStart = southWall.localPosition;
        eastStart = eastWall.localPosition;
        westStart = westWall.localPosition;

        if (Object.HasStateAuthority)
        {
            stormTimerStarted = false;
            ClosingProgress = 0f;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority)
            return;

        if (GameManager.Instance == null ||
    !GameManager.Instance.PartidaIniciada)
        {
            return;
        }

        if (!stormTimerStarted)
        {
            WaitTimer = TickTimer.CreateFromSeconds(
                Runner,
                waitBeforeClosing
            );

            stormTimerStarted = true;

            return;
        }


        if (!WaitTimer.Expired(Runner))
            return;

    
        ClosingProgress +=
            Runner.DeltaTime / closingDuration;

        ClosingProgress =
            Mathf.Clamp01(ClosingProgress);
    }

    public override void Render()
    {
        MoveWalls();
    }

    private void MoveWalls()
    {
        if (northWall == null ||
            southWall == null ||
            eastWall == null ||
            westWall == null)
        {
            return;
        }

        MoveSingleWall(
            northWall,
            northStart
        );

        MoveSingleWall(
            southWall,
            southStart
        );

        MoveSingleWall(
            eastWall,
            eastStart
        );

        MoveSingleWall(
            westWall,
            westStart
        );
    }

    private void MoveSingleWall(
        Transform wall,
        Vector3 startPosition)
    {
       
        Vector3 horizontalStart =
            new Vector3(
                startPosition.x,
                0f,
                startPosition.z
            );

       
        if (horizontalStart.sqrMagnitude <= 0.001f)
            return;

        Vector3 direction =
            horizontalStart.normalized;

       
        Vector3 finalPosition =
            direction *
            finalDistanceFromCenter;

     
        finalPosition.y =
            startPosition.y;

      
        wall.localPosition =
            Vector3.Lerp(
                startPosition,
                finalPosition,
                ClosingProgress
            );
    }

    private void OnTriggerEnter(Collider other)
    {
        Health health =
            other.GetComponentInParent<Health>();

        if (health == null)
            return;

        Debug.Log(
            $"Jugador {health.Object.InputAuthority.PlayerId} entró a la tormenta"
        );
    }

    private void OnTriggerStay(Collider other)
    {
       
        if (Object == null || !Object.IsValid)
            return;

      
        if (!Object.HasStateAuthority)
            return;

        if (GameManager.Instance == null ||
    !GameManager.Instance.PartidaIniciada)
        {
            return;
        }

        Health health =
            other.GetComponentInParent<Health>();

        if (health == null)
            return;

        if (health.IsDead)
            return;

        
        if (Time.time < nextDamageTime)
            return;

        health.TakeDamage(
            damage,
            PlayerRef.None
        );

        nextDamageTime =
            Time.time + damageInterval;
    }

    private void OnTriggerExit(Collider other)
    {
        Health health =
            other.GetComponentInParent<Health>();

        if (health == null)
            return;

        Debug.Log(
            $"Jugador {health.Object.InputAuthority.PlayerId} salió de la tormenta"
        );
    }
}