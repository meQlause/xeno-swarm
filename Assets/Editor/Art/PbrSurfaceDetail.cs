namespace ALS.Editor.Art
{
    internal readonly struct PbrSurfaceDetail
    {
        public PbrSurfaceDetail(string albedoName, string occlusionName, float occlusionStrength)
        {
            AlbedoName = albedoName;
            OcclusionName = occlusionName;
            OcclusionStrength = occlusionStrength;
        }

        public string AlbedoName { get; }
        public string OcclusionName { get; }
        public float OcclusionStrength { get; }
    }
}
