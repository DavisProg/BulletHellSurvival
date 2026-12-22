using UnityEngine;

public class Geobrah : BaseSpell
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float speed;
    [SerializeField] float size;
    [SerializeField] int pierce;
    [SerializeField] int projectileCount;
    [SerializeField] float damage;
    [SerializeField] float projectileLifeTime;

    void Awake()
    {
        defineStartingValues();
        defineCast();
        updateDescription();
        setTrigger(new onEnterRange(this, cooldown, gameObject.transform, range, enemyLayer));
    }
    public override void defineCast()
    {
        targeting = new NearestTarget(enemyLayer, projectileCount);
        casting =  new CastProjectile(
            projectilePrefab,
            speed,
            pierce,
            size,
            projectileLifeTime,
            new DamageEffect(damage, this)
        );
    }
    public override void firstPathEnable()
    {
        range = 5;
        projectileLifeTime = 0.4f;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        projectileCount = 4;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription =
        "Damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Projectiles: " + projectileCount + " (" + GetStartingValue<int>(nameof(projectileCount)) + ")\n" +
        "Speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")\n" +
        "Pierce: " + pierce + " (" + GetStartingValue<int>(nameof(pierce)) + ")\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")";
    }
}
