using UnityEngine;

public class Fireball : BaseSpell
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float projectileSize;
    [SerializeField] float explosionSize;
    [SerializeField] float speed;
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
            1,
            projectileSize,
            projectileLifeTime,
            new IEffect[]
            {
                new RepeatEffect(new CastArea(explosionPrefab, explosionSize, new DamageEffect(damage, this)), 0.1f, new PlayerCenter())
            }
        );
    }
    public override void firstPathEnable()
    {
        damage = 30;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        cooldown = 7;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Explosion damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Targets: " + amount + " (" + GetStartingValue<int>(nameof(amount)) + ")\n" +
        "Speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")\n" +
        "Size: " + projectileSize + " (" + GetStartingValue<float>(nameof(projectileSize)) + ")\n" +
        "Explosion size: " + explosionSize + " (" + GetStartingValue<float>(nameof(explosionSize)) + ")";
    }
}
