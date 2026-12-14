using UnityEngine;
using System.Collections;

public class Beam : MonoBehaviour
{

    IEffect[] effects;
    Collider2D col;
    Vector2 playerLocation;
    Vector2 target;
    GameObject player;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        player = GameObject.Find("Player");
        col.enabled = false;
    }
    void FixedUpdate()
    {
        playerLocation = player.transform.position;
        transform.position = player.transform.position;
        Vector2 direction = (target - playerLocation).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    public void Init(Vector2 target, Transform caster, float height, float width, float duration, IEffect[] effects)
    {
        this.effects = effects;
        this.target = target;


        gameObject.transform.localScale = new Vector3(width, height, 1f);

        playerLocation = caster.position;
        Vector2 direction = (target - playerLocation).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);
        col.enabled = true;
        StartCoroutine(Stay(duration));
    }

    void OnTriggerEnter2D(Collider2D collision){
        if (collision.isTrigger)
        {
            return;
        }
        if (collision.gameObject.CompareTag("Enemy")){
		    if (collision.TryGetComponent(out Enemy enemy)){
                foreach (var eff in effects)
                {
                    eff.Apply(collision.gameObject);
                }
            }
        }   
    }
    IEnumerator Stay(float duration){
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
