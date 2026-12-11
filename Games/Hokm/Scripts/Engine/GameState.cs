namespace Hokm
{
    public class GameState
    {
        public GamePhase Phase = GamePhase.Idle;
        public bool IsRunning;
        public bool IsPaused;
        public bool IsWaitingForHumanInput;

        public void Reset()
        {
            Phase = GamePhase.Idle;
            IsRunning = false;
            IsPaused = false;
            IsWaitingForHumanInput = false;
        }
    }
}