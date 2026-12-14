namespace ALS.Editor.Art
{
    internal readonly struct PbrSurfacePreset
    {
        public PbrSurfacePreset(string textureName, float bumpScale, float metallic, float smoothness)
        {
            TextureName = textureName;
            BumpScale = bumpScale;
            Metallic = metallic;
            Smoothness = smoothness;
            AlbedoName = string.Empty;
            OcclusionName = string.Empty;
            OcclusionStrength = 1f;
            TileMeters = 1f;
        }

        private PbrSurfacePreset(PbrSurfacePreset source, PbrSurfaceDetail detail, float tileMeters)
        {
            TextureName = source.TextureName;
            BumpScale = source.BumpScale;
            Metallic = source.Metallic;
            Smoothness = source.Smoothness;
            AlbedoName = detail.AlbedoName;
            OcclusionName = detail.OcclusionName;
            OcclusionStrength = detail.OcclusionStrength;
            TileMeters = tileMeters;
        }

        public string TextureName { get; }
        public float BumpScale { get; }
        public float Metallic { get; }
        public float Smoothness { get; }
        public string AlbedoName { get; }
        public string OcclusionName { get; }
        public float OcclusionStrength { get; }
        public float TileMeters { get; }

        public PbrSurfacePreset WithDetail(string albedoName, string occlusionName, float occlusionStrength) =>
            new PbrSurfacePreset(this, new PbrSurfaceDetail(albedoName, occlusionName, occlusionStrength), TileMeters);

        public PbrSurfacePreset WithTileMeters(float tileMeters) =>
            new PbrSurfacePreset(this, new PbrSurfaceDetail(AlbedoName, OcclusionName, OcclusionStrength), tileMeters);
    }
}
