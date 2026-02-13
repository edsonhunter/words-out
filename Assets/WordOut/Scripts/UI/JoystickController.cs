using UnityEngine;
using UnityEngine.UI;

namespace Assets.GameJam_grupo_03.Scripts.UI
{
    public class JoystickController : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _outerCircle = null;
        private RectTransform OuterCircle => _outerCircle;

        [SerializeField]
        private RectTransform _innerCircle = null;
        private RectTransform InnerCircle => _innerCircle;

        [SerializeField]
        private ButtonController _joystickButton = null;
        private ButtonController JoystickButton => _joystickButton;

        [SerializeField]
        private Button _interactButton = null;
        public Button InteractButton => _interactButton;

        private Vector2 PointA { get; set; }
        private Vector2 PointB { get; set; }

        public static JoystickController Instance = null;

        private bool ReceivingInput { get; set; }

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            PointA = new Vector3(OuterCircle.position.x, OuterCircle.position.y, Camera.main.transform.position.z);
            ReceivingInput = false;
        }

        void Update()
        {
            if (Input.GetMouseButton(0))
            {
                if (!JoystickButton.Pressed)
                    return;

                var inputPos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.transform.position.z);
                ReceivingInput = true;
                PointB = inputPos;

                return;
            }
            else
                InnerCircle.anchoredPosition = Vector2.zero;
            ReceivingInput = false;
        }

        public Vector2 Direction()
        {
            if (!ReceivingInput)
                return Vector2.zero;

            var offset = ReceivingInput ? PointB - PointA : Vector2.zero;
            var direction = Vector2.ClampMagnitude(offset, 1.0f);

            InnerCircle.transform.position = new Vector2
            (
                Mathf.Clamp(PointA.x + offset.x, PointA.x - OuterCircle.rect.width / 2, PointA.x + OuterCircle.rect.width / 2),
                Mathf.Clamp(PointA.y + offset.y, PointA.y - OuterCircle.rect.height / 2, PointA.y + OuterCircle.rect.height / 2)
            );

            return direction;
        }
    }
}