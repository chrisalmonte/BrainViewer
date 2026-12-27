using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuPanel : MonoBehaviour
{
    private RectTransform menu;
    private bool isAnimating = false;
    private bool isHidden = true;
    private Vector2 originalPosition;

    [Header("Hide/Show Animation")]

    public Vector2 revealedPosition;
    public float animationSpeed;

    // Start is called before the first frame update
    void Start()
    {
        menu = GetComponent<RectTransform>();
        originalPosition = menu.anchoredPosition;
    }

    
    public void MovePanel()
    {
        if (!isAnimating)        
            StartCoroutine(AnimatePanel());
     }

    private IEnumerator AnimatePanel()
    {
        isAnimating = true;
        float currentAnimationTime = 0;
        Vector2 from = menu.anchoredPosition;
        Vector2 to;
        to = isHidden ?  revealedPosition : originalPosition; 

        while (currentAnimationTime<1)
        {
            menu.anchoredPosition = Vector2.Lerp(from, to, currentAnimationTime);
            currentAnimationTime += Time.deltaTime * animationSpeed;
            yield return null;
        }

        menu.anchoredPosition = Vector2.Lerp(from, to, 1);

        isHidden = !isHidden;
        isAnimating = false;
    }

}
