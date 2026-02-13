namespace Assets.GameJam_grupo_03.Scripts.GameLoop.Interface
{
    public interface IGameLoopState
    {
        void Update(GameLoopController controller);
        void OnStart(GameLoopController controller);
        void OnEnd(GameLoopController controller);
    }
}