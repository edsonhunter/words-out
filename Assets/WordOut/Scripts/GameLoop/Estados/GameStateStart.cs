using System;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts.GameLoop.Estados
{
    public class GameStateStart : GameLoopState
    {
        public override void Update(GameLoopController controller)
        {
            if (PhotonNetwork.CurrentRoom != null)
            {
                controller.SetState(GameLoopStatus.Playing);
                if (PhotonNetwork.CountOfPlayers == PhotonNetwork.CurrentRoom.MaxPlayers)
                {
                }
            }
        }

        public override void OnStart(GameLoopController controller)
        {
            Debug.Log("Começando a carregar a partida");
            controller.SorteiaTemas();
        }
    }
}