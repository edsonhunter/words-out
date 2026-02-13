using System;
using System.Collections.Generic;
using System.Linq;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra.DTO;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Helper.Palavra
{
    public class Tema
    {
        public string Language { get; set; }
        public string Categoria { get; set; }
        public Dictionary<string, List<string>> PalavrasPorLetra { get; set; }

        public Tema()
        {
            PalavrasPorLetra = new Dictionary<string, List<string>>();
            Language = string.Empty;
            Categoria = string.Empty;
        }

        public Tema(TemaDTO tema) : this()
        {
            Language = tema.Language;
            Categoria = tema.Categoria;

            var letras = new List<string>
            {
                "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
                "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"
            };
            foreach (var letra in letras)
            {
                try
                {
                    var letraObj = (LetraDTO) tema.PalavrasPorLetra.GetType().GetProperty(letra)
                        .GetValue(tema.PalavrasPorLetra);
                    var palavras = letraObj.Palavras;
                    PalavrasPorLetra.Add(letra, palavras.Select(x => x.Palavra).ToList());
                }
                catch (NullReferenceException)
                {
                    Debug.LogWarning($"não foi possível encontrar a letra [{letra}] na categoria [{Categoria}], language [{Language}]");
                }
            }
        }
    }
}