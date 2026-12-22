using UnityEngine;

public class EnergyExplosion : BaseSpell
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float damage;
    [SerializeField] float size;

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
        casting = new CastArea(
            explosionPrefab,
            size,
            new IEffect[]{
            new DamageEffect(damage, this)
            }
        );
    }
    public override void firstPathEnable()
    {
        damage = 5;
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
        "Damage: " + damage + " (" + GetStartingValue<float>(nameof(damage)) + ")\n" +
        "Cooldown: " + cooldown + " (" + GetStartingValue<float>(nameof(cooldown)) + ")\n" +
        "Range: " + range + " (" + GetStartingValue<float>(nameof(range)) + ")\n" +
        "Size: " + size + " (" + GetStartingValue<float>(nameof(size)) + ")";
    }
}
