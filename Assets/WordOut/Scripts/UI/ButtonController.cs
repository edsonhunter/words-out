using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.GameJam_grupo_03.Scripts.UI
{
    public class ButtonController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public bool Pressed;

        private void Awake()
        {
            Pressed = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Pressed = false;
        }
    }
}