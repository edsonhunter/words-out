using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.GameJam_grupo_03.Scripts.Helper.Palavra;
using Assets.GameJam_grupo_03.Scripts.Item;
using Photon.Pun;
using UnityEngine;

namespace Assets.GameJam_grupo_03.Scripts
{
    public class LetraManager : MonoBehaviourPunCallbacks
    {
        public List<LetterController> letras;
        public GameObject pontoInicial;
        public GameObject pontoFinal;
        public DestruidorDeLetras destruidor;


        void Start()
        {
            if (PhotonNetwork.IsMasterClient)
            {
                StartCoroutine(SpawnaLetras());
            }
        }

        private IEnumerator SpawnaLetras()
        {
            while (true)
            {
                CriarLetraRandomica();
                yield return new WaitForSeconds(3);
            }
        }

        private void CriarLetraRandomica()
        {
            var letra = TemaHelper.GetRandomLetter();
            var letraNova = PhotonNetwork.InstantiateRoomObject("Letras/"+letras.First(x => string.Equals(x.Letra, letra, StringComparison.InvariantCultureIgnoreCase)).gameObject.name, pontoInicial.transform.position,
                Quaternion.identity).GetComponent<LetterController>();
            
            destruidor.AdicionarDestrutivel(letraNova.gameObject);

            letraNova.LetterNavigation.GoToDestino(pontoFinal.transform.position);
        }
    }
}