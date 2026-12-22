using UnityEngine;

public class BlackHole : BaseSpell
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;
    [SerializeField] float speed;
    [SerializeField] float pullStrength;
    [SerializeField] float pullInterval;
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
        targeting = new NearestTarget(enemyLayer, 1);
        casting = new CastAreaLinger(
            explosionPrefab,
            size,
            duration,
            interval,
            new IEffect[]{
            new DamageEffect(damage, this),
            new PullEffect(pullStrength, duration, pullInterval)
            }
        ).SetMovement(speed);
    }
    public override void firstPathEnable()
    {
        speed = 4;
        damage = 60;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        cooldown = 10;
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Damage per tick: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")\n" +
        "Duration: " + duration + "s (" + GetStartingValue<float>(nameof(duration)) + "s)\n" +
        "Movement speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")\n" +
        "Pull strength: " + pullStrength + " (" + GetStartingValue<float>(nameof(pullStrength)) + ")\n" +
        "Pull interval: " + pullInterval + "s (" + GetStartingValue<float>(nameof(pullInterval)) + "s)";
    }
}
