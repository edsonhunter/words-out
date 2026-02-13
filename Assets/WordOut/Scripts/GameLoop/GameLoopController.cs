using System;
using System.Collections.Generic;
using System.Linq;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Estados;
using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.GameJam_grupo_03.Scripts.GameLoop
{
    public class GameLoopController : MonoBehaviour, IGameLoopController
    {
        [SerializeField]
        private ClockController _clock = null;
        private ClockController Clock => _clock;

        [SerializeField]
        private ThemeController _theme = null;
        private ThemeController Theme => _theme;

        [SerializeField]
        private ScoreController _score = null;
        private ScoreController Score => _score;

        private GameLoopState CurrentState { get; set; }
        private Dictionary<GameLoopStatus, GameLoopState> _possibleStates;
        private Queue<string> _temas { get; set; }

        private Dictionary<Lado, int> scores;
        private Dictionary<Lado, List<string>> palavras;
        private bool vitoria;

        void Awake()
        {
            _possibleStates = new Dictionary<GameLoopStatus, GameLoopState>
            {
                {GameLoopStatus.Start, new GameStateStart()},
                {GameLoopStatus.Playing, new GameStatePlaying()},
                {GameLoopStatus.Report, new GameStateReport()},
            };
        }

        void Start()
        {
            LoadVar();
            SetState(GameLoopStatus.Start);
        }

        private void LoadVar()
        {
            scores = new Dictionary<Lado, int>
            {
                { Lado.Azul, 0 },
                { Lado.Vermelho, 0 }
            };
            palavras = new Dictionary<Lado, List<string>>
            {
                { Lado.Azul, new List<string>() },
                { Lado.Vermelho, new List<string>() },
            };
            vitoria = false;
        }

        public RelatorioPartida GetRelatorio()
        {
            return new RelatorioPartida(scores, palavras, vitoria);
        }

        void Update()
        {
            CurrentState?.Update(this);
        }

        public void SorteiaTemas()
        {
            var temas = TemaHelper.ListRandomNCategorias();
            _temas = new Queue<string>(temas);
        }

        public void SetState(GameLoopStatus status)
        {
            if (!_possibleStates.ContainsKey(status))
                throw new Exception($"Não existe este estado cadastrado [{status:G}]...");
            CurrentState?.OnEnd(this);
            CurrentState = _possibleStates[status];
            CurrentState?.OnStart(this);
        }

        public void TerminarCurrentTema()
        {
            SceneManager.LoadScene("GameOver");
            // if (_temas.Any())
            //     _temas.Dequeue();
            // else
            // {
            //     vitoria = true;
            //     SetState(GameLoopStatus.Report);
            // }
        }

        public void AtualizaPontuacao(Lado lado, string palavra, int pontosAAdicionar)
        {
            scores[lado] += pontosAAdicionar;
            palavras[lado].Add(palavra);

            if (lado == Lado.Azul)
                Score.UpdateBlueScore(scores[lado]);
            else if (lado == Lado.Vermelho)
                Score.UpdateRedScore(scores[lado]);
        }

        public string GetCurrentTema()
        {
            return _temas.First();
        }

        public void StartTimer(double tempoDePartida)
        {
            Debug.Log("caue - START TIMER");
            var tempo = TimeSpan.FromTicks((long)tempoDePartida);
            Clock.Init(tempo);
        }

        public void StartTheme()
        {
            var theme = GetCurrentTema();
            Theme.SetText(theme);
            Theme.Show();
        }
    }
}
