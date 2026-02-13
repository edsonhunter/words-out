using Assets.GameJam_grupo_03.Scripts.GameLoop.Interface;

namespace Assets.GameJam_grupo_03.Scripts.GameLoop
{
    public abstract class GameLoopState : IGameLoopState
    {
        public abstract void Update(GameLoopController controller);
        public virtual void OnStart(GameLoopController controller)
        {

        }

        public virtual void OnEnd(GameLoopController controller)
        {

        }
    }
}