namespace Assets.GameJam_grupo_03.Scripts.GameLoop.Interface
{
    public interface IGameLoopController
    {
        void TerminarCurrentTema(); // chamar TemaHudController
        void AtualizaPontuacao(Lado lado, string palavra, int pontosAAdicionar); // chamar ScoreHudController
        string GetCurrentTema();
    }
}