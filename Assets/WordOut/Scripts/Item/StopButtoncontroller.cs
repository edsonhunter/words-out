using System.Collections;
using System.Collections.Generic;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra;
using UnityEngine;
using Assets.GameJam_grupo_03.Scripts.GameLoop;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;

namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class StopButtoncontroller : Interactable
    {
        [SerializeField]
        private AnswerBoardsManager _blueBoard = null;
        private AnswerBoardsManager BlueBoard => _blueBoard;

        [SerializeField]
        private AnswerBoardsManager _redBoard = null;
        private AnswerBoardsManager RedBoard => _redBoard;

        [SerializeField]
        private GameLoopController _gameLoop = null;
        private GameLoopController GameLoop => _gameLoop;

        private int WordScore { get; set; }
        private float StopScoreMultiplier { get; set; }

        private void Start()
        {
            WordScore = 100;
            StopScoreMultiplier = WordScore * 1.5f;
        }
        public override InteractableType Type => InteractableType.StopButton;

        protected override void OnInteract()
        {
            var currentTheme = GameLoop.GetCurrentTema();

            var blueScoreToAdd = CalculateScore(currentTheme, BlueBoard.FormedWord, false);
            var redScoreToAdd = CalculateScore(currentTheme, RedBoard.FormedWord, false);

            GameLoop.AtualizaPontuacao(Lado.Azul, BlueBoard.FormedWord, blueScoreToAdd);
            GameLoop.AtualizaPontuacao(Lado.Vermelho, RedBoard.FormedWord, redScoreToAdd);

            //se a minha palavra for correta:
            RedBoard.Clear();
            BlueBoard.Clear();

            GameLoop.TerminarCurrentTema();

            //caue
            //se nao estiver correta
            //BoardDoMeuTime.Clear();
        }

        private int CalculateScore(string theme, string word, bool pressedStop)
        {
            var score = 0;
            var validAnswer = TemaHelper.ValidarResposta(theme, word);

            if (validAnswer)
            {
                score += WordScore;
                WinningWord.SetWord(word);
            }
            if (pressedStop)
                score += (int)(score * StopScoreMultiplier);

            return score;
        }
    }
}
