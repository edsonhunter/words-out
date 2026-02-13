using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.GameJam_grupo_03.Scripts.Player
{
    [RequireComponent(typeof(InputField))]
    public class PlayerNameInputField : MonoBehaviour
    {
        private const string PlayerNameKey = "PlayerName";

        [SerializeField]
        private InputField _inputField = null;
        private InputField InputField => _inputField;

        private void Start()
        {
            InputField.onValueChanged.AddListener(SetPlayerName);
            
            var defaultName = string.Empty;
            if (PlayerPrefs.HasKey(PlayerNameKey))
            {
                defaultName = PlayerPrefs.GetString(PlayerNameKey);
                InputField.text = defaultName;
            }

            PhotonNetwork.NickName = defaultName;
        }

        private void SetPlayerName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Debug.LogError("Player Name invalid");
                return;
            }

            PhotonNetwork.NickName = name;
            PlayerPrefs.SetString(PlayerNameKey, name);
        }
    }
}