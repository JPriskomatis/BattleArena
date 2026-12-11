using System;
using BattleArena.Core;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{

    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomLerpSpeed = 10f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 15f;


    private InputSystem_Actions controls;

    private CinemachineCamera cam;
    private CinemachineOrbitalFollow orbital;
    private Vector2 scrollDelta;

    private float targetZoom;
    private float currentZoom;

    private void Start()
    {
        controls = new InputSystem_Actions();
        controls.Enable();
        controls.Player.Zoom.performed += HandleMouseScroll;

        Cursor.lockState = CursorLockMode.Locked;
        
        cam = GetComponent<CinemachineCamera>();
        orbital = cam.GetComponent<CinemachineOrbitalFollow>();

        targetZoom = currentZoom = orbital.Radius;
    }

    private void Update()
    {

        MouseScrollZoom();

        GamePadZoom();

        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * zoomLerpSpeed);
        orbital.Radius = currentZoom;
    }

    private void MouseScrollZoom()
    {
        if (scrollDelta.y != 0)
        {
            if (orbital != null)
            {
                targetZoom = CameraZoom.TargetRadius(orbital.Radius, scrollDelta.y, zoomSpeed, minDistance, maxDistance);
                scrollDelta = Vector2.zero;
            }
        }
    }

    private void GamePadZoom()
    {
        float bumperData = controls.Player.GamePadZoom.ReadValue<float>();

        if (bumperData != 0)
        {
            targetZoom = CameraZoom.TargetRadius(orbital.Radius, bumperData, zoomSpeed, minDistance, maxDistance);
        }
    }

    private void HandleMouseScroll(InputAction.CallbackContext context)
    {
        scrollDelta = context.ReadValue<Vector2>();

    }
}
