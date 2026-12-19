using System;
using System.Collections;
using UnityEngine;

public class StatusController : MonoBehaviour
{
    [SerializeField] GameObject freezeObj;
    private Animator animator;
    bool frozen = false;
    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
    }

    public IEnumerator Freeze(float duration)
    {
        if (!frozen)
        {
        
        frozen = true;
        if (animator)
        {
            animator.speed = 0;
        }
        GameObject createdFreezeObj = Instantiate(freezeObj, transform.position, Quaternion.identity, transform);
        yield return new WaitForSeconds(duration);
        if (animator)
        {
            animator.speed = 1;
        }
        frozen = false;
        Destroy(createdFreezeObj);
        }
    }
}
