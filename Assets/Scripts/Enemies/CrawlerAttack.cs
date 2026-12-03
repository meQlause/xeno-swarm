namespace ALS.Enemies
{
    public class CrawlerAttack
    {
        private readonly float _windUpSeconds;
        private readonly float _cooldownSeconds;
        private float _timer;

        public CrawlerAttack(float windUpSeconds, float cooldownSeconds)
        {
            _windUpSeconds = windUpSeconds;
            _cooldownSeconds = cooldownSeconds;
        }

        public AttackPhase Phase { get; private set; }

        public void Reset()
        {
            Phase = AttackPhase.Chase;
            _timer = 0f;
        }

        public AttackPhase Tick(float deltaTime, bool isInRange)
        {
            _timer += deltaTime;
            switch (Phase)
            {
                case AttackPhase.Chase when isInRange:
                    Enter(AttackPhase.WindUp);
                    break;
                case AttackPhase.WindUp when _timer >= _windUpSeconds:
                    Enter(isInRange ? AttackPhase.Strike : AttackPhase.Chase);
                    break;
                case AttackPhase.Strike:
                    Enter(AttackPhase.Cooldown);
                    break;
                case AttackPhase.Cooldown when _timer >= _cooldownSeconds:
                    Enter(AttackPhase.Chase);
                    break;
            }

            return Phase;
        }

        private void Enter(AttackPhase phase)
        {
            Phase = phase;
            _timer = 0f;
        }
    }
}
