using UnityEngine;

public class Snowball : BaseSpell
{
   [SerializeField] GameObject projectilePrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;
    [SerializeField] float speed;
    [SerializeField] int pierce;
    [SerializeField] float slowPercentage;
    [SerializeField] float slowDuration;
    [SerializeField] int amount;
    [SerializeField] float projectileLifeTime;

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
        casting =  new CastProjectile(
            projectilePrefab,
            speed,
            pierce,
            size,
            projectileLifeTime,
            new IEffect[]
            {
                new DamageEffect(damage, this),
                new SlowEffect(slowPercentage, slowDuration)
            }
        );
    }
    public override void firstPathEnable()
    {
        amount = 5;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        slowPercentage = 50;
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
        "Slow: " + slowPercentage + "% (" + GetStartingValue<float>(nameof(slowPercentage)) + "%) for " + slowDuration + "s (" + GetStartingValue<float>(nameof(slowDuration)) + "s)\n" +
        "Speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")\n" +
        "Pierce: " + pierce + " (" + GetStartingValue<int>(nameof(pierce)) + ")";
    }
}
