using UnityEngine;

public class AutoRickshawScript : MonoBehaviour
{
    [Header("Drive Settings")]
    public float motorForce = 4000f;
    public float steeringAngle = 45f;
    public float brakeForce = 6000f; // Increased for strong stops
    public float boostForce = 3000f;

    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Wheel Visuals")]
    public Transform frontWheelTransform; // single mesh for both front wheels
    public Transform rearLeftWheelTransform;
    public Transform rearRightWheelTransform;

    public float speedKmph;

    private float currentSteerAngle;
    private float currentMotorForce;
    private Rigidbody rb;

    public bool forHire = true;
    public bool cantMove;

    public bool notMoving = false;

    [Header("Audio Settings")]
    public AudioSource engineStartSource;
    public AudioSource engineLoopSource;
    AudioSource hitSource;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0.5f;
        rb.angularDamping = 1f;

        SetArcadeFriction(frontLeftWheel);
        SetArcadeFriction(frontRightWheel);
        SetArcadeFriction(rearLeftWheel);
        SetArcadeFriction(rearRightWheel);

        if (engineStartSource && engineLoopSource)
        {
            engineStartSource.Play();
            Invoke(nameof(PlayEngineLoop), engineStartSource.clip.length);
        }
        hitSource=GetComponent<AudioSource>();
    }

    void PlayEngineLoop()
    {
        engineLoopSource.Play();
    }



    void FixedUpdate()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        currentMotorForce = motorForce * verticalInput;
        currentSteerAngle = steeringAngle * horizontalInput;

        frontLeftWheel.steerAngle = currentSteerAngle;
        frontRightWheel.steerAngle = currentSteerAngle;

        rearLeftWheel.motorTorque = currentMotorForce;
        rearRightWheel.motorTorque = currentMotorForce;

        bool isBraking = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.DownArrow);

        if (isBraking)
        {
            rearLeftWheel.brakeTorque = brakeForce * 5f;
            rearRightWheel.brakeTorque = brakeForce * 5f;

            rearLeftWheel.motorTorque = 0f;
            rearRightWheel.motorTorque = 0f;
        }
        else
        {
            rearLeftWheel.brakeTorque = 0f;
            rearRightWheel.brakeTorque = 0f;
        }

        // Boost
        if (Input.GetKey(KeyCode.LeftShift))
        {
            rb.AddForce(transform.forward * boostForce);
        }

        // Downward force to keep grounded
        rb.AddForce(-transform.up * rb.mass * 5f);
        if (!cantMove)
        {
            UpdateFrontWheelMesh();
            UpdateWheelPose(rearLeftWheel, rearLeftWheelTransform);
            UpdateWheelPose(rearRightWheel, rearRightWheelTransform);
        }

        UpdateSpeed();

        if (speedKmph < 10f && Mathf.Abs(verticalInput) < 0.1f)
        {
            rb.Sleep(); // Put rigidbody to sleep to prevent further motion
            notMoving = true;
        }
        else
        {
            if (rb.IsSleeping()) rb.WakeUp();
            notMoving = false;
        }


    }



    void UpdateFrontWheelMesh()
    {
        Vector3 posL, posR;
        Quaternion rotL, rotR;

        frontLeftWheel.GetWorldPose(out posL, out rotL);
        frontRightWheel.GetWorldPose(out posR, out rotR);

        frontWheelTransform.position = (posL + posR) * 0.5f;
        frontWheelTransform.rotation = rotL;
    }

    void UpdateWheelPose(WheelCollider collider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }

    void UpdateSpeed()
    {
        float speedMetersPerSec = rb.linearVelocity.magnitude;
        speedKmph = speedMetersPerSec * 3.6f;

        if (engineLoopSource)
        {
            engineLoopSource.pitch = Mathf.Lerp(0.8f, 1.2f, speedKmph / 60f); // adjust pitch up to 60 km/h
            engineLoopSource.volume = Mathf.Lerp(1f, 1f, speedKmph / 60f); // optional volume control
        }
    }


    void SetArcadeFriction(WheelCollider wheel)
    {
        WheelFrictionCurve sideFriction = wheel.sidewaysFriction;
        sideFriction.stiffness = 2.5f;
        wheel.sidewaysFriction = sideFriction;

        WheelFrictionCurve fwdFriction = wheel.forwardFriction;
        fwdFriction.stiffness = 3.0f;
        wheel.forwardFriction = fwdFriction;
    }

    void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = rb.linearVelocity.magnitude;

        // Ignore very small bumps
        if (impactSpeed < 2f) return;
            // Volume scales with speed from 0 to 1 (max at 50 km/h)
            float volume = Mathf.Clamp01(impactSpeed / 13.88f); // 13.88 m/s ? 50 km/h
            hitSource.volume = volume;

            hitSource.Play();
        
    }


}
