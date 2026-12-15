namespace ALS.Net
{
    public class ConnectAttempt
    {
        private readonly float _timeoutSeconds;
        private float _elapsed;

        public ConnectAttempt(float timeoutSeconds)
        {
            _timeoutSeconds = timeoutSeconds;
        }

        public ConnectPhase Phase { get; private set; } = ConnectPhase.Connecting;

        public void Tick(float deltaSeconds)
        {
            if (Phase != ConnectPhase.Connecting)
            {
                return;
            }

            _elapsed += deltaSeconds;
            if (_elapsed >= _timeoutSeconds)
            {
                Phase = ConnectPhase.Failed;
            }
        }

        public void MarkConnected()
        {
            if (Phase == ConnectPhase.Connecting)
            {
                Phase = ConnectPhase.Connected;
            }
        }

        public void MarkLost()
        {
            if (Phase == ConnectPhase.Connecting)
            {
                Phase = ConnectPhase.Failed;
            }
            else if (Phase == ConnectPhase.Connected)
            {
                Phase = ConnectPhase.Lost;
            }
        }
    }
}
