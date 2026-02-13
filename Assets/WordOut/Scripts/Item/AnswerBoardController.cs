using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class AnswerBoardController : Interactable
    {
        public override InteractableType Type => InteractableType.AnswerBoard;

        [SerializeField]
        private TileWithLetterController _tileWithLetter = null;
        private TileWithLetterController TileWithLetter => _tileWithLetter;

        [SerializeField]
        private GameObject _tileWithLetterPrefab = null;
        private GameObject TileWithLetterPrefab => _tileWithLetterPrefab;

        private Action OnTilePlaced;

        private bool HasTileWithLetter => TileWithLetter.gameObject.activeSelf;

        protected override void OnInteract()
        {

        }

        public bool PlaceTileWithLetter(TileWithLetterController letter)
        {
            if (letter == null)
                return false;
            if (HasTileWithLetter)
                return false;

            TileWithLetter.gameObject.SetActive(true);
            TileWithLetter.Init(letter.Letter.text);
            OnTilePlaced?.Invoke();
            return true;
        }

        public void SubscribeOntilePlaced(Action action)
        {
            OnTilePlaced = action;
        }

        public string GetLetter()
        {
            if (!HasTileWithLetter)
                return null;
            return TileWithLetter.Letter.text;
        }

        public void Clear()
        {
            TileWithLetter.gameObject.SetActive(false);
        }
    }
}