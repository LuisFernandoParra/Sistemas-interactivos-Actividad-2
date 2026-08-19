using System;

// Modelo para la respuesta de la API de terceros: PokeAPI
// https://pokeapi.co/api/v2/pokemon/{id}
//
// Ejemplo: https://pokeapi.co/api/v2/pokemon/25 -> Pikachu
// Cada Id numerico de tu API falsa (los "cards" del jugador) se usa DIRECTO
// como el numero del Pokemon. No hace falta armar ninguna baraja ni indices.

[Serializable]
public class PokemonSprites
{
    public string front_default; // URL directa a la imagen PNG del Pokemon
}

[Serializable]
public class PokemonApiResponse
{
    public string name;
    public PokemonSprites sprites;
}
