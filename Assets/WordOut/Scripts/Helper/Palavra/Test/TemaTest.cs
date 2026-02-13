using System.Linq;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Helper.Palavra.Test
{
    public class TemaTest : MonoBehaviour
    {

        void Start()
        {
            print(TemaHelper.ValidarResposta("Frutas/Verduras/Legumes", "amora"));
            print(TemaHelper.ValidarResposta("Frutas/Verduras/Legumes", "amorass"));
            print(TemaHelper.ValidarResposta("Grandes Clubes de Futebol", "palmeiras"));
            print(TemaHelper.ValidarResposta("Grandes Clubes de Futebol", "Palmeiras"));
            print(string.Join(", ", TemaHelper.ListAllCategorias().Select(x => x.ToString())));
            print(string.Join(", ", TemaHelper.ListRandomNCategorias(40)));
            print(string.Join(", ", TemaHelper.ListRandomNCategorias(3)));
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
