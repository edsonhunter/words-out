using System;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;
using Photon.Pun;
using Photon.Pun.UtilityScripts;

namespace Assets.GameJam_grupo_03.Scripts.GameLoop.Estados
{
    public class GameStatePlaying : GameLoopState
    {
        private double tempoQueComecou;
        private double tempoDePartida = TimeSpan.FromMinutes(3).Ticks;

        public override void Update(GameLoopController controller)
        {
            if (PhotonNetwork.Time > tempoQueComecou + tempoDePartida)
            {
                controller.SetState(GameLoopStatus.Report);
            }
        }

        public override void OnStart(GameLoopController controller)
        {
            tempoQueComecou = PhotonNetwork.Time;
            controller.StartTimer(tempoDePartida);
            controller.StartTheme();
            // 3 2 1... VALENDO!!!
        }
    }
}