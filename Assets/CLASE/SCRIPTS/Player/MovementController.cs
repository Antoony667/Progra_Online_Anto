using Fusion;
using Fusion.Addons.SimpleKCC;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(GroundCheck))]
public class MovementController : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private Animator _animator;
    [SerializeField] private SimpleKCC kcc;
    [SerializeField] private Transform cameraAndWeaponContainer;

    [Header("Rotation Settings")]
    [SerializeField] private float mouseSensitivity = 1f;
    [SerializeField] private float minAngleY = -80f;
    [SerializeField] private float maxAngleY = 80f;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runSpeed = 7.7f;
    [SerializeField] private float speedMultiplier = 10f;

    [Networked] private float verticalRotation { get; set; }
    [Networked] private float horizontalRotation { get; set; }

    [Networked] private NetworkBool IsWalking { get; set; }
    [Networked] private NetworkBool IsRunning { get; set; }
    [Networked] private float WalkingZ { get; set; }
    [Networked] private float WalkingX { get; set; }

    public override void Spawned()
    {
        if (kcc == null)
            kcc = GetComponent<SimpleKCC>();

        ConfigureCamera();
    }

    public override void FixedUpdateNetwork()
    {
        if (GameManager.Instance == null ||
            !GameManager.Instance.PartidaIniciada)
        {
            return;
        }

        if (!GetInput(out NetworkInfoData input))
            return;

        RotatePlayer(input);
        MovePlayer(input);
        UpdateAnimationData(input);
    }

    public override void Render()
    {
        if (_animator != null)
        {
            _animator.SetBool("IsWalking", IsWalking);
            _animator.SetBool("IsRunning", IsRunning);
            _animator.SetFloat("WalkingZ", WalkingZ);
            _animator.SetFloat("WalkingX", WalkingX);
        }

        if (Object.HasInputAuthority &&
            cameraAndWeaponContainer != null)
        {
            cameraAndWeaponContainer.localRotation =
                Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    private void RotatePlayer(NetworkInfoData input)
    {
        horizontalRotation +=
            input.mouseDeltaX * mouseSensitivity * 0.1f;

        verticalRotation -=
            input.mouseDeltaY * mouseSensitivity * 0.1f;

        verticalRotation = Mathf.Clamp(
            verticalRotation,
            minAngleY,
            maxAngleY
        );

        if (kcc != null)
        {
            kcc.SetLookRotation(
                verticalRotation,
                horizontalRotation
            );
        }
    }

    private void MovePlayer(NetworkInfoData input)
    {
        if (kcc == null)
            return;

        Vector3 localInput = new Vector3(
            input.movementAxis.x,
            0f,
            input.movementAxis.y
        );

        Vector3 moveDirection =
            transform.rotation * localInput;

        float speed = GetSpeed(input);

        kcc.Move(
            moveDirection *
            speed *
            Runner.DeltaTime *
            speedMultiplier
        );
    }

    private float GetSpeed(NetworkInfoData input)
    {
        if (input.movingBackwards || input.movingOnXAxis)
            return walkSpeed;

        return input.runInputPressed ? runSpeed : walkSpeed;
    }

    private void UpdateAnimationData(NetworkInfoData input)
    {
        IsWalking =
            input.movementAxis.sqrMagnitude > 0.01f;

        IsRunning =
            IsWalking &&
            input.runInputPressed &&
            !input.movingBackwards &&
            !input.movingOnXAxis;

        WalkingZ = input.movementAxis.y;
        WalkingX = input.movementAxis.x;
    }

    private void ConfigureCamera()
    {
        Camera playerCamera =
            GetComponentInChildren<Camera>(true);

        CameraController cameraController =
            GetComponentInChildren<CameraController>(true);

        AudioListener audioListener =
            GetComponentInChildren<AudioListener>(true);

        bool isLocalPlayer = Object.HasInputAuthority;

        if (playerCamera != null)
            playerCamera.enabled = isLocalPlayer;

        if (cameraController != null)
            cameraController.enabled = isLocalPlayer;

        if (audioListener != null)
            audioListener.enabled = isLocalPlayer;

        if (isLocalPlayer)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}