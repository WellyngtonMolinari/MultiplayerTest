using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using EditorButton;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera ballCamera;
    [SerializeField] private CinemachineVirtualCamera carCamera;

    private bool _isCarCameraActive;

    private void Start()
    {
        _isCarCameraActive = true;
        UpdateCameraStates();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleCamera();
        }
    }

    private void UpdateCameraStates()
    {
        if (_isCarCameraActive)
        {
            carCamera.Priority = 1;
            ballCamera.Priority = 0;
        }
        else
        {
            carCamera.Priority = 0;
            ballCamera.Priority = 1;
        }
    }

    [Button]
    private void ToggleCamera()
    {
        _isCarCameraActive = !_isCarCameraActive;
        UpdateCameraStates();
    }

    public void SetGameBall(Transform ballVisual)
    {
        ballCamera.LookAt = ballVisual;
    }
}
