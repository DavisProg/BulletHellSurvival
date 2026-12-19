using UnityEngine;
using System.Collections;
using DG.Tweening;

public class Beam : MonoBehaviour
{

    IEffect[] effects;
    Collider2D col;
    Vector2 playerLocation;
    Vector2 target;
    GameObject player;
    [SerializeField] AudioClip[] soundFX;
    [SerializeField] float pitch = 1f;
    [SerializeField] float volume = 1f;
    SpriteRenderer spriteRenderer;


    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        player = GameObject.Find("Player");
        col.enabled = false;
        if(soundFX.Length > 0)
        {
            SoundFXManager.instance.PlaySoundEffect(soundFX, transform, volume, pitch);
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        playerLocation = player.transform.position;
        transform.position = player.transform.position;
        Vector2 direction = (target - playerLocation).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    public void Init(Vector2 target, Transform caster, float height, float width, float duration, IEffect[] effects, bool animated = true, bool animatedVertically = true)
    {
        this.effects = effects;
        this.target = target;

        if (animated)
        {
            BeamAnimate(width, height, animatedVertically, duration);
        }
        else
        {
            gameObject.transform.localScale = new Vector3(width, height, 1f);
            spriteRenderer.drawMode = SpriteDrawMode.Tiled;
            spriteRenderer.size = new Vector2(width, height);
        }

        playerLocation = caster.position;
        Vector2 direction = (target - playerLocation).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);
        col.enabled = true;
        StartCoroutine(Stay(duration));
    }
    void BeamAnimate(float width, float height, bool vertical, float duration)
    {
        if (vertical)
        {
            spriteRenderer.size = new Vector2(width, 0f);
        }
        else
        {
            spriteRenderer.size = new Vector2(0f, height);
        }

        DOTween.To(
            () => spriteRenderer.size,
            x => spriteRenderer.size = x,
            new Vector2(width, height),
            duration
        ).SetEase(Ease.OutCubic);
        DOTween.To(
            () => GetComponent<BoxCollider2D>().size,
            x => GetComponent<BoxCollider2D>().size = x,
            new Vector2(width, height),
            duration
        );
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
