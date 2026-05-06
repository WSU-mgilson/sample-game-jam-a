using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    public float minDist = 5f;
    public float speed = 1f;
    public float forceToDestroy = 1f;
    private Player player;
    private Rigidbody2D rbody2D;
    public GameObject explosionParticles;
    private GameObject explosion;
    private Coroutine shrinkAndDestroyCoroutine = null;

    void Start()
    {
        // Find the player in the scene and get our rigidbody
        player = FindAnyObjectByType<Player>();
        rbody2D = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Calculate the direction towards the player
        var dirToPlayer = player.transform.position - transform.position;
        dirToPlayer.z = 0f;

        // If the player is within the distance that we should chase them in
        if (dirToPlayer.magnitude < minDist)
        {
            // Apply a force in the X axis to move towards and chase the player
            dirToPlayer.y = 0f;
            rbody2D.AddForce(speed * dirToPlayer.normalized, ForceMode2D.Impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Get all the contact points that have been made in this collision
        var contacts = new ContactPoint2D[collision.contactCount];
		collision.GetContacts(contacts);

        // Calculate the amount of force done from the sledgehammer making contact
		var totalImpulse = 0f;
        var contactPosition = transform.position;
		foreach (var contact in contacts)
        {
            // If we hit a non-sledgehammer, skip
            if (contact.collider.gameObject.layer != LayerMask.NameToLayer("Sledgehammer")) continue;
			totalImpulse += contact.normalImpulse;
            contactPosition = contact.point;
            contactPosition.z = 0f;
		}

        // If we were hit by a sledgehammer hard enough and we are not currently being destroyed
        if (totalImpulse >= forceToDestroy && shrinkAndDestroyCoroutine == null)
        {
            // Create an explosion effect from a prefab
            explosion = Instantiate(explosionParticles, transform);
            explosion.transform.position = transform.position;
            
            // Calculate the direction we were hit from to rotate our explosion effect in that direction
            var hitDir = contactPosition -  transform.position;
            hitDir.z = 0f;
            explosion.transform.rotation = Quaternion.LookRotation(hitDir.normalized, Vector3.up);

            // Shrink and destroy
            shrinkAndDestroyCoroutine = StartCoroutine(ShrinkAndDestroy());
        }      
    }

    IEnumerator ShrinkAndDestroy()
    {
        // Unparent the explosion so when we are shrunk and destroyed the explosion remains
        explosion.transform.SetParent(null);

        // Wait for a physics update to give the particle system some momentum
        yield return new WaitForFixedUpdate();
        explosion.GetComponent<Rigidbody2D>().linearVelocity = rbody2D.linearVelocity;

        // Disable this collider so that when cannot damage the player any more
        var collider = GetComponent<Collider2D>();
        collider.enabled = false;
        collider.attachedRigidbody.simulated = false;

        // Shrink over a short period of time
        var initTime = 0.2f;
        var time = initTime;
        while(time >= 0f)
        {
            // Change the local scale to make it look like we're flattening over time
            transform.localScale = new()
            {
              x = 1f + 3f * (time / initTime),
              y = time / initTime,
              z = 1f
            };

            // Wait until next frame
            yield return null;
            time -= Time.deltaTime;
        }

        // Destroy this enemy
        Destroy(gameObject);
    }
}
