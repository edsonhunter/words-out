using Photon.Pun;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Player
{
    public class PlayerAnimatorController : MonoBehaviourPun
    {
        private float Horizontal { get; set; }
        private float Vertical { get; set; }

        [SerializeField]
        private float _movementSpeed = 0.5f;
        private float MovementSpeed => _movementSpeed;
        
        [SerializeField]
        private Rigidbody rigidBody = null;
        private Rigidbody RigidBody => rigidBody;
        
        private void Update()
        {
            if (!photonView.IsMine && PhotonNetwork.IsConnected)
            {
                return;
            }
            
            Horizontal = Input.GetAxis("Horizontal");
            Vertical = Input.GetAxis("Vertical");

            if (Vertical < 0)
            {
                Vertical = 0;
            }
        }

        private void FixedUpdate()
        {
            Quaternion rot = RigidBody.rotation * Quaternion.Euler(0f, Horizontal * 5f, 0);
            RigidBody.rotation = rot;

            Vector3 force = transform.position + rot * Vector3.forward * (Vertical * MovementSpeed);
            RigidBody.position = force;
        }
    }
}