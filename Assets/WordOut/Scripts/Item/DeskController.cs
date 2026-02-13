using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class DeskController : Interactable
    {
        public override InteractableType Type => InteractableType.Desk;

        [FormerlySerializedAs("_paper")]
        [SerializeField]
        private GameObject _paperPrefab = null;
        private GameObject PaperPrefab => _paperPrefab;
        private GameObject Paper { get; set; }

        private TileWithLetterController TileWithLetter { get; set; }

        [SerializeField]
        private GameObject _tileWithLetterPrefab = null;
        private GameObject TileWithLetterPrefab => _tileWithLetterPrefab;

        private InteractableType ObjectOnDesk { get; set; }

        private void Start()
        {
            ObjectOnDesk = InteractableType.Unknown;
        }

        protected override void OnInteract()
        {

        }

        public Interactable Interact(Interactable interactable)
        {
            if (interactable == null)
            {
                if (ObjectOnDesk != InteractableType.TileWithLetter)
                    return null;
                return GetTileWithLetter();
            }


            var itemType = interactable.Type;

            if (itemType != InteractableType.Paper && itemType != InteractableType.Letter)
                return null;

            if (itemType == InteractableType.Paper)
            {
                if (ObjectOnDesk != InteractableType.Unknown)
                    return null;
                SetPaper();
            }
            else if (itemType == InteractableType.Letter)
            {
                if (ObjectOnDesk != InteractableType.Paper)
                    return null;
                SetTileWithLetter((LetterController)interactable);
            }

            return null;
        }

        private void SetPaper()
        {
            ObjectOnDesk = InteractableType.Paper;
            Paper = PhotonNetwork.Instantiate(PaperPrefab.name, transform.position + new Vector3(0,2,0), Quaternion.identity);
        }

        private void SetTileWithLetter(LetterController letter)
        {
            ObjectOnDesk = InteractableType.TileWithLetter;
            PhotonNetwork.Destroy(Paper.gameObject);
            TileWithLetter = PhotonNetwork.InstantiateRoomObject(TileWithLetterPrefab.name, transform.position + new Vector3(0,2,0), Quaternion.identity).GetComponent<TileWithLetterController>();
            TileWithLetter.Init(letter.Letra);
        }

        private Interactable GetTileWithLetter()
        {
            ObjectOnDesk = InteractableType.Unknown;
            var tileWithLetter = PhotonNetwork.InstantiateRoomObject(TileWithLetterPrefab.name, Vector3.one, Quaternion.identity);
            tileWithLetter.GetComponent<TileWithLetterController>().Init(TileWithLetter.Letter.text);
            PhotonNetwork.Destroy(TileWithLetter.gameObject);
            return tileWithLetter.GetComponent<Interactable>();
        }
    }
}
