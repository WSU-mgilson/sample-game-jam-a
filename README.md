[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/2acq7Syj)
# Angry Sledgehammer

Play the Demo Here: https://maxgilson.itch.io/angry-sledgehammer

---

## Group Members

| Name |
|------|
| Member 1 — *Max Gilson* |

---

## Game Mechanics

### Mechanic 1 — *Rotating sledgehammer*
The player can press keys or move mouse to rotate the sledgehammer around the player.

The game responds with the appropriate physics.

The player is moved around by the sledgehammer pressing against the world, like a lever.

### Mechanic 2 — *Smashing enemies*
The sledgehammer can smash enemies when swung with enough force.

The enemy explodes.

The player is now able to pass beyond the enemy.

### Mechanic 3 — *Player health*
The player can take damage causing health loss.

The game removes a health point every time the player takes damage.

When all health is lost the player dies.

---

## UI Elements

| # | UI Element | Purpose |
|---|------------|---------|
| 1 | *Health Points* | *Hearts that show how many health points the player has remaining* |
| 2 | *Goal Arrorw* | *An arrow that points in the direction of the goal* |

---

## Core Gameplay Loop

The player is a small cube that has a long sledgehammer.
The sledgehammer can be used to leverage the player and move across the environment.
Occasionally, enemies will get in the player's way and can hurt the player causing a level restart.
If the player reaches the goal they win!

---

### How to Win

1. Player character physically reaches the goal point.

---

### How to Lose

1. Player loses all health points.

---

## Anticipated Challenges

1. **Sledgehammer physics** — It might be a challenge to get the movement physics implemented properly.

2. **Enemy logic** — It might be a challenge to make the enemies to move around in the level, if at all.

3. **Camera** — It might be a challenge to keep the camera feeling "right".

---

## Screenshots

### Before
![Before Screenshot](screenshots/before.png)
*Caption: The player is holding the sledgehammer.*

### After
![After Screenshot](screenshots/after.png)
*Caption: The player has used the sledgehammer to move on the blocks.*

### Mechanics and UI
![Mechanic Screenshot](screenshots/milestone-2.png)
*Caption: The player smashes an enemy with the sledgehammer and has 3 health points in the UI at bottom left*

![Mechanic Screenshot](screenshots/milestone-3.png)
*Caption: Arrow shows where the goal is.*

---

## Input & Code Highlight

**File:** `Assets/Scripts/Player.cs` &nbsp;|&nbsp; **Lines:** `14–49`

**What it does:**
This code implements a PID controller that allows for rotating the sledgehammer around the player with the mouse.
It also allows the player to extend the reach of the sledgehammer.

```csharp
// Uses mouse position for PID control of the sledgehammer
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
```

---

*README last updated: 5-6-2026*
