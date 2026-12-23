namespace ALS.Enemies
{
    internal sealed class SwarmBehaviour : AlienBehaviour
    {
        internal override void Reset() => TakeAlarm();

        internal override AlienIntent Think(AlienSense sense) => AlienIntent.Attack;
    }
}
