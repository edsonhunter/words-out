using System.Collections.Generic;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;

namespace Assets.GameJam_grupo_03.Scripts.GameLoop
{
    public class RelatorioPartida
    {
        public Dictionary<Lado, int> Scores { get; set; }
        public Dictionary<Lado, List<string>> Palavras { get; set; }
        public Motivo Motivo { get; set; }

        public RelatorioPartida(Dictionary<Lado, int> scores, Dictionary<Lado, List<string>> palavras, bool vitoria)
        {
            Scores = scores;
            Palavras = palavras;
            Motivo = vitoria ? Motivo.Vitoria : Motivo.Tempo;
        }
    }

    public enum Motivo
    {
        Tempo = 0,
        Vitoria = 1
    }
}