using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts
{
    public interface ILetterNavigationController
    {
        void GoToDestino(Vector3 destino);
        void OnGet();
        void OnRelease();
    }
}