using System;

// Representa la respuesta de TU api falsa (my-json-server.typicode.com)
// Endpoint que vamos a consultar:
// https://my-json-server.typicode.com/<TU_USUARIO>/<TU_REPO>/players/<id>
//
// Ejemplo de respuesta:
// { "id": 1, "name": "Ana Torres", "cards": [46986414, 89631139, 70781052] }

[Serializable]
public class PlayerData
{
    public int id;
    public string name;
    public int[] cards; // Ids numericos de las cartas del jugador
}
