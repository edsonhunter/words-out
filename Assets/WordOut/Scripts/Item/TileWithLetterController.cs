using TMPro;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class TileWithLetterController : Interactable
    {
        [SerializeField]
        private TextMeshPro _letter = null;
        public TextMeshPro Letter => _letter;

        public override InteractableType Type => InteractableType.TileWithLetter;

        protected override void OnInteract()
        {

        }

        public void Init(string letter)
        {
            Letter.text = letter.ToUpper();
        }
    }
}
