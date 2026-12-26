using System.Collections;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;

public class DamageFlashAnimator : MonoBehaviour
{
    public static DamageFlashAnimator instance;
    [SerializeField] AnimationCurve animationCurve;
    [SerializeField] GameObject damageFlashImage;
    [SerializeField] float duration;
    [SerializeField] float colorIntensity;
    Image image;
    void Start()
    {
        if (!instance)
        {
            instance = this;
        }
        image = damageFlashImage.GetComponent<Image>();
    }

    public IEnumerator AnimateDamage()
    {
        Debug.Log("Starting damage animation!");
        float elapsedTime = 0;
        damageFlashImage.SetActive(true);
        var color = image.color;
        while(elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            color.a = animationCurve.Evaluate(elapsedTime / duration) * colorIntensity;
            image.color = color;
            yield return null;
        }
        damageFlashImage.SetActive(false);
        Debug.Log("Finished damage animation!");
        
    }

}
