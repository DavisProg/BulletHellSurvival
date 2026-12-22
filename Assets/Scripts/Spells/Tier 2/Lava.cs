using UnityEngine;

public class Lava : BaseSpell
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;
    [SerializeField] float interval;
    [SerializeField] float duration;
    

    void Awake()
    {
        defineStartingValues();
        defineCast();
        updateDescription();
        setTrigger(new onLoop(this, cooldown));
    }
    public override void defineCast()
    {
        targeting = new RandomPoint();
        casting = new CastAreaLinger(
            explosionPrefab,
            size,
            duration,
            interval,
            new IEffect[]{
            new DamageEffect(damage, this)
            }
        );
    }
    public override void firstPathEnable()
    {
        damage = 15;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        casting = new CastAreaLinger(
            explosionPrefab,
            size,
            duration,
            interval,
            new IEffect[]{
            new DamageEffect(damage, this),
            new SlowEffect(25, duration)
            }
        );
        cooldown = 7;
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Damage per tick: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")\n" +
        "Tick interval: " + interval + "s (" + GetStartingValue<float>(nameof(interval)) + "s)\n" +
        "Duration: " + duration + "s (" + GetStartingValue<float>(nameof(duration)) + "s)\n" +
        "Slow: 25% on second path";
    }
}
