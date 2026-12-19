using System;
using UnityEngine;
using UnityEngine.Rendering;
public class Pickup : MonoBehaviour
{
    public float time;
    [SerializeField] private int xpAmount;
    [SerializeField] private AudioClip[] soundFX;
    private float volume = 0.6f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(soundFX.Length > 0)
            {
                SoundFXManager.instance.PlaySoundEffect(soundFX, transform, volume, 1f, true);
            }
            if (collision.TryGetComponent(out Player component))
	        {
		        component.increaseXP(xpAmount);
	        }
             Destroy(gameObject);
        }
    }
}

