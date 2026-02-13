using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Assets.GameJam_grupo_03.Scripts.Item
{
    public class AnswerBoardsManager : MonoBehaviour
    {
        [SerializeField]
        private List<AnswerBoardController> _answerBoards = null;
        private List<AnswerBoardController> AnswerBoards => _answerBoards;

        public string FormedWord;

        private void Start()
        {
            AnswerBoards.ForEach(x => x.SubscribeOntilePlaced(NewTilePlaced));
            Clear();
        }

        public void NewTilePlaced()
        {
            Debug.Log("New TilePlaced");
            FormedWord = string.Empty;
            foreach (var answerBoard in AnswerBoards)
            {
                var letter = answerBoard.GetLetter();
                if (letter != null)
                    FormedWord += letter;
            }
        }

        public void Clear()
        {
            AnswerBoards.ForEach(x => x.Clear());
        }
    }
}