using System;
using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private SimpleCarController carController;

    [SerializeField] private GameObject localComponents;
    [SerializeField] private CameraController cameraController;

    [Networked] public CarInputData InputData { get; set; }

    public override void Spawned()
    {
        if (Object.HasInputAuthority)
        {
            localComponents.SetActive(true);
        }
        else
        {
            localComponents.SetActive(false);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out CarInputData data))
        {
            InputData = data;
        }

        carController.SetInputData(InputData);
    }

    public void SetGameBall(Transform ballVisual)
    {
        cameraController.SetGameBall(ballVisual);
    }
}
