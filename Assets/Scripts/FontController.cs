using UnityEngine;
using TMPro;

public class FontController : MonoBehaviour
{
    public TMP_Text textElement;
    public TMP_FontAsset newFont;

    public void ChangeFont()
    {
        if (textElement != null && newFont != null)
        {
            textElement.font = newFont;
        }
    }
}
