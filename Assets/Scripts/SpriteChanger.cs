using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteChanger : MonoBehaviour
{
    public Image targetImage;
    public Sprite altSprite;
    private Sprite cache;


   public void ChangeSprite()
    {
        cache = targetImage.sprite;
        targetImage.sprite = altSprite;
        altSprite = cache;
    }

    public void AnimateSprite(float seconds)
    {
        if (cache != null)
            targetImage.sprite = cache;

        else cache = targetImage.sprite;

        StartCoroutine(ChangeSpriteAfter(seconds));
    }

    private IEnumerator ChangeSpriteAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        targetImage.sprite = altSprite;
    }


}
