using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// Este script va sobre el Prefab de "Carta"
// (un Panel/GameObject con una Image y un Text - TextMeshPro hijos)
public class CardItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text cardNameText; // Arrastra aqui CardNameText
    [SerializeField] private Image cardImage;        // Arrastra aqui CardImage

    public void Setup(PokemonApiResponse card)
    {
        cardNameText.text = Capitalize(card.name);

        if (card.sprites != null && !string.IsNullOrEmpty(card.sprites.front_default))
        {
            StartCoroutine(DownloadImage(card.sprites.front_default));
        }
    }

    private string Capitalize(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        return char.ToUpper(text[0]) + text.Substring(1);
    }

    private IEnumerator DownloadImage(string url)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                cardImage.sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
            }
            else
            {
                Debug.LogWarning("No se pudo descargar la imagen de la carta: " + request.error);
            }
        }
    }
}
