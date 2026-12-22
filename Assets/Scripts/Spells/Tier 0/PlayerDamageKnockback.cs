using UnityEngine;

public class PlayerDamageKnockback : BaseSpell
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float size;
    [SerializeField] float strength;
    [SerializeField] float delay;
    void Awake()
    {
        defineStartingValues();
        defineCast();
        updateDescription();
        setTrigger(new onPlayerDamage(gameObject.GetComponent<Player>()));
    }
    public override void defineCast()
    {
        targeting = new PlayerCenter();
        casting =  new CastArea(
            explosionPrefab,
            size,
            new KnockbackEffect(strength, delay, gameObject.transform)
        ).SetAnimated(false);
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Trigger: Player takes damage\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")\n" +
        "Knockback strength: " + strength + " (" + GetStartingValue<float>(nameof(strength)) + ")\n" +
        "Delay: " + delay + " (" + GetStartingValue<float>(nameof(delay)) + ")";
    }
}
