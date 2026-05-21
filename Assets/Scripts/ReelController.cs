using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ReelController : MonoBehaviour
{
    // list of available symbols while spinning
    public Sprite[] symbols;

    // image component to show current symbol
    Image image;

    // it is to show virtual spin effect
    RectTransform rect;

    // stores final symbol after the spin stops 
    int currentIndex;

    // original reel position
    Vector2 startPos;


    void Start()
    {
        image = GetComponent<Image>();

        rect = GetComponent<RectTransform>();

        startPos = rect.anchoredPosition;
    }

    // simulates reel spinning for given duration
    public IEnumerator Spin( float duration )
    {
        float timer = 0;

        // keeps changing symbol until duration completes
        while ( timer < duration )
        {
            currentIndex = Random.Range( 0, symbols.Length );  // select random symbol

            image.sprite = symbols[ currentIndex ];  // show selected symbol

            rect.anchoredPosition = startPos + Vector2.down * 20; // move reel slightly downward for spin illusion

            yield return new WaitForSeconds( 0.04f ); // wait before showing next symbol

            rect.anchoredPosition = startPos;  // return reel to origianl position

            timer += 0.04f;
        }

        rect.anchoredPosition = startPos;
    }

    // return final symbol index used to calculate win/lose
    public int GetResult()
    {
        return currentIndex;
    }
}