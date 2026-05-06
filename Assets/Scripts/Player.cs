using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public HingeJoint2D hingeJoint2D;
    public Transform handleTransform;
    public Vector3 dirToMouse;
    public float pGain = 10f;
    public float iGain = 0.1f;
    private float integral;
    private float lastError;
    public float dGain = 1f;
    void Update()
    {
        // Calculate the current angle and the target angle based on mouse direction
        var currentAngle = Vector2.SignedAngle(Vector2.up, hingeJoint2D.transform.up);
        var targetAngle = Vector2.SignedAngle(Vector2.up, dirToMouse.normalized);
        
        // Implement a PID control for smooth rotating of the sledgehammer
        // PID Control: Proportional, Integral, Derivative
        // Help: https://www.youtube.com/watch?v=roxhVW3KeRY
        var error = -Mathf.DeltaAngle(currentAngle, targetAngle);
        integral += error * Time.deltaTime;
        var derivative = (error - lastError) / Time.deltaTime;
        lastError = error;

        // Control the motor's speed based on PID signals and gains
        var motor = hingeJoint2D.motor;
        motor.motorSpeed = pGain * error + iGain * integral + dGain * derivative;
        hingeJoint2D.motor = motor;

        // Use the mouse distance to control how far the sledgehammer sticks out
        // Clamp it to a distance of 3 so it has a limit to how far it can reach
        var dist = 3f * Mathf.Clamp(dirToMouse.magnitude/3f, 0f, 1f);
        hingeJoint2D.anchor = new Vector2(0, -dist);
        hingeJoint2D.connectedAnchor = Vector2.zero;
    }

    void OnMousePosition(InputValue inputValue)
    {
        // Calculate the direction that the mouse is in relative to the player's position
        var mousePosition = Camera.main.ScreenToWorldPoint(inputValue.Get<Vector2>());
        var playerPosition = transform.position;
        dirToMouse = mousePosition - playerPosition;
        dirToMouse.z = 0f;
    }
}