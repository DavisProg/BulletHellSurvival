using UnityEngine;

public class PoisonDart : BaseSpell
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;
    [SerializeField] float speed;
    [SerializeField] int pierce;
    [SerializeField] float damagePerInterval;
    [SerializeField] float damageDuration;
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
        casting = new CastProjectile(
            projectilePrefab,
            speed,
            pierce,
            size,
            projectileLifeTime,
            new DamageOverTimeEffect(damage, damagePerInterval, damageDuration, this)
        );
    }
    public override void firstPathEnable()
    {
        damage = 10;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        pierce = 3;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Total damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Damage per tick: " + damagePerInterval + " (" + GetStartingValue<float>(nameof(damagePerInterval)) + ")\n" +
        "Damage duration: " + damageDuration + "s (" + GetStartingValue<float>(nameof(damageDuration)) + "s)\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Targets: " + amount + " (" + GetStartingValue<int>(nameof(amount)) + ")\n" +
        "Speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")\n" +
        "Pierce: " + pierce + " (" + GetStartingValue<int>(nameof(pierce)) + ")";
    }
}
