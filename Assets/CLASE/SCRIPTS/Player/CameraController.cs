using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Head-Bob Settings")]
    [SerializeField] private bool enableHeadBob = true;
    [SerializeField] private float bobSpeedScale = 1f;
    [SerializeField] private float positionResetSpeed = 3f;

    [Header("Walk Bob")]
    [SerializeField, Range(0f, 0.1f)]
    private float walkAmplitude = 0.015f;

    [SerializeField, Range(0f, 15f)]
    private float walkFrequency = 10f;

    [Header("Run Bob")]
    [SerializeField, Range(0f, 0.1f)]
    private float runAmplitude = 0.015f;

    [SerializeField, Range(10f, 20f)]
    private float runFrequency = 18f;

    private InputManager inputManager;
    private Vector3 originalLocalPosition;

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;
    }

    private void Start()
    {
        inputManager = InputManager.Instance;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (!enableHeadBob)
            return;

        ApplyHeadBob();
        SmoothResetPosition();
    }

    private void ApplyHeadBob()
    {
        if (inputManager == null ||
            !inputManager.IsMoveInputPressed())
        {
            return;
        }

        bool isSprinting =
            inputManager.WasRunInputPressed() &&
            !inputManager.IsMovingBackwards() &&
            !inputManager.IsMovingOnXAxis();

        Vector3 bobOffset = isSprinting
            ? SprintBobOffset()
            : WalkBobOffset();

        transform.localPosition =
            originalLocalPosition + bobOffset;
    }

    private Vector3 WalkBobOffset()
    {
        float time = Time.time;

        return new Vector3(
            Mathf.Cos(time * walkFrequency / 2f) *
            walkAmplitude * 2f * bobSpeedScale,

            Mathf.Sin(time * walkFrequency) *
            walkAmplitude * bobSpeedScale,

            0f
        );
    }

    private Vector3 SprintBobOffset()
    {
        float time = Time.time;

        return new Vector3(
            Mathf.Cos(time * runFrequency / 2f) *
            runAmplitude * 2f * bobSpeedScale,

            Mathf.Sin(time * runFrequency) *
            runAmplitude * bobSpeedScale,

            0f
        );
    }

    private void SmoothResetPosition()
    {
        if (inputManager != null &&
            inputManager.IsMoveInputPressed())
        {
            return;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            originalLocalPosition,
            positionResetSpeed * Time.deltaTime
        );
    }
} 