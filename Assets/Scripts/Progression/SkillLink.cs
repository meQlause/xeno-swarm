namespace ALS.Progression
{
    public readonly struct SkillLink
    {
        public SkillLink(string first, string second)
        {
            First = first;
            Second = second;
        }

        public string First { get; }

        public string Second { get; }
    }
}
