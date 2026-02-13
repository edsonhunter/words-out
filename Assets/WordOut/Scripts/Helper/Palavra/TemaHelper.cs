using System.Collections.Generic;
using System.Linq;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra.DTO;
using Newtonsoft.Json;
using UnityEngine;
using Random = System.Random;

namespace Assets.GameJam_grupo_03.Scripts.Helper.Palavra
{
    public static class TemaHelper
    {
        private static List<Tema> temas;
        private static List<string> letras = new List<string>
        {
            "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
            "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"
        };

        static TemaHelper()
        {
            var arquivo = Resources.Load<TextAsset>("stop_pt");
            var temasDto = JsonConvert.DeserializeObject<List<TemaDTO>>(arquivo.text);
            temas = temasDto.Select(x => new Tema(x)).ToList();
        }

        public static bool ValidarResposta(string categoria, string palavra)
        {
            if (palavra.Length == 0)
                return false;
            palavra = palavra.ToLower();
            var letra = palavra[0].ToString();
            var currentTema = temas.First(x => x.Categoria == categoria);

            return currentTema.PalavrasPorLetra[letra].Contains(palavra);
        }

        public static List<string> ListAllCategorias()
        {
            return temas.Select(x => x.Categoria).ToList();
        }

        public static List<string> ListRandomNCategorias(int quantidade = 5)
        {
            return temas.Select(x => x.Categoria).Randomize().Take(quantidade).ToList();
        }

        public static string GetRandomLetter()
        {
            return letras.Randomize().First();
        }

        [RuntimeInitializeOnLoadMethod]
        private static void LoadStaticResources()
        {
        }
    }

    internal static class LinqExtensions
    {
        public static IEnumerable<T> Randomize<T>(this IEnumerable<T> source)
        {
            var rnd = new Random();
            return source.OrderBy((item) => rnd.Next());
        }
    }
}

