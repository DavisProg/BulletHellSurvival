using UnityEngine;

public class Pulse : BaseSpell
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
        setTrigger(new onEnterRange(this, cooldown, gameObject.transform, range, enemyLayer));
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
    public override void firstPathEnable()
    {
        strength = 50;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        range = 5;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription = 
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")\n" +
        "Knockback strength: " + strength + " (" + GetStartingValue<float>(nameof(strength)) + ")\n" +
        "Delay: " + delay + " (" + GetStartingValue<float>(nameof(delay)) + ")";
    }
}

