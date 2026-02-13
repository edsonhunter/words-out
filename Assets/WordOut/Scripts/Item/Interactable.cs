using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public abstract class Interactable : MonoBehaviourPun
    {
        [SerializeField]
        private PhotonView _photonView = null;
        public PhotonView PhotonView => _photonView;

        public const float Size = 2f;
        
        public abstract InteractableType Type { get; }

        public void Interact()
        {
            OnInteract();
        }

        protected abstract void OnInteract();
    }

    public enum InteractableType
    {
        Unknown = 0,
        Letter = 1,
        Paper = 2,
        TileWithLetter = 3,
        PaperBox = 4,
        Desk = 5,
        AnswerBoard = 6,
        StopButton = 7
    }
}