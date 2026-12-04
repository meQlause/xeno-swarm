namespace ALS.UI
{
    public readonly struct SkillLinkData
    {
        public SkillLinkData(int firstIndex, int secondIndex)
        {
            FirstIndex = firstIndex;
            SecondIndex = secondIndex;
        }

        public int FirstIndex { get; }

        public int SecondIndex { get; }
    }
}
