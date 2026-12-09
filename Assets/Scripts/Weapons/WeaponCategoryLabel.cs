namespace ALS.Weapons
{
    public static class WeaponCategoryLabel
    {
        public static string Format(WeaponCategory category)
        {
            return category switch
            {
                WeaponCategory.Sidearm => "SIDEARM",
                WeaponCategory.Automatic => "AUTOMATIC",
                WeaponCategory.CloseQuarters => "CLOSE QUARTERS",
                WeaponCategory.Precision => "PRECISION",
                WeaponCategory.Explosive => "EXPLOSIVE",
                WeaponCategory.Exotic => "EXOTIC",
                _ => "SIDEARM",
            };
        }
    }
}
