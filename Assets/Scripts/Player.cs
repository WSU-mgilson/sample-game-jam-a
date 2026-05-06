using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public HingeJoint2D hingeJoint2D;
    public Transform handleTransform;
    public Vector3 dirToMouse;
    private HorizontalLayoutGroup healthBar;
    private SpriteRenderer spriteRenderer;
    public GameObject heartPrefab;
    public float pGain = 10f;
    public float iGain = 0.1f;
    private float integral;
    private float lastError;
    public float dGain = 1f;
    private int healthPoints;
    public int initialHealthPoints = 3;
    private Coroutine healthPointRemovalCoroutine = null;

    void Start()
    {
        // Initialize
        spriteRenderer = GetComponent<SpriteRenderer>();
        healthBar = FindAnyObjectByType<HorizontalLayoutGroup>();
        
        // If we have a saved health points, use that instead
        if (PlayerPrefs.HasKey("Health"))
        {
            healthPoints = PlayerPrefs.GetInt("Health");
        }
        // If we don't, just initialize to the default
        else
        {
            healthPoints = initialHealthPoints;
            PlayerPrefs.SetInt("Health", healthPoints);
            PlayerPrefs.Save();
        }

        // For all the health points we have, add one to the UI
        for(int i = 0; i < healthPoints; i++)
        {
            Instantiate(heartPrefab, healthBar.transform);
        }
    }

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

        // If we go below a certain level, restart the game (fell off the map)
        if (transform.position.y < -50f) RestartGame();
    }

    private void RestartGame()
    {
        // Restart the game by loading "Level1" and resetting the health points
        SceneManager.LoadScene("Level1", LoadSceneMode.Single);
        PlayerPrefs.SetInt("Health", initialHealthPoints);
        PlayerPrefs.Save();
    }

    void OnMousePosition(InputValue inputValue)
    {
        // Calculate the direction that the mouse is in relative to the player's position
        var mousePosition = Camera.main.ScreenToWorldPoint(inputValue.Get<Vector2>());
        var playerPosition = transform.position;
        dirToMouse = mousePosition - playerPosition;
        dirToMouse.z = 0f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // If we haven't collided with an enemy or we have 0 or less HP or we have brief invulnerability, stop
        if (collision.collider.gameObject.layer != LayerMask.NameToLayer("Enemy") ||
            healthPoints <= 0 ||
            healthPointRemovalCoroutine != null) return;

        // Otherwise, remove a health point using a coroutine to allow for brief invulnerability
        healthPointRemovalCoroutine = StartCoroutine(HealthPointRemovalCoroutine());

        // If we have no HP left, restart the game
        if (healthPoints == 0) RestartGame();
    }

    IEnumerator HealthPointRemovalCoroutine()
    {
        // Remove a health point from the UI
        Destroy(healthBar.transform.GetChild(0).gameObject);

        // Remove the health point from the player
        healthPoints--;
        PlayerPrefs.SetInt("Health", healthPoints);
        PlayerPrefs.Save();

        // Flash our sprite briefly showing the player has been hurt and is invulnerable
        var initColor = spriteRenderer.color;
        var flashes = 2;
        var flashTime = 0.1f;

        while (flashes > 0)
        {
            // Flash white, then back to our original color, waiting briefly in between
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(flashTime);
            spriteRenderer.color = initColor;
            yield return new WaitForSeconds(flashTime);
            flashes--;
        }
        
        // Set the coroutine to null so the OnCollisionEnter2D can run again
        healthPointRemovalCoroutine = null;
    }

    void OnApplicationQuit()
    {
        // When the application quits, reset the health points
        PlayerPrefs.SetInt("Health", initialHealthPoints);
        PlayerPrefs.Save();
    }
}