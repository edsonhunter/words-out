using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Assets.GameJam_grupo_03.Scripts.UI;
using Assets.GameJam_grupo_03.Scripts.Item;
using Photon.Pun;

namespace Assets.GameJam_grupo_03.Scripts.Player
{
    public class PlayerController : MonoBehaviourPun
    {
        [SerializeField]
        private Rigidbody _rgdBody = null;
        private Rigidbody RgdBody => _rgdBody;

        [SerializeField]
        private float _speed = 3;
        private float Speed => _speed;

        [SerializeField]
        private float _rotationSpeed = 3;
        private float RotationSpeed => _rotationSpeed;

        [SerializeField]
        private Collider _contactArea = null;
        private Collider ContactArea => _contactArea;

        [SerializeField]
        private Transform _hand = null;
        public Transform Hand => _hand;

        [SerializeField]
        private Transform _placeObjectPosition = null;
        private Transform PlaceObjectPosition => _placeObjectPosition;

        [SerializeField]
        private PlayerOnlineController _playerOnlineController = null;
        private PlayerOnlineController PlayerOnlineController => _playerOnlineController;

        private Vector2 Direction { get; set; }

        public Interactable ItemHeld { get; private set; }

        private bool InputEnabled { get; set; }

        private void Start()
        {
            InputEnabled = true;
            JoystickController.Instance.InteractButton.onClick.AddListener(Interact);
        }

        private void Update()
        {
            transform.position = new Vector3(transform.position.x, 0.3f, transform.position.z);
            if (!PlayerOnlineController.CurrentPlayer)
            {
                return;
            }

            //read input
            Direction = JoystickController.Instance.Direction();
        }

        private void FixedUpdate()
        {
            if (!PlayerOnlineController.CurrentPlayer)
            {
                return;
            }
            //do the action  
            if (InputEnabled)
                Move();
        }

        private void Move()
        {
            if (Direction == Vector2.zero)
            {
                RgdBody.constraints = RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
                RgdBody.velocity = Vector3.zero;
                return;
            }
            RgdBody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezePositionY;
            var dir = Direction.normalized;
            var targetAngle = Mathf.Atan2(dir.x, dir.y);
            gameObject.transform.LookAt(new Vector3(transform.position.x + Direction.x, transform.position.y, transform.position.z + Direction.y));

            RgdBody.velocity = new Vector3(Direction.x, 0, Direction.y) * Speed;
        }

        public void Interact()
        {
            if (!PlayerOnlineController.CurrentPlayer)
            {
                return;
            }

            var interactable = GetInteractablesOnRange().FirstOrDefault();

            if (interactable == null)
            {
                if (ItemHeld != null)
                    PlayerOnlineController.photonView.RPC("ThrowItem", RpcTarget.All);
                return;
            }

            switch (interactable.Type)
            {
                case InteractableType.Unknown:
                    throw new InvalidOperationException("Uknown interactable type");
                case InteractableType.Letter:
                    PlayerOnlineController.photonView.RPC("PickItem", RpcTarget.All, interactable.photonView.ViewID);
                    break;
                case InteractableType.PaperBox:
                    StartCoroutine(InteractWithPaperBox((PaperBoxController)interactable));
                    break;
                case InteractableType.Desk:
                    InteractWithDesk((DeskController)interactable);
                    break;
                case InteractableType.AnswerBoard:
                    InteractWithAnswerBoard((AnswerBoardController)interactable);
                    break;
                case InteractableType.TileWithLetter:
                    InteractWithTileWithLetter((TileWithLetterController)interactable);
                    break;
                case InteractableType.StopButton:
                    InteractWithStopButton((StopButtoncontroller)interactable);
                    break;
                default:
                    break;
            }

            interactable.Interact();
            return;
        }

        private IEnumerator InteractWithPaperBox(PaperBoxController letterBox)
        {
            Debug.Log("caue - interact with paper box");
            if (letterBox.Occupied)
                yield return null;
            if (ItemHeld != null)
                yield return null;

            Debug.Log("caue - will interact");
            InputEnabled = false;

            yield return new WaitForSeconds(3);

            var paperCollected = letterBox.UsePaperBox();
            if (paperCollected == null)
                yield return null;

            PlayerOnlineController.photonView.RPC("PickItem", RpcTarget.All, paperCollected.photonView.ViewID);

            InputEnabled = true;
            letterBox.Release();
        }

        private void InteractWithDesk(DeskController desk)
        {
            var item = desk.Interact(ItemHeld);
            DestroyItemHeld();

            if (item != null)
                PlayerOnlineController.photonView.RPC("PickItem", RpcTarget.All, item.photonView.ViewID);
        }

        private void InteractWithAnswerBoard(AnswerBoardController answerBoard)
        {
            if (ItemHeld == null)
                return;
            if (ItemHeld.Type != InteractableType.TileWithLetter)
                return;

            var couldPlace = answerBoard.PlaceTileWithLetter((TileWithLetterController)ItemHeld);
            if (couldPlace)
                DestroyItemHeld();
        }

        private void InteractWithTileWithLetter(TileWithLetterController tileWithLetter)
        {
            PlayerOnlineController.photonView.RPC("PickItem", RpcTarget.All, tileWithLetter.photonView.ViewID);
        }

        private void InteractWithStopButton(StopButtoncontroller stopButton)
        {
            if (ItemHeld != null)
                return;
            stopButton.Interact();
        }


        private void DestroyItemHeld()
        {
            if (!photonView.IsMine)
            {
                return;
            }
            
            if (ItemHeld == null)
                return;
            
            PhotonNetwork.Destroy(ItemHeld.gameObject);
            ItemHeld = null;
        }

        private List<Interactable> GetInteractablesOnRange()
        {
            var results = Physics.OverlapBox(ContactArea.transform.position, ContactArea.bounds.size, Quaternion.identity);
            var interactableList = new List<Interactable>();
            results.ToList().ForEach(x =>
            {
                var interactable = x.GetComponent<Interactable>();
                if (interactable != null)
                    interactableList.Add(interactable);
            });
            return interactableList;
        }

        [PunRPC]
        public void PickItem(int photonViewId)
        {
            var item = PhotonNetwork.GetPhotonView(photonViewId).GetComponent<Interactable>();
            if (item is LetterController letter)
            {
                letter.LetterNavigation.OnGet();
            }
            item.gameObject.transform.position = Hand.position + new Vector3(0, Interactable.Size / 2, 0);
            item.gameObject.transform.parent = Hand;
            ItemHeld = item;
            ItemHeld.PhotonView.RequestOwnership();

        }

        [PunRPC]
        private void ThrowItem()
        {
            Debug.Log("ThrowItem");
            ItemHeld.transform.parent = null;
            ItemHeld.transform.DOMove(
                new Vector3
                (
                    PlaceObjectPosition.position.x,
                    PlaceObjectPosition.position.y + Interactable.Size / 2,
                    PlaceObjectPosition.position.z
                ), 0.5f).OnComplete(() =>
                {
                    ItemHeld = null;
                });

            if (ItemHeld is LetterController letter)
            {
                letter.LetterNavigation.OnRelease();
            }
            var playerloop = UnityEngine.LowLevel.PlayerLoop.GetDefaultPlayerLoop();
        }
    }
}
