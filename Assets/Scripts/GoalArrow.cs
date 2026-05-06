using UnityEngine;
using UnityEngine.UI;

public class GoalArrow : MonoBehaviour
{
    private GoalPoint goalPoint;
    private Image image;

    void Start()
    {
        // Initialize
        goalPoint = FindAnyObjectByType<GoalPoint>();
        image = GetComponent<Image>();

        if (goalPoint == null) image.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // If there is no goal in this level don't show the arrow
        if (goalPoint == null)
        {
             image.enabled = false;
             return;
        }
        
        // Check to see if the goal is off screen
        var targetScreenPos = Camera.main.WorldToScreenPoint(goalPoint.transform.position);
        var isBehind = targetScreenPos.z < 0;

        if (isBehind) targetScreenPos *= -1;

        var isOffScreen = isBehind ||
                        targetScreenPos.x < 0 || targetScreenPos.x > Screen.width ||
                        targetScreenPos.y < 0 || targetScreenPos.y > Screen.height;

        // If the goal is off screen, enable the arrow
        image.enabled = isOffScreen;

        // If the goal is off the screen
        if (isOffScreen)
        {
            // Set the arrow rotation
            // Get the angle to rotate the arrow in
            var screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0);
            var direction = (targetScreenPos - screenCenter).normalized;
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            // Set the arrow position
            // Clamp the position of the arrow to the screen's size
            var padding = 50f;
            transform.position = screenCenter + direction * Mathf.Min(
                Mathf.Abs((Screen.width / 2f - padding) / direction.x),
                Mathf.Abs((Screen.height / 2f - padding) / direction.y)
            );
        }
    }
}
