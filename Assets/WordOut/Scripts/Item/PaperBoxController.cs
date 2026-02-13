using System.Collections;
using System.Collections.Generic;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra;
using Photon.Pun;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class PaperBoxController : Interactable
    {
        public override InteractableType Type => InteractableType.PaperBox;

        [SerializeField]
        private GameObject _paperPrefab = null;
        private GameObject PaperPrefab => _paperPrefab;

        public bool Occupied { get; set; }

        private void Start()
        {
            Occupied = false;
        }

        protected override void OnInteract()
        {

        }

        public Interactable UsePaperBox()
        {
            if (Occupied)
                return null;

            Occupied = true;
            var paper = PhotonNetwork.Instantiate(PaperPrefab.name, Vector3.zero, Quaternion.identity);
            return paper.GetComponent<Interactable>();
        }

        public void Release()
        {
            Occupied = false;
        }
    }
}