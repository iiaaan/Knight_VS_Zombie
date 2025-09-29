using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    [SerializeField] protected float CD;
    protected float CDTimer;

    protected virtual void Update()
    {
        CDTimer -= Time.deltaTime;

    }

    public virtual bool CanUseSkill()
    {
        if(CDTimer < 0)
        {
            UseSkill();
            CDTimer = CD;
            return true;
        }
        Debug.Log("Skill in Cd");
        return false;
    }

    public virtual void UseSkill()
    {

    }
   
}
