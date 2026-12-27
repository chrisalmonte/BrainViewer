using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkullControl : MonoBehaviour
{

    private Material skullMat;
    private bool currentlySolving = false;

    private float
        reveal = 0,
        disolve = 0;

    public float
        revealSpeed = 1.5f,
        disolveSpeed = 0.7f,
        disolveAdvantage = 0.4f;
    
    

    private void Start()
    {
        skullMat = GetComponent<Renderer>().material;    
    }

   
    private IEnumerator HideSkull()
    {
        currentlySolving = true;

        while (reveal < 0.6)
        {
            reveal += revealSpeed * Time.deltaTime;
            skullMat.SetFloat("Vector1_D28C66CD", reveal);
            yield return null;
        }

        skullMat.SetFloat("Vector1_D28C66CD", 0.6f);

        disolve += disolveAdvantage;

        while (disolve < 0.89)
        {
            disolve += disolveSpeed * Time.deltaTime;
            skullMat.SetFloat("Vector1_ABEB9AC5", disolve);
            yield return null;
        }

        skullMat.SetFloat("Vector1_ABEB9AC5", 0.89f);

        currentlySolving = false;
    }

    private IEnumerator ShowSkull()
    {
        currentlySolving = true;

        while (disolve > 0)
        {
            disolve -= disolveSpeed * Time.deltaTime;
            if (disolve <= disolveAdvantage)
                disolve = 0;
            skullMat.SetFloat("Vector1_ABEB9AC5", disolve);
            yield return null;
        }

        skullMat.SetFloat("Vector1_ABEB9AC5", 0);

        while (reveal > 0)
        {
            reveal -= revealSpeed * Time.deltaTime;
            skullMat.SetFloat("Vector1_D28C66CD", reveal);
            yield return null;
        }

        skullMat.SetFloat("Vector1_D28C66CD", 0);

        currentlySolving = false;
    }

    public void SkullMenuControl(bool show)
    {
        if (currentlySolving)
            return;

        if (show)
            StartCoroutine(ShowSkull());

        else StartCoroutine(HideSkull());
    }

    public void SetSkullOpacity(float value)
    {
        skullMat.SetFloat("Vector1_A32053B1", value);
    }
}
