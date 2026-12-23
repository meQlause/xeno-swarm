namespace ALS.Combat
{
    public interface IDamageGuard
    {
        DamageInfo Filter(DamageInfo info);
    }
}
