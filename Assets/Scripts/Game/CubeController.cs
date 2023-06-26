using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using NetworkInputs;

public class CubeController : NetworkBehaviour
{
    [SerializeField]
    private GameObject localSlideParent;

    [SerializeField]
    private float force = 100f;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = gameObject.GetComponent<Rigidbody>();
    }

    public override void Spawned()
    {
        if (Object.HasInputAuthority)
        {
            localSlideParent.SetActive(true);
        }
        else
        {
            Destroy(localSlideParent);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out CubeInputData data))
        {
            Movement(data);
        }
    }

    private void Movement(CubeInputData data)
    {
        var movement = new Vector3(data.Horizontal, 0, data.Vertical);
        _rigidbody.AddForce(movement * force * Runner.DeltaTime);
    }
}
