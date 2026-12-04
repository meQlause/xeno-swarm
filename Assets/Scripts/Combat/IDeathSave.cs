namespace ALS.Combat
{
    public interface IDeathSave
    {
        bool TryRescue(int maxHealth, out int health);
    }
}
