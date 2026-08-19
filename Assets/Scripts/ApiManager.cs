using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    [Header("1. Configura esto con TU usuario y repo de GitHub")]
    [SerializeField] private string githubUser = "LuisFernandoParra";
    [SerializeField] private string githubRepo = "Sistemas-interactivos-Actividad-2";

    [Header("2. Referencias de UI (arrastra los objetos del Canvas aqui)")]
    [SerializeField] private TMP_Text playerNameText;   // Arrastra aqui PlayerNameText
    [SerializeField] private Transform cardsContainer;   // El objeto que contiene las cartas
    [SerializeField] private GameObject cardPrefab;      // El Prefab de la carta (con CardItemUI.cs)

    private string FakeApiUrl => $"https://my-json-server.typicode.com/{githubUser}/{githubRepo}/players";

    // API DE TERCEROS: PokeAPI. El Id de cada carta se usa directo como numero de Pokemon.
    private const string ThirdPartyApiUrlFormat = "https://pokeapi.co/api/v2/pokemon/{0}";

    private void Start()
    {
        // Al iniciar, carga por defecto al jugador 1
        LoadPlayer(1);
    }

    // Llama a este metodo desde los botones "Fercho" / "Pogo" / "Cheba"
    // (OnClick del Button en el Inspector) -> este es el mecanismo de intercambio de usuario
    public void LoadPlayer(int playerId)
    {
        // Cancela cualquier peticion anterior que siga esperando respuesta,
        // para evitar que intente trabajar sobre cartas ya destruidas.
        StopAllCoroutines();
        StartCoroutine(GetPlayerFromFakeApi(playerId));
    }

    // --- TU API FALSA: my-json-server ---
    private IEnumerator GetPlayerFromFakeApi(int playerId)
    {
        string url = $"{FakeApiUrl}/{playerId}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error consultando la API falsa: " + request.error);
                yield break;
            }

            PlayerData player = JsonUtility.FromJson<PlayerData>(request.downloadHandler.text);
            playerNameText.text = player.name;

            // Limpia las cartas mostradas anteriormente
            foreach (Transform child in cardsContainer)
            {
                Destroy(child.gameObject);
            }

            if (player.cards != null)
            {
                foreach (int cardId in player.cards)
                {
                    StartCoroutine(GetCardFromThirdPartyApi(cardId));
                }
            }
        }
    }

    // --- API DE TERCEROS: PokeAPI, una carta a la vez ---
    private IEnumerator GetCardFromThirdPartyApi(int cardId)
    {
        string url = string.Format(ThirdPartyApiUrlFormat, cardId);

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Error consultando la API de terceros (Id {cardId}): " + request.error);
                yield break;
            }

            PokemonApiResponse card = JsonUtility.FromJson<PokemonApiResponse>(request.downloadHandler.text);

            GameObject cardGO = Instantiate(cardPrefab, cardsContainer);
            cardGO.GetComponent<CardItemUI>().Setup(card);
        }
    }
}
