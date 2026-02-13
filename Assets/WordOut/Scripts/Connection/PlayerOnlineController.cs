using Photon.Pun;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.Player
{
    [RequireComponent(typeof(PhotonView))]
    [RequireComponent(typeof(PhotonTransformView))]
    public class PlayerOnlineController : MonoBehaviourPunCallbacks, IPunObservable
    {
        public bool CurrentPlayer => photonView.IsMine;
        public PlayerData PlayerData { get; private set; }
        
        public void ConfigurePlayer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Debug.LogError("Player Name invalid");
                return;
            }

            PhotonNetwork.NickName = name;
        }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(PlayerData);
            }
            else
            {
                PlayerData = (PlayerData) stream.ReceiveNext();
            }
        }
    }
}