
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MyRobotController : MonoBehaviour
{
    [Header("Robot Movement")]
    public float force = 1.0f;
    public float maxSpeed = 10.0f;
    public float maxTorque = 2.0f;
    private Vector3 speed;
    private Vector3 torque;
    private Transform transform;
    [SerializeField] private Camera camera;
    private Rigidbody rb;
    [Header("Robot Joints")]
    public List<Transform> joints;

    [Header("Arm Visuals")]
    public List<LineRenderer> armLines;

    [Header("Movement")]
    public float rotationStep = 10f;
    public Vector3 rotationAxisX = Vector3.right;
    public Vector3 rotationAxisY = Vector3.up;

    private int activeJoint = 0;

    private float[] minAnglesX = { -90f, -120f, -135f };
    private float[] maxAnglesX = { 90f, 120f, 135f };

    private float[] minAnglesY = { -90f, -120f, -135f };
    private float[] maxAnglesY = { 90f, 120f, 135f };

    // Angulos X
    private float[] targetAnglesX = { 0f, 0f, 0f };
    private float[] startAnglesX = { 0f, 0f, 0f };
    private float[] currentAnglesX = { 0f, 0f, 0f };

    // Angulos Y
    private float[] targetAnglesY = { 0f, 0f, 0f };
    private float[] startAnglesY = { 0f, 0f, 0f };
    private float[] currentAnglesY = { 0f, 0f, 0f };

    private float interpolationSpeed = 3f;

    private float[] interpolationProgressX = { 1f, 1f, 1f };
    private float[] interpolationProgressY = { 1f, 1f, 1f };


    private void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        camera = this.GetComponent<Camera>();
        transform = this.GetComponent<Transform>();
    }
    private void Update()
    {
        HandleInput();
        Movement();
        UpdateJointRotation();
        UpdateArmVisuals();
    }

    void HandleInput()
    {
        // ROTACION X
        if (Input.GetKey(KeyCode.LeftControl))
            RotateJoint(-rotationStep * Time.deltaTime, true);

        else if (Input.GetKey(KeyCode.LeftShift))
            RotateJoint(rotationStep * Time.deltaTime, true);

        // ROTACION Y
        if (Input.GetKey(KeyCode.Q))
            RotateJoint(-rotationStep * Time.deltaTime, false);

        else if (Input.GetKey(KeyCode.E))
            RotateJoint(rotationStep * Time.deltaTime, false);

        // Seleccion de articulacion
        if (Input.GetKeyDown(KeyCode.Alpha1)){
            activeJoint = 0;
            Debug.Log(activeJoint);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)){
            activeJoint = 1;
            rb.linearVelocity = Vector3.ClampMagnitude(
            rb.linearVelocity,
            maxSpeed
            );
            
            Debug.Log(activeJoint);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)){
            activeJoint = 2;
            Debug.Log(activeJoint);
        }

        if(Input.GetKey(KeyCode.W))
            speed += rb.transform.forward * force;

        if(Input.GetKey(KeyCode.S))
            speed += rb.transform.forward * -force;

        if(Input.GetKey(KeyCode.D))
            torque += Vector3.up * force;
        else if(Input.GetKeyUp(KeyCode.D))
        {
            rb.angularVelocity *= 0;
        }

        if(Input.GetKey(KeyCode.A))
            torque += Vector3.up * -force;
        else if(Input.GetKeyUp(KeyCode.A))
        {
            rb.angularVelocity *= 0;
        }
    }

    private void Movement()
    {
        rb.AddForce(speed);
        rb.AddTorque(torque);
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity,maxSpeed);
        rb.angularVelocity = Vector3.ClampMagnitude(rb.angularVelocity,maxTorque);
        //Debug.Log(rb.linearVelocity);
    }

    void RotateJoint(float angle, bool axisX)
    {
        if (activeJoint >= joints.Count - 1)
            return;

        if (axisX)
        {
            float newAngle = targetAnglesX[activeJoint] + angle;

            newAngle = Mathf.Clamp(
                newAngle,
                minAnglesX[activeJoint],
                maxAnglesX[activeJoint]
            );

            startAnglesX[activeJoint] = currentAnglesX[activeJoint];
            targetAnglesX[activeJoint] = newAngle;

            interpolationProgressX[activeJoint] = 0f;
        }
        else
        {
            float newAngle = targetAnglesY[activeJoint] + angle;

            newAngle = Mathf.Clamp(
                newAngle,
                minAnglesY[activeJoint],
                maxAnglesY[activeJoint]
            );

            startAnglesY[activeJoint] = currentAnglesY[activeJoint];
            targetAnglesY[activeJoint] = newAngle;

            interpolationProgressY[activeJoint] = 0f;
        }
    }

    void UpdateJointRotation()
    {
        for (int i = 0; i < joints.Count - 1; i++)
        {
            // =========================
            // ROTACION X
            // =========================

            if (interpolationProgressX[i] < 1f)
            {
                interpolationProgressX[i] +=
                    Time.deltaTime * interpolationSpeed;

                float t = Mathf.Clamp01(interpolationProgressX[i]);

                MyQuaternion startRotationX = new MyQuaternion(
                    rotationAxisX.normalized,
                    startAnglesX[i] * Mathf.Deg2Rad
                );

                MyQuaternion targetRotationX = new MyQuaternion(
                    rotationAxisX.normalized,
                    targetAnglesX[i] * Mathf.Deg2Rad
                );

                MyQuaternion interpolatedRotationX = Interpolation.SLERP(
                    startRotationX,
                    targetRotationX,
                    t
                );

                Vector3 vectorPartX = new Vector3(
                    interpolatedRotationX.x,
                    interpolatedRotationX.y,
                    interpolatedRotationX.z
                );

                float angleX = 2f * Mathf.Atan2(
                    Vector3.Dot(vectorPartX, rotationAxisX.normalized),
                    interpolatedRotationX.w
                ) * Mathf.Rad2Deg;

                float appliedAngleX = angleX - currentAnglesX[i];

                currentAnglesX[i] = angleX;

                Vector3 worldAxisX = transform.TransformDirection(
                    rotationAxisX
                ).normalized;

                FK.ApplyFK(
                    joints,
                    worldAxisX,
                    appliedAngleX,
                    i
                );
            }

            // =========================
            // ROTACION Y
            // =========================

            if (interpolationProgressY[i] < 1f)
            {
                interpolationProgressY[i] +=
                    Time.deltaTime * interpolationSpeed;

                float t = Mathf.Clamp01(interpolationProgressY[i]);

                MyQuaternion startRotationY = new MyQuaternion(
                    rotationAxisY.normalized,
                    startAnglesY[i] * Mathf.Deg2Rad
                );

                MyQuaternion targetRotationY = new MyQuaternion(
                    rotationAxisY.normalized,
                    targetAnglesY[i] * Mathf.Deg2Rad
                );

                MyQuaternion interpolatedRotationY = Interpolation.SLERP(
                    startRotationY,
                    targetRotationY,
                    t
                );

                Vector3 vectorPartY = new Vector3(
                    interpolatedRotationY.x,
                    interpolatedRotationY.y,
                    interpolatedRotationY.z
                );

                float angleY = 2f * Mathf.Atan2(
                    Vector3.Dot(vectorPartY, rotationAxisY.normalized),
                    interpolatedRotationY.w
                ) * Mathf.Rad2Deg;

                float appliedAngleY = angleY - currentAnglesY[i];

                currentAnglesY[i] = angleY;

                Vector3 worldAxisY = transform.TransformDirection(
                    rotationAxisY
                ).normalized;

                FK.ApplyFK(
                    joints,
                    worldAxisY,
                    appliedAngleY,
                    i
                );
            }
        }
    }

    void UpdateArmVisuals()
    {
        for (int i = 0; i < armLines.Count; i++)
        {
            armLines[i].SetPosition(0, joints[i].position);
            armLines[i].SetPosition(1, joints[i + 1].position);
        }
    }
}

