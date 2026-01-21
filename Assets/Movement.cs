using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    private const float SPEED_FLY_MULTIPLIER = 200f;
    private const float ROTATE_THRUST_MULTIPLIER = 100f;
    [Range(1f,10f)]
    public float speedFly = 5f;
    [Range(1f,10f)]
    public float rotationThrust = 5f;
    private Rigidbody _physicComponent;
    // private float _rotationInput = 0f;

    void Start()
    {
        _physicComponent = GetComponent<Rigidbody>();
        Debug.Log("FirstLaunch");
        if (_physicComponent != null)
        {
            // Зафиксировать движение по оси Z (не менять позицию по Z)
            _physicComponent.constraints |= RigidbodyConstraints.FreezePositionZ;
        }
    }

    void Update()
    {
        ProcessInput();
        ProcessRotation();
    }

    void ProcessInput()
    {
        if (_physicComponent != null && Input.GetKey(KeyCode.Space))
        {
            _physicComponent.AddRelativeForce(Vector3.up * speedFly * SPEED_FLY_MULTIPLIER * Time.deltaTime);
        }
    }

    void ProcessRotation()
    {
        // Захватываем ввод; реальный поворот выполняется в FixedUpdate для стабильной физики
        float rotationThisFrame = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            rotationThisFrame = rotationThrust;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            rotationThisFrame = -rotationThrust;
        }

        if (rotationThisFrame != 0f)
        {
            ApplyRotation(rotationThisFrame);
        }
    }

    void ApplyRotation(float rotationThisFrame)
    {
        transform.Rotate(Vector3.forward * ROTATE_THRUST_MULTIPLIER * rotationThisFrame * Time.deltaTime);
    }
}