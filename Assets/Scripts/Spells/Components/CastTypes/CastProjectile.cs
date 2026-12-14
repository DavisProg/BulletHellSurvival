using UnityEngine;

public class CastProjectile : ICast
{
    GameObject prefab;

    float speed;
    int pierce;
    float size;
    float maxLifeTime;
    bool delayed = false;
    bool rotate = true;
    IEffect[] effects;

    public CastProjectile(GameObject prefab, float speed, int pierce, float size, float maxLifeTime, params IEffect[] effects)
    {
        this.prefab = prefab;
        this.speed = speed;
        this.pierce = pierce;
        this.size = size;
        this.effects = effects;
        this.maxLifeTime = maxLifeTime;
    }
    public CastProjectile SetCollisionDelay(bool delayed = true)
    {
        this.delayed = delayed;
        return this;
    }
    public CastProjectile SetRotation(bool rotate = false)
    {
        this.rotate = rotate;
        return this;
    }
    public void Cast(Transform caster, Vector2 target)
    {
        GameObject proj  = Object.Instantiate(prefab, caster.position, Quaternion.identity);
        proj.GetComponent<Projectile>().Init(target, caster, speed, pierce, size, maxLifeTime, effects, delayed, rotate);
    }
}
