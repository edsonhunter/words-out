using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class LetterController : Interactable
    {
        [SerializeField]
        private Collider _collider = null;
        private Collider Collider => _collider;

        [SerializeField]
        private LetterNavigationController _letterNavigation = null;
        public LetterNavigationController LetterNavigation => _letterNavigation;

        [SerializeField]
        private string _letra = null;
        public string Letra => _letra;

        public override InteractableType Type => InteractableType.Letter;

        protected override void OnInteract()
        {
            Collider.enabled = false;
        }

        public void Init(string letter)
        {
            // Letter = letter;
        }
    }
}
