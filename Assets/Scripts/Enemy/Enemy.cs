using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public float speed = 1.5f;
    public float maxSpeed = 1.5f;
    [SerializeField] protected float separationDistance = 1.5f;
    [SerializeField] protected float separationStrength = 2f;
    [SerializeField] protected float seperationWeight = 0.5f;

    [SerializeField] PickupData[] xpList;
    bool canMove = true;
    protected Rigidbody2D rb;
    protected Vector2 moveDirection;
    protected Transform target;
    protected bool facingRight = true;

    public float health = 7;
    [SerializeField] private GameObject damageDisplay;
    public event Action<Enemy, BaseSpell> onDeath;
    [SerializeField] protected bool isRegisteredForDeath = false;
    [SerializeField] AudioClip[] damageSoundFX;
    [SerializeField] AudioClip[] deathSoundFX;
    [SerializeField] float minPitch, maxPitch;

    void die(BaseSpell source)
    {
        float chosenNum = UnityEngine.Random.Range(1, 101);
        GameObject chosenObj = null;
        foreach(PickupData data in xpList)
        {
            if(chosenNum <= data.maxNum)
            {
                chosenObj = data.pickupObj;
                break;
            }
        }
        Instantiate(chosenObj, transform.position, Quaternion.identity);
        Debug.Log("Died from " + source);
        onDeath?.Invoke(this, source);
        if(deathSoundFX.Length > 0)
        {
            float pitch = UnityEngine.Random.Range(minPitch, maxPitch);
            SoundFXManager.instance.PlaySoundEffect(deathSoundFX, transform, 1f, pitch, true);
        }
        Destroy(gameObject);
    }
    public void takeDamage(float damage, BaseSpell source)
    {
        health -= damage;
        displayDamage(damage);
        Debug.Log("Took damage from " + source);
        if(damageSoundFX.Length > 0)
        {
            SoundFXManager.instance.PlaySoundEffect(damageSoundFX, transform, 1f, 1f);
        }
        if (!isRegisteredForDeath)
        {
            EnemyDeathController.Instance.RegisterEnemyDeathEvent(this);
            isRegisteredForDeath = true;
        }
        if (health <= 0)
        {
            die(source);
        }
        else
        {
            
        }
    }
    private void displayDamage(float damage)
    {
        Debug.Log(damageDisplay);
        if (damageDisplay)
        {
            GameObject text = Instantiate(damageDisplay, transform.position, Quaternion.identity);
            text.GetComponent<DamageDisplay>().SetNumber(damage, 0.3f);
        }
    }
    public void move()
    {
        if (target)
        {
            if (canMove)
            {
                Vector2 separation = getSeperationForce();
                Vector2 finalDirection = moveDirection + separation * seperationWeight;
                rb.linearVelocity = finalDirection.normalized * speed;
                tryFlip();
            }
        }
    }
    public void disableMovement()
    {
        canMove = false;
    }
    public void enableMovement()
    {
        canMove = true;
    }
    public void getDirection()
    {
        if (target)
        {
           Vector3 direction = (target.position - transform.position).normalized; 
           moveDirection = direction;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(collision.gameObject.TryGetComponent(out Player player))
            {
                player.takeDamage(1);
            }
        }
    }
    private Vector2 getSeperationForce()
    {
        Vector2 separation = Vector2.zero;

        Collider2D[] overlappingEnemies = new Collider2D[10];
        int overlappingEnemyCount = Physics2D.OverlapCircleNonAlloc(transform.position, separationDistance, overlappingEnemies, 1 << gameObject.layer);

        for(int i = 0; i < overlappingEnemyCount; i++)
        {
            Collider2D col = overlappingEnemies[i];
            if (col.gameObject == gameObject)
            {
                continue;
            }
            Vector2 away = transform.position - col.transform.position;
            if (away.magnitude > 0)
            {
                separation += away.normalized / away.magnitude;
            }
        }
        return separation * separationStrength;
    }
    public void tryFlip()
    {
        if (target.transform.position.x > transform.position.x && facingRight)
        {
            facingRight = !facingRight;
            transform.localEulerAngles = new Vector3(0, 180, 0);
        }
        else if (target.transform.position.x < transform.position.x && !facingRight)
        {
            facingRight = !facingRight;
            transform.localEulerAngles = new Vector3(0, 0, 0);
        }
    }
}
