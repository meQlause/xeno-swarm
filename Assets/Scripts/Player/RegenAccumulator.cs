namespace ALS.Player
{
    public class RegenAccumulator
    {
        private float _stored;

        public int Step(float deltaTime, float perSecond)
        {
            _stored += deltaTime * perSecond;
            var whole = (int)_stored;
            _stored -= whole;
            return whole;
        }
    }
}
