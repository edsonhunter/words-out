using UnityEngine;
using UnityEngine.AI;

namespace Assets.GameJam_grupo_03.Scripts
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class LetterNavigationController : MonoBehaviour, ILetterNavigationController
    {
        [HideInInspector]
        public NavMeshAgent agent;
        private Vector3 ultimoDestino;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        void Start()
        {
            ultimoDestino = default;
        }

        public void GoToDestino(Vector3 destino)
        {
            ultimoDestino = destino;
            agent.SetDestination(ultimoDestino);
        }

        public void OnGet()
        {
            agent.ResetPath();
        }

        public void OnRelease()
        {
            if (ultimoDestino != default)
                agent.SetDestination(ultimoDestino);
        }
    }
}
