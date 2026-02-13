using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.GameJam_grupo_03.Scripts.Scenes
{
    public class Launcher : MonoBehaviourPunCallbacks
    {
        private const string Version = "1";
        private bool IsConnecting { get; set; }

        [SerializeField]
        private byte _maxPlayersPerRoom = 4;
        private byte MaxPlayersPerRoom => _maxPlayersPerRoom;

        [SerializeField]
        private RectTransform _controlPanel = null;
        private RectTransform ControlPanel => _controlPanel;

        [SerializeField]
        private TextMeshProUGUI _progress = null;
        private TextMeshProUGUI Progress => _progress;
        
        [SerializeField]
        private Button _playButton = null;
        private Button PlayButton => _playButton;

        private void Awake()
        {
            PhotonNetwork.AutomaticallySyncScene = true;
        }

        private void Start()
        {
            PlayButton.onClick.AddListener(Connect);
            Progress.gameObject.SetActive(false);
            ControlPanel.gameObject.SetActive(true);
        }

        private void Connect()
        {
            
            Progress.gameObject.SetActive(true);
            ControlPanel.gameObject.SetActive(false);
            
            if (PhotonNetwork.IsConnected)
            {
                PhotonNetwork.JoinRandomRoom();
            }
            else
            {
                IsConnecting = PhotonNetwork.ConnectUsingSettings();
                PhotonNetwork.GameVersion = Version;
            }
        }

        #region Callbacks

        public override void OnConnectedToMaster()
        {
            Debug.Log("OnConnectedToMaster called by PUN");

            if (IsConnecting)
            {
                PhotonNetwork.JoinRandomRoom();
                IsConnecting = false;
            }
        }

        public override void OnJoinedRoom()
        {
            Debug.Log("OnJoinedRoom called by PUN. This client is in a room.");

            if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
            {
                PhotonNetwork.LoadLevel("PrototypeScene");
            }
        }

        public override void OnJoinRandomFailed(short returnCode, string msg)
        {
            Debug.Log($"OnJoinRandomFailed called by PUN. No Random room available. Code: {returnCode} - {msg}");
            PhotonNetwork.CreateRoom("Room01", new RoomOptions {MaxPlayers = MaxPlayersPerRoom});
        }

        public override void OnDisconnected(DisconnectCause cause)
        {
            Debug.Log($"OnDisconnected was called by PUN with reason {cause}");
            Progress.gameObject.SetActive(false);
            ControlPanel.gameObject.SetActive(true);
            IsConnecting = false;
        }

        #endregion
    }    
}

