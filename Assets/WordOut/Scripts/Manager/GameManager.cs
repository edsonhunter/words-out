using System;
using Assets.GameJam_grupo_03.Scripts.Player;
using Newtonsoft.Json.Converters;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.GameJam_grupo_03.Scripts.Manager
{
    public class GameManager : MonoBehaviourPunCallbacks
    {
        [SerializeField]
        private GameObject _playerPrefab = null;
        private GameObject PlayerPrefab => _playerPrefab;
        
        [SerializeField]
        private Button _buttonLeave = null;
        private Button ButtonLeave => _buttonLeave;

        PlayerController PlayerController { get; set; }

        private void Start()
        {
            if (!PhotonNetwork.IsConnected)
            {
                SceneManager.LoadScene("Lobby");
                return;
            }
            
            if (PlayerController == null)
            {
                PlayerController = PhotonNetwork.Instantiate(PlayerPrefab.name, new Vector3(PhotonNetwork.CountOfPlayers, 1f, 0f), Quaternion.identity).GetComponent<PlayerController>();
            }
            
            ButtonLeave.onClick.AddListener(LeaveRoom);
        }
        
        private void LeaveRoom()
        {
            PhotonNetwork.LeaveRoom();
        }

        public override void OnLeftRoom()
        {
            SceneManager.LoadScene("Lobby");
        }
    }
}
