using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    private SpriteRenderer SR;
        

    [Header("FlashFX")]
    [SerializeField] private Material hitMat;
    private Material originMat;

    private void Start()
    {
        SR = GetComponentInChildren<SpriteRenderer>();
        originMat = SR.material;
        
    }

    private IEnumerator FlashFX()
    {
        SR.material = hitMat;
        yield return new WaitForSeconds(.2f);
        SR.material = originMat;        


    }
    
    private void RedColorBlink()
    {
        if (SR.color != Color.white)
            SR.color = Color.white;
        else
            SR.color = Color.red;
    }

    private void CancelRedBlink()
    {
        CancelInvoke();
        SR.color = Color.white;
    }
}
