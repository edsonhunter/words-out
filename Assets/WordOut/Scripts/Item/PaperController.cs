using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class PaperController : Interactable
    {
        public override InteractableType Type => InteractableType.Paper;

        protected override void OnInteract()
        {
        }
    }
}
