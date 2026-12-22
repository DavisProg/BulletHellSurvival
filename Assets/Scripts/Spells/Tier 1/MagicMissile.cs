using UnityEngine;
public class MagicMissile : BaseSpell
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;
    [SerializeField] float speed;
    [SerializeField] int pierce;
    [SerializeField] int missileAmount;
    [SerializeField] float projectileLifeTime;

    void Awake()
    {
        defineCast();
        defineStartingValues();
        updateDescription();
        setTrigger(new onLoop(this, cooldown));
    }
    public override void defineCast()
    {
        targeting = new NearestTarget(enemyLayer, missileAmount);
        casting =  new CastProjectile(
            projectilePrefab,
            speed,
            pierce,
            size,
            projectileLifeTime,
            new IEffect[]
            {
                new DamageEffect(damage, this)
            }
        );
    }
    public override void firstPathEnable()
    {
        damage = 3;
        defineCast();
        updateDescription();
    }
    public override void secondPathEnable()
    {
        missileAmount = 3;
        defineCast();
        updateDescription();
    }
    protected override void updateDescription()
    {
        spellStatDescription = 
        "Damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ") \n" + 
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ") \n" + 
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ") \n" + 
        "Quantity: " + missileAmount + " (" + GetStartingValue<int>(nameof(missileAmount)) + ") \n" + 
        "Speed: " + speed + " (" + GetStartingValue<float>(nameof(speed)) + ")";
        
    }
}
