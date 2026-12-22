using UnityEngine;

public class FreezeRay : BaseSpell
{
    [SerializeField] GameObject beamPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float height;
    [SerializeField] float width;
    [SerializeField] float duration;
    [SerializeField] float slowDuration;
    [SerializeField] int amount;

    void Awake()
    {
        defineStartingValues();
        defineCast();
        updateDescription();
        setTrigger(new onLoop(this, cooldown));
    }
    public override void defineCast()
    {
        targeting = new NearestTarget(enemyLayer, amount);
        casting =  new CastBeam(
            beamPrefab,
            width,
            height,
            duration,
            new IEffect[]
            {
                new DamageEffect(damage, this),
                new SlowEffect(100, slowDuration)
            }
        );
    }
    public override void firstPathEnable()
    {
        width = 10;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        slowDuration = 10;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Targets: " + amount + " (" + GetStartingValue<int>(nameof(amount)) + ")\n" +
        "Slow: 100% for " + slowDuration + "s (" + GetStartingValue<float>(nameof(slowDuration)) + "s)\n" +
        "Width: " + width + " (" + GetStartingValue<float>(nameof(width)) + ")\n" +
        "Height: " + height + " (" + GetStartingValue<float>(nameof(height)) + ")\n" +
        "Duration: " + duration + " (" + GetStartingValue<float>(nameof(duration)) + ")";
    }
}
