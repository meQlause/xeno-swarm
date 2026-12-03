namespace ALS.Audio
{
    public class VoiceBudget
    {
        public const int DefaultGlobalCap = 24;

        private readonly SoundRules[] _rules;
        private readonly float[] _lastStart;
        private readonly float[] _voiceEnds;
        private readonly int[] _voiceSounds;

        public VoiceBudget(SoundRules[] rules, int globalCap)
        {
            _rules = rules;
            _lastStart = new float[rules.Length];
            _voiceEnds = new float[globalCap];
            _voiceSounds = new int[globalCap];
            for (var index = 0; index < _lastStart.Length; index++)
            {
                _lastStart[index] = float.NegativeInfinity;
            }
        }

        public VoiceDecision TryAcquire(int soundId, float now, float duration)
        {
            var rules = _rules[soundId];
            if (now - _lastStart[soundId] < rules.Cooldown)
            {
                return VoiceDecision.BlockedByCooldown;
            }

            var freeSlot = -1;
            var soundVoices = 0;
            for (var index = 0; index < _voiceEnds.Length; index++)
            {
                if (_voiceEnds[index] <= now)
                {
                    freeSlot = index;
                }
                else if (_voiceSounds[index] == soundId)
                {
                    soundVoices++;
                }
            }

            if (freeSlot < 0 || soundVoices >= rules.MaxVoices)
            {
                return VoiceDecision.BlockedByCap;
            }

            _voiceEnds[freeSlot] = now + duration;
            _voiceSounds[freeSlot] = soundId;
            _lastStart[soundId] = now;
            return VoiceDecision.Allowed;
        }
    }
}
