#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PS = UnityEngine.ParticleSystem;

// Regenerates all VFX materials + prefabs. Menu: Tools/VFX/Rebuild All
public static class VFXBuilder
{
    const string Tex = "Assets/VFX/Textures/", MatDir = "Assets/VFX/Materials/", PreDir = "Assets/VFX/Prefabs/";
    static readonly Color Cyan = new Color(0.12f, 0.9f, 1f), Green = new Color(0.3f, 1f, 0.12f), // saturated so HDR clamping keeps the hue
        Orange = new Color(1f, 0.4f, 0.05f), White = new Color(1f, 1f, 1f);

    static PS.MinMaxCurve R(float a, float b) { return new PS.MinMaxCurve(a, b); }

    static AnimationCurve Cv(params float[] xy)
    {
        var c = new AnimationCurve();
        for (int i = 0; i < xy.Length; i += 2) c.AddKey(xy[i], xy[i + 1]);
        for (int i = 0; i < c.length; i++) c.SmoothTangents(i, 0f);
        return c;
    }

    static Color Col(string n)
    {
        switch (n) { case "Magenta": return new Color(0.82f, 0.24f, 1f); case "Ember": return new Color(1f, 0.25f, 0.03f); case "Yellow": return new Color(1f, 0.8f, 0.05f); case "Black": return new Color(0.06f, 0.05f, 0.04f); case "Cyan": return Cyan; case "Green": return Green; case "Orange": return Orange; default: return White; }
    }

    // ---------- materials ----------
    static Material Mat(string tex, string color, bool add, float intensity)
    {
        string path = MatDir + (add ? "Add_" : "Alpha_") + tex + "_" + color + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, path); }
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + "VFX_" + tex + ".png");
        m.SetTexture("_BaseMap", t);
        var c = Col(color); c.r *= intensity; c.g *= intensity; c.b *= intensity; c.a = 1;
        m.SetColor("_BaseColor", c);
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", add ? 2 : 0);
        m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", add ? 1 : 10);
        m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", add ? 1 : 10);
        m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 0);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000; m.SetOverrideTag("RenderType", "Transparent");
        m.SetShaderPassEnabled("ShadowCaster", false);
        EditorUtility.SetDirty(m);
        return m;
    }
    static Material Add(string tex, string col, float i = 3f) { return Mat(tex, col, true, i); }
    static Material Alp(string tex, string col, float i = 1f) { return Mat(tex, col, false, i); }

    static Material Solid(string name, Color c)
    {
        string path = MatDir + "Solid_" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", c); m.SetFloat("_Surface", 0);
        m.SetShaderPassEnabled("ShadowCaster", false);
        EditorUtility.SetDirty(m); return m;
    }

    // ---------- particle helpers ----------
    static Transform Root(string name, float totalDuration, bool loop = false)
    {
        var go = new GameObject(name);
        var ps = go.AddComponent<PS>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.duration = totalDuration; m.loop = loop; m.playOnAwake = true;
        m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = 0.01f; m.maxParticles = 1;
        m.stopAction = loop ? ParticleSystemStopAction.None : ParticleSystemStopAction.Disable;
        var e = ps.emission; e.enabled = false;
        var s = ps.shape; s.enabled = false;
        go.GetComponent<ParticleSystemRenderer>().enabled = false;
        return go.transform;
    }

    static PS Sys(Transform parent, string name, Material mat, PS.MinMaxCurve life, PS.MinMaxCurve size, PS.MinMaxCurve speed,
        float delay = 0f, int max = 16, float dur = 0.5f)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false);
        var ps = go.AddComponent<PS>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var m = ps.main; m.duration = dur; m.loop = false; m.playOnAwake = true; m.startDelay = delay;
        m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = life; m.startSize = size; m.startSpeed = speed;
        m.maxParticles = max; m.stopAction = ParticleSystemStopAction.None;
        var e = ps.emission; e.rateOverTime = 0;
        var s = ps.shape; s.enabled = false;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        r.pivot = new Vector3(0, 0, 0.3f); // push quads toward camera so they do not clip into the ground plane
        return ps;
    }

    static PS Burst(this PS ps, float time, int min, int max = -1)
    {
        var e = ps.emission; int n = e.burstCount; var b = new PS.Burst(time, (short)min, (short)(max < 0 ? min : max));
        var arr = new PS.Burst[n + 1]; e.GetBursts(arr); arr[n] = b; e.SetBursts(arr); return ps;
    }
    static PS Sphere(this PS ps, float radius, bool shell = false)
    {
        var s = ps.shape; s.enabled = true; s.shapeType = ParticleSystemShapeType.Sphere; s.radius = radius; s.radiusThickness = shell ? 0f : 1f; return ps;
    }
    static PS Cone(this PS ps, float angle, float radius = 0.05f)
    {
        var s = ps.shape; s.enabled = true; s.shapeType = ParticleSystemShapeType.Cone; s.angle = angle; s.radius = radius; return ps;
    }
    static PS Circle(this PS ps, float radius, bool edge = false)
    {
        var s = ps.shape; s.enabled = true; s.shapeType = ParticleSystemShapeType.Circle; s.radius = radius; s.radiusThickness = edge ? 0f : 1f;
        s.rotation = new Vector3(-90, 0, 0); // emit in XZ plane, outward
        return ps;
    }
    static PS Up(this PS ps, float angle, float radius = 0.2f) // hemisphere-ish upward cone
    {
        var s = ps.shape; s.enabled = true; s.shapeType = ParticleSystemShapeType.Cone; s.angle = angle; s.radius = radius; s.rotation = new Vector3(-90, 0, 0); return ps;
    }
    static PS Tint(this PS ps, Color a) { var m = ps.main; m.startColor = a; return ps; }
    static PS Tint(this PS ps, Color a, Color b) { var m = ps.main; m.startColor = new PS.MinMaxGradient(a, b); return ps; }
    static PS Grav(this PS ps, float g) { var m = ps.main; m.gravityModifier = g; return ps; }
    static PS Rot(this PS ps, float deg) { var m = ps.main; m.startRotation = new PS.MinMaxCurve(-deg * Mathf.Deg2Rad, deg * Mathf.Deg2Rad); return ps; }
    static PS Spin(this PS ps, float deg) { var r = ps.rotationOverLifetime; r.enabled = true; r.z = new PS.MinMaxCurve(-deg * Mathf.Deg2Rad, deg * Mathf.Deg2Rad); return ps; }
    static PS Drag(this PS ps, float d) { var l = ps.limitVelocityOverLifetime; l.enabled = true; l.limit = 0f; l.dampen = 0f; l.drag = d; return ps; }
    static PS SizeCurve(this PS ps, AnimationCurve c) { var s = ps.sizeOverLifetime; s.enabled = true; s.size = new PS.MinMaxCurve(1f, c); return ps; }
    static PS Fade(this PS ps, float hold = 0f)
    {
        var c = ps.colorOverLifetime; c.enabled = true; var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                  new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, hold), new GradientAlphaKey(0, 1) });
        c.color = g; return ps;
    }
    static PS Horiz(this PS ps) { var r = ps.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.HorizontalBillboard; r.pivot = Vector3.zero; return ps; }
    static PS Stretch(this PS ps, float len = 2f, float vel = 0.05f)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.pivot = Vector3.zero; r.lengthScale = len; r.velocityScale = vel; return ps;
    }
    static PS Chunks(this PS ps)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.pivot = Vector3.zero;
        r.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var m = ps.main; m.startRotation3D = true;
        m.startRotationX = R(0, 6.28f); m.startRotationY = R(0, 6.28f); m.startRotationZ = R(0, 6.28f);
        var rl = ps.rotationOverLifetime; rl.enabled = true; rl.separateAxes = true;
        rl.x = R(-6, 6); rl.y = R(-6, 6); rl.z = R(-6, 6);
        return ps;
    }
    static PS Bounce(this PS ps, Transform parent, float bounce = 0.45f)
    {
        var plane = parent.Find("GroundPlane");
        if (plane == null) { var g = new GameObject("GroundPlane"); g.transform.SetParent(parent, false); plane = g.transform; }
        var c = ps.collision; c.enabled = true; c.type = ParticleSystemCollisionType.Planes; c.mode = ParticleSystemCollisionMode.Collision3D;
        c.SetPlane(0, plane); c.bounce = bounce; c.dampen = 0.25f; c.lifetimeLoss = 0.05f; c.radiusScale = 0.5f;
        c.quality = ParticleSystemCollisionQuality.Low; c.maxCollisionShapes = 1;
        return ps;
    }
    static PS Pos(this PS ps, float x, float y, float z) { ps.transform.localPosition = new Vector3(x, y, z); return ps; }
    static PS Trail(this PS ps, float rate, float life, float widthMul) { return ps; }

    static void Save(Transform root)
    {
        string path = PreDir + root.name + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(root.gameObject, path);
        Object.DestroyImmediate(root.gameObject);
    }

    // ---------- prefabs ----------
    [MenuItem("Tools/VFX/Rebuild All")]
    public static void BuildAll()
    {
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var f in new[] { "Droplet", "Glow", "GooSplat", "Ring", "Smoke", "Spark", "Star", "Shard", "Scorch" })
            {
                var path = Tex + "VFX_" + f + ".png";
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                if (ti != null) { ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.textureCompression = TextureImporterCompression.Compressed; ti.SaveAndReimport(); }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();

        MuzzleFlash(); PlasmaHit(); CrawlerDeath(); AcidHit(); BossStomp(); BossDeath(); XPOrb(); LevelUp(); PlasmaTrail();
        BarrelExplosion(); CrystalShatter(); BarricadeHit(); BarricadeBreak(); BurrowRumble(); ElectricSparks(); SmokeColumn();
        AssetDatabase.SaveAssets();
        Debug.Log("VFX rebuilt");
    }

    static PS BurstP(this PS ps, float time, int min, int max, float prob)
    {
        var e = ps.emission; int n = e.burstCount; var b = new PS.Burst(time, (short)min, (short)max); b.probability = prob;
        var arr = new PS.Burst[n + 1]; e.GetBursts(arr); arr[n] = b; e.SetBursts(arr); return ps;
    }
    static PS Loop(this PS ps, float rate, float dur = 1f) { var m = ps.main; m.loop = true; m.duration = dur; var e = ps.emission; e.rateOverTime = rate; return ps; }
    static PS Drift(this PS ps, float x, float y, float z) // all three axes constant: same mode
    { var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = x; v.y = y; v.z = z; return ps; }

    static readonly Color Dust = new Color(0.55f, 0.46f, 0.36f, 0.6f);

    static void BarrelExplosion()
    {
        var r = Root("VFX_BarrelExplosion", 4.2f);
        Sys(r, "CoreFlash", Add("Glow", "White", 3), R(0.12f, 0.15f), 5.5f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.9f, 0).SizeCurve(Cv(0, 0.4f, 0.25f, 1, 1, 0.3f)).Fade();
        Sys(r, "OrangeFlash", Add("Glow", "Ember", 1.3f), R(0.25f, 0.3f), 9f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.9f, 0).SizeCurve(Cv(0, 0.3f, 0.3f, 1, 1, 0.5f)).Fade();
        Sys(r, "Star", Add("Star", "White", 3), R(0.15f, 0.2f), 8f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.9f, 0).Rot(180).SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.1f)).Fade();
        Sys(r, "Fireball", Add("Smoke", "Ember", 2f), R(0.4f, 0.65f), R(5f, 8f), R(1, 4), 0, 16, 0.1f).Burst(0, 9, 12).Sphere(1.0f).Pos(0, 0.9f, 0).Rot(180).Spin(60)
            .SizeCurve(Cv(0, 0.3f, 0.35f, 1, 1, 0.8f)).Fade(0.15f);
        Sys(r, "FireCore", Add("Glow", "White", 1.6f), R(0.2f, 0.3f), R(2.5f, 3.5f), R(0, 2), 0, 8, 0.1f).Burst(0, 4, 5).Sphere(0.6f).Pos(0, 0.9f, 0).SizeCurve(Cv(0, 0.4f, 0.3f, 1, 1, 0)).Fade();
        Sys(r, "RingCore", Add("Ring", "White", 2.2f), 0.3f, 13f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.06f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.25f, 0.75f, 1, 1)).Fade(0.2f);
        Sys(r, "RingOrange", Add("Ring", "Ember", 1.6f), 0.45f, 22f, 0, 0.03f, 2, 0.1f).Burst(0, 1).Pos(0, 0.05f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.25f, 0.75f, 1, 1)).Fade(0.2f);
        Sys(r, "Embers", Add("Spark", "Ember", 2.5f), R(0.8f, 1.5f), R(0.3f, 0.55f), R(8, 18), 0, 40, 0.1f).Burst(0, 28, 34).Up(70, 0.5f).Pos(0, 0.5f, 0).Grav(2.2f).Bounce(r, 0.35f).Stretch(3f, 0.05f).Fade(0.5f);
        Sys(r, "EmberGlow", Add("Glow", "Ember", 2f), R(1.0f, 1.8f), R(0.15f, 0.3f), R(5, 14), 0, 30, 0.1f).Burst(0, 18, 22).Up(80, 0.5f).Pos(0, 0.5f, 0).Grav(1.6f).Bounce(r, 0.3f).SizeCurve(Cv(0, 1, 1, 0)).Fade(0.3f);
        Sys(r, "Debris", Solid("Rock", Color.white), R(0.9f, 1.3f), R(0.12f, 0.3f), R(8, 13), 0, 12, 0.1f).Burst(0, 6, 8).Up(60, 0.6f).Pos(0, 0.5f, 0).Grav(2.5f).Bounce(r, 0.4f).Chunks()
            .Tint(new Color(0.25f, 0.2f, 0.18f), new Color(0.1f, 0.09f, 0.09f)).SizeCurve(Cv(0, 1, 0.8f, 1, 1, 0));
        Sys(r, "Smoke", Alp("Smoke", "White", 1f), R(2.0f, 2.8f), R(5.5f, 8f), R(1f, 3), 0.28f, 12, 0.5f).Burst(0, 7, 9).Up(40, 0.8f).Pos(0, 0.8f, 0).Rot(180).Spin(20).Drag(0.8f)
            .Tint(new Color(0.1f, 0.09f, 0.09f, 0.85f), new Color(0.2f, 0.17f, 0.15f, 0.8f)).SizeCurve(Cv(0, 0.3f, 1, 1.4f)).Fade(0.15f);
        Sys(r, "DustRing", Alp("Smoke", "White", 1f), R(0.6f, 1.0f), R(3f, 5f), R(9, 15), 0, 16, 0.1f).Burst(0, 10, 14).Circle(0.8f, true).Pos(0, 0.4f, 0).Rot(180).Drag(1.8f)
            .Tint(new Color(0.55f, 0.46f, 0.36f, 0.55f)).SizeCurve(Cv(0, 0.4f, 1, 1.4f)).Fade(0.1f);
        Sys(r, "Scorch", Alp("Scorch", "Black", 1f), R(3.9f, 4.1f), 11f, 0, 0.03f, 2, 0.1f).Burst(0, 1).Pos(0, 0.025f, 0).Horiz().Rot(180)
            .SizeCurve(Cv(0, 0.3f, 0.1f, 1, 1, 1.05f)).Tint(new Color(1, 1, 1, 0.92f)).Fade(0.55f);
        Save(r);
    }

    static void CrystalShatter()
    {
        var r = Root("VFX_CrystalShatter", 0.6f);
        Sys(r, "Pop", Add("Glow", "Magenta", 3), R(0.18f, 0.22f), 6f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).SizeCurve(Cv(0, 0.3f, 0.3f, 1, 1, 0.2f)).Fade();
        Sys(r, "Flash", Add("Star", "White", 4), R(0.1f, 0.14f), 5f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).Rot(180).SizeCurve(Cv(0, 0.5f, 0.3f, 1, 1, 0.1f)).Fade();
        Sys(r, "Ring", Add("Ring", "Magenta", 3), 0.2f, 6f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.08f, 0).Horiz().SizeCurve(Cv(0, 0.1f, 0.4f, 0.8f, 1, 1)).Fade(0.2f);
        Sys(r, "Shards", Add("Shard", "Magenta", 2f), R(0.3f, 0.4f), R(0.7f, 1.3f), R(7, 16), 0, 30, 0.1f).Burst(0, 22, 26).Sphere(0.3f).Pos(0, 0.5f, 0).Grav(2f).Rot(180).Spin(500).SizeCurve(Cv(0, 1, 0.7f, 1, 1, 0)).Fade(0.5f);
        Sys(r, "ShardCores", Add("Shard", "White", 1.2f), R(0.25f, 0.35f), R(0.4f, 0.7f), R(6, 13), 0, 16, 0.1f).Burst(0, 10, 12).Sphere(0.3f).Pos(0, 0.5f, 0).Grav(2f).Rot(180).Spin(500).SizeCurve(Cv(0, 1, 1, 0)).Fade(0.4f);
        Sys(r, "Streaks", Add("Spark", "Magenta", 2.2f), R(0.12f, 0.25f), R(0.4f, 0.8f), R(12, 24), 0, 16, 0.1f).Burst(0, 10, 14).Sphere(0.2f).Pos(0, 0.5f, 0).Grav(1f).Stretch(3f, 0.05f).Fade(0.3f);
        Sys(r, "Glints", Add("Star", "White", 4), R(0.25f, 0.38f), R(0.3f, 0.7f), R(1, 4), 0.02f, 16, 0.4f).Burst(0, 8, 10).Burst(0.08f, 4).Sphere(0.6f).Pos(0, 0.5f, 0).Rot(180).Spin(120).Tint(Col("Magenta"), White).SizeCurve(Cv(0, 0, 0.25f, 1, 1, 0)).Fade(0.3f);
        Save(r);
    }

    static void BarricadeHit()
    {
        var r = Root("VFX_BarricadeHit", 0.15f);
        Sys(r, "Flash", Add("Glow", "Ember", 3), R(0.06f, 0.08f), 1.6f, 0, 0, 2, 0.1f).Burst(0, 1).SizeCurve(Cv(0, 0.5f, 0.3f, 1, 1, 0.2f)).Fade();
        Sys(r, "Sparks", Add("Spark", "White", 4), R(0.08f, 0.14f), R(0.3f, 0.5f), R(8, 16), 0, 10, 0.1f).Burst(0, 6, 8).Cone(45, 0.1f).Grav(1.5f).Stretch(3f, 0.05f).Fade(0.3f);
        Sys(r, "SparksOrange", Add("Spark", "Ember", 4), R(0.08f, 0.14f), R(0.3f, 0.6f), R(6, 14), 0, 10, 0.1f).Burst(0, 5, 7).Cone(60, 0.1f).Grav(1.5f).Stretch(3f, 0.05f).Fade(0.3f);
        Save(r);
    }

    static void BarricadeBreak()
    {
        var r = Root("VFX_BarricadeBreak", 1.2f);
        Sys(r, "Flash", Add("Glow", "Ember", 3), R(0.12f, 0.15f), 5f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).SizeCurve(Cv(0, 0.4f, 0.25f, 1, 1, 0.2f)).Fade();
        Sys(r, "Star", Add("Star", "White", 4), R(0.1f, 0.14f), 4f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).Rot(180).SizeCurve(Cv(0, 0.5f, 0.3f, 1, 1, 0.1f)).Fade();
        Sys(r, "Sparks", Add("Spark", "White", 4), R(0.2f, 0.45f), R(0.4f, 0.8f), R(10, 22), 0, 30, 0.1f).Burst(0, 20, 24).Up(70, 0.5f).Pos(0, 0.4f, 0).Grav(2.5f).Stretch(3f, 0.05f).Fade(0.4f);
        Sys(r, "SparksOrange", Add("Spark", "Ember", 4), R(0.2f, 0.45f), R(0.4f, 0.9f), R(8, 18), 0, 24, 0.1f).Burst(0, 14, 18).Sphere(0.4f).Pos(0, 0.5f, 0).Grav(2f).Stretch(3f, 0.05f).Fade(0.4f);
        Sys(r, "Flecks", Add("Spark", "Yellow", 3), R(0.3f, 0.5f), R(0.3f, 0.6f), R(6, 14), 0, 16, 0.1f).Burst(0, 10, 12).Sphere(0.4f).Pos(0, 0.5f, 0).Grav(2.5f).Rot(180).Spin(300).Stretch(2f, 0.04f).Fade(0.5f);
        Sys(r, "Chunks", Solid("Hazard", new Color(0.95f, 0.75f, 0.05f)), R(0.6f, 0.9f), R(0.1f, 0.22f), R(6, 12), 0, 12, 0.1f).Burst(0, 8, 10).Up(65, 0.5f).Pos(0, 0.4f, 0).Grav(2.5f).Bounce(r, 0.4f).Chunks().SizeCurve(Cv(0, 1, 0.8f, 1, 1, 0));
        Sys(r, "Dust", Alp("Smoke", "White", 1f), R(0.7f, 1.1f), R(1.8f, 3f), R(1.5f, 4), 0, 12, 0.1f).Burst(0, 7, 9).Sphere(0.6f).Pos(0, 0.4f, 0).Rot(180).Spin(25).Drag(1.5f)
            .Tint(Dust).SizeCurve(Cv(0, 0.4f, 1, 1.3f)).Fade(0.1f);
        Save(r);
    }

    static void BurrowRumble()
    {
        var r = Root("VFX_BurrowRumble", 1f, true);
        Sys(r, "Dust", Alp("Smoke", "White", 1f), R(0.8f, 1.3f), R(1.0f, 2.0f), R(0.6f, 1.6f), 0, 24, 1f).Loop(9).Up(35, 0.6f).Pos(0, 0.15f, 0).Rot(180).Spin(25).Drag(0.8f)
            .Tint(Dust, new Color(0.45f, 0.38f, 0.3f, 0.5f)).SizeCurve(Cv(0, 0.3f, 1, 1.4f)).Fade(0.15f);
        Sys(r, "Pebbles", Solid("Rock", Color.white), R(0.7f, 1.0f), R(0.07f, 0.16f), R(3, 6.5f), 0, 14, 1f).Loop(9).Up(30, 0.5f).Pos(0, 0.1f, 0).Grav(2.5f).Bounce(r, 0.45f).Chunks()
            .Tint(new Color(0.4f, 0.33f, 0.27f), new Color(0.22f, 0.19f, 0.17f));
        Sys(r, "Glow", Add("Glow", "Green", 1.3f), 0.8f, 3.2f, 0, 0, 3, 1f).Loop(1.5f).Pos(0, 0.12f, 0).Horiz().SizeCurve(Cv(0, 0.5f, 0.5f, 1, 1, 0.5f)).Fade(0.1f);
        Save(r);
    }

    static void ElectricSparks()
    {
        var r = Root("VFX_ElectricSparks", 1.4f, true);
        float[] t = { 0.05f, 0.45f, 0.85f, 1.15f };
        var sp = Sys(r, "Sparks", Add("Spark", "Cyan", 4), R(0.15f, 0.35f), R(0.3f, 0.55f), R(3, 8), 0, 40, 1.4f).Loop(0, 1.4f).Sphere(0.05f).Grav(1.5f).Stretch(3f, 0.05f).Tint(White, Cyan).Fade(0.3f);
        var gl = Sys(r, "Flicker", Add("Glow", "Cyan", 3.5f), R(0.07f, 0.1f), R(1.8f, 2.6f), 0, 0, 8, 1.4f).Loop(0, 1.4f).SizeCurve(Cv(0, 0.5f, 0.3f, 1, 1, 0.3f)).Fade();
        var st = Sys(r, "Flare", Add("Star", "White", 4), R(0.06f, 0.09f), R(0.8f, 1.4f), 0, 0, 8, 1.4f).Loop(0, 1.4f).Rot(180).SizeCurve(Cv(0, 1, 1, 0.2f)).Fade();
        foreach (var x in t) { sp.BurstP(x, 8, 14, 0.5f); gl.BurstP(x, 1, 1, 0.5f); st.BurstP(x, 1, 1, 0.5f); }
        Save(r);
    }

    static void SmokeColumn()
    {
        var r = Root("VFX_SmokeColumn", 1f, true);
        Sys(r, "Smoke", Alp("Smoke", "White", 1f), R(2.5f, 3.5f), R(0.6f, 1.0f), R(2.2f, 3f), 0, 40, 1f).Loop(12).Cone(6, 0.15f).Rot(180).Spin(15).Drift(0.5f, 0, 0.25f)
            .Tint(new Color(0.16f, 0.16f, 0.17f, 0.6f), new Color(0.28f, 0.27f, 0.27f, 0.5f)).SizeCurve(Cv(0, 0.4f, 1, 2.2f)).Fade(0.1f);
        Sys(r, "Embers", Add("Glow", "Ember", 3.5f), R(1.0f, 1.6f), R(0.1f, 0.18f), R(1.5f, 3), 0, 12, 1f).Loop(4).Cone(25, 0.2f).Drift(0.5f, 0, 0.25f).SizeCurve(Cv(0, 1, 1, 0)).Fade(0.3f);
        Save(r);
    }

    static void MuzzleFlash()
    {
        var r = Root("VFX_MuzzleFlash", 0.25f);
        Sys(r, "Glow", Add("Glow", "Cyan", 4), R(0.045f, 0.055f), 1.1f, 0, 0, 2, 0.1f).Burst(0, 1).Rot(180).SizeCurve(Cv(0, 0.6f, 0.3f, 1f, 1, 0.2f)).Fade();
        Sys(r, "Star", Add("Star", "White", 4), R(0.035f, 0.045f), 1.7f, 0, 0, 2, 0.1f).Burst(0, 1).Rot(180).SizeCurve(Cv(0, 1f, 1, 0.1f)).Pos(0, 0, 0.25f).Fade();
        Sys(r, "Sparks", Add("Spark", "Cyan", 4), R(0.05f, 0.09f), R(0.25f, 0.45f), R(14, 26), 0, 8, 0.1f).Burst(0, 5, 7).Cone(14).Stretch(3f, 0.04f).Fade();
        Save(r);
    }

    static void PlasmaHit()
    {
        var r = Root("VFX_PlasmaHit", 0.4f);
        Sys(r, "Pop", Add("Glow", "Cyan", 4), R(0.1f, 0.12f), 1.6f, 0, 0, 2, 0.1f).Burst(0, 1).SizeCurve(Cv(0, 0.3f, 0.25f, 1f, 1, 0.1f)).Fade();
        Sys(r, "Flare", Add("Star", "White", 4), R(0.07f, 0.09f), 2.2f, 0, 0, 2, 0.1f).Burst(0, 1).Rot(180).SizeCurve(Cv(0, 0.8f, 1, 0.1f)).Fade();
        Sys(r, "Ring", Add("Ring", "Cyan", 3), 0.12f, 1.8f, 0, 0, 2, 0.1f).Burst(0, 1).SizeCurve(Cv(0, 0.1f, 0.4f, 0.8f, 1, 1f)).Fade(0.3f);
        Sys(r, "Sparks", Add("Spark", "Cyan", 4), R(0.08f, 0.18f), R(0.35f, 0.6f), R(10, 22), 0, 16, 0.1f).Burst(0, 12, 16).Sphere(0.1f).Grav(0.6f).Stretch(3f, 0.05f).SizeCurve(Cv(0, 1, 1, 0.2f)).Fade(0.3f);
        Sys(r, "Dots", Add("Glow", "White", 2.6f), R(0.1f, 0.2f), R(0.12f, 0.22f), R(6, 14), 0, 8, 0.1f).Burst(0, 6, 8).Sphere(0.1f).Grav(0.8f).Tint(Cyan, White).SizeCurve(Cv(0, 1, 1, 0)).Fade();
        Save(r);
    }

    static void CrawlerDeath()
    {
        var r = Root("VFX_CrawlerDeath", 3.3f);
        Sys(r, "Flash", Add("Glow", "Green", 2.6f), R(0.12f, 0.15f), 4.5f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.2f)).Fade();
        Sys(r, "Core", Add("Glow", "White", 2.6f), R(0.06f, 0.08f), 2.4f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.5f, 0).SizeCurve(Cv(0, 1, 1, 0.1f)).Fade();
        Sys(r, "Ring", Add("Ring", "Green", 2.2f), 0.2f, 6f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.08f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.35f, 0.85f, 1, 1f)).Fade(0.2f);
        var goo = Sys(r, "GooBlobs", Alp("GooSplat", "Green", 1.3f), R(0.25f, 0.4f), R(0.9f, 1.9f), R(5, 12), 0, 16, 0.1f)
            .Burst(0, 10, 14).Sphere(0.3f).Grav(1.2f).Rot(180).Spin(120).Drag(1.2f).Pos(0, 0.5f, 0).SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.1f)).Fade(0.5f);
        Sys(r, "Droplets", Alp("Droplet", "Green", 1.4f), R(0.3f, 0.4f), R(0.35f, 0.7f), R(7, 14), 0, 20, 0.1f)
            .Burst(0, 14, 18).Up(55, 0.25f).Grav(5f).Pos(0, 0.5f, 0).Bounce(r, 0.5f).Stretch(1.6f, 0.04f).Fade(0.7f);
        Sys(r, "DropGlow", Add("Glow", "Green", 3), R(0.25f, 0.35f), R(0.25f, 0.45f), R(6, 12), 0, 16, 0.1f)
            .Burst(0, 10, 12).Up(70, 0.25f).Grav(5f).Pos(0, 0.5f, 0).Bounce(r, 0.5f).SizeCurve(Cv(0, 1, 1, 0)).Fade(0.2f);
        Sys(r, "Sparks", Add("Spark", "Green", 2.6f), R(0.1f, 0.22f), R(0.5f, 0.9f), R(14, 26), 0, 12, 0.1f).Burst(0, 8, 10).Sphere(0.2f).Pos(0, 0.5f, 0).Grav(0.8f).Stretch(3f, 0.05f).Fade(0.3f);
        Sys(r, "Mist", Alp("Smoke", "Green", 0.9f), R(0.3f, 0.4f), R(1.5f, 2.5f), R(0.5f, 1.5f), 0.02f, 6, 0.1f).Burst(0, 4, 5).Sphere(0.4f).Pos(0, 0.6f, 0).Rot(180).Spin(30)
            .SizeCurve(Cv(0, 0.5f, 1, 1.3f)).Tint(new Color(1, 1, 1, 0.55f)).Fade(0.1f);
        Sys(r, "Splat", Alp("GooSplat", "Green", 1.0f), R(3f, 3.2f), R(2.2f, 2.8f), 0, 0.02f, 2, 0.1f).Burst(0, 1).Pos(0, 0.03f, 0).Horiz().Rot(180)
            .SizeCurve(Cv(0, 0.2f, 0.08f, 1.0f, 1, 1.05f)).Tint(new Color(0.55f, 0.9f, 0.4f, 0.9f)).Fade(0.7f);
        Sys(r, "SplatGlow", Add("GooSplat", "Green", 1.2f), R(0.3f, 0.4f), R(1.6f, 2.0f), 0, 0.02f, 2, 0.1f).Burst(0, 1).Pos(0, 0.05f, 0).Horiz().Rot(180)
            .SizeCurve(Cv(0, 0.2f, 0.1f, 1, 1, 1.05f)).Fade(0.1f);
        Save(r);
    }

    static void AcidHit()
    {
        var r = Root("VFX_AcidHit", 1.0f);
        Sys(r, "Flash", Add("Glow", "Green", 2.6f), R(0.1f, 0.12f), 1.8f, 0, 0, 2, 0.1f).Burst(0, 1).SizeCurve(Cv(0, 0.4f, 0.25f, 1, 1, 0.1f)).Fade();
        Sys(r, "Splash", Alp("GooSplat", "Green", 1.3f), R(0.2f, 0.3f), R(0.5f, 1.0f), R(3, 7), 0, 10, 0.1f).Burst(0, 6, 8).Sphere(0.15f).Grav(1f).Rot(180).Spin(100).Drag(1.5f)
            .SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.1f)).Fade(0.5f);
        Sys(r, "Droplets", Alp("Droplet", "Green", 1.4f), R(0.25f, 0.4f), R(0.25f, 0.45f), R(5, 10), 0, 12, 0.1f).Burst(0, 7, 9).Cone(45, 0.1f).Grav(2f).Stretch(1.6f, 0.04f).Fade(0.6f);
        Sys(r, "Sparks", Add("Spark", "Green", 2.6f), R(0.08f, 0.18f), R(0.3f, 0.5f), R(9, 18), 0, 8, 0.1f).Burst(0, 5, 7).Sphere(0.1f).Grav(0.6f).Stretch(3f, 0.05f).Fade(0.3f);
        Sys(r, "Sizzle", Alp("Smoke", "Green", 0.8f), R(0.45f, 0.65f), R(0.7f, 1.3f), R(0.6f, 1.4f), 0.03f, 8, 0.4f).Burst(0, 2).Burst(0.12f, 2).Burst(0.25f, 1).Sphere(0.15f).Rot(180).Spin(40)
            .SizeCurve(Cv(0, 0.4f, 1, 1.5f)).Tint(new Color(0.8f, 1f, 0.7f, 0.5f)).Fade(0.1f);
        Save(r);
    }

    static void BossStomp()
    {
        var r = Root("VFX_BossStomp", 1.6f);
        Sys(r, "Flash", Add("Glow", "Orange", 1.3f), R(0.12f, 0.15f), 6f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.3f, 0).SizeCurve(Cv(0, 0.3f, 0.25f, 1, 1, 0.2f)).Fade();
        Sys(r, "RingCore", Add("Ring", "White", 4), 0.3f, 16f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.06f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.3f, 0.7f, 1, 1)).Fade(0.2f);
        Sys(r, "RingOrange", Add("Ring", "Orange", 1.3f), 0.4f, 20f, 0, 0.03f, 2, 0.1f).Burst(0, 1).Pos(0, 0.05f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.3f, 0.7f, 1, 1)).Fade(0.2f);
        Sys(r, "Dust", Alp("Smoke", "White", 1f), R(0.5f, 0.8f), R(2.5f, 4.5f), R(9, 16), 0, 20, 0.1f).Burst(0, 14, 18).Circle(1.0f, true).Pos(0, 0.4f, 0).Rot(180).Spin(25).Drag(1.8f)
            .Tint(new Color(0.55f, 0.5f, 0.48f, 0.7f), new Color(0.38f, 0.35f, 0.36f, 0.7f)).SizeCurve(Cv(0, 0.4f, 1, 1.4f)).Fade(0.1f);
        Sys(r, "DustUp", Alp("Smoke", "White", 1f), R(0.7f, 1.1f), R(2f, 3.5f), R(1, 3), 0, 8, 0.1f).Burst(0, 6, 8).Up(40, 1.5f).Pos(0, 0.2f, 0).Rot(180).Drag(1.5f)
            .Tint(new Color(0.5f, 0.46f, 0.44f, 0.6f)).SizeCurve(Cv(0, 0.4f, 1, 1.3f)).Fade(0.1f);
        Sys(r, "Debris", Solid("Rock", Color.white), R(0.8f, 1.1f), R(0.3f, 0.7f), R(8, 14), 0, 16, 0.1f).Burst(0, 10, 14).Up(60, 0.8f).Grav(2.5f).Bounce(r, 0.4f).Chunks()
            .Tint(new Color(0.42f, 0.36f, 0.34f), new Color(0.22f, 0.2f, 0.22f)).SizeCurve(Cv(0, 1, 0.8f, 1, 1, 0));
        Sys(r, "Sparks", Add("Spark", "Orange", 1.3f), R(0.15f, 0.3f), R(0.6f, 1.0f), R(14, 26), 0, 14, 0.1f).Burst(0, 10, 12).Up(70, 0.5f).Grav(1.2f).Stretch(3f, 0.05f).Fade(0.3f);
        Save(r);
    }

    static void BossDeath()
    {
        var r = Root("VFX_BossDeath", 3.4f);
        Sys(r, "WhiteFlash", Add("Glow", "White", 2.6f), R(0.3f, 0.35f), 12f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 1.5f, 0).SizeCurve(Cv(0, 0.3f, 0.2f, 1, 1, 0.1f)).Fade();
        Sys(r, "GreenFlash", Add("Glow", "Green", 2.6f), R(0.5f, 0.6f), 16f, 0, 0.05f, 2, 0.1f).Burst(0, 1).Pos(0, 1.5f, 0).SizeCurve(Cv(0, 0.3f, 0.3f, 1, 1, 0.3f)).Fade();
        Sys(r, "Star", Add("Star", "White", 4), R(0.3f, 0.4f), 18f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 1.5f, 0).Rot(180).SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.1f)).Fade();
        // multi-stage fireballs
        for (int i = 0; i < 3; i++)
        {
            string c = i == 1 ? "White" : "Green";
            Sys(r, "Fireball" + i, Add("Glow", c, 3.5f), R(0.5f, 0.8f), R(4f, 7f), R(0, 3), i * 0.18f, 8, 0.1f).Burst(0, 4, 5).Sphere(2.2f).Pos(0, 1.5f, 0)
                .SizeCurve(Cv(0, 0.3f, 0.3f, 1, 1, 0)).Fade(0.2f);
        }
        Sys(r, "Ring1", Add("Ring", "Green", 2.6f), 0.8f, 30f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.06f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.3f, 0.7f, 1, 1)).Fade(0.2f);
        Sys(r, "Ring2", Add("Ring", "White", 4), 0.6f, 22f, 0, 0.18f, 2, 0.1f).Burst(0, 1).Pos(0, 0.07f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.3f, 0.7f, 1, 1)).Fade(0.2f);
        Sys(r, "Ring3", Add("Ring", "Green", 2.2f), 0.7f, 26f, 0, 0.45f, 2, 0.1f).Burst(0, 1).Pos(0, 0.08f, 0).Horiz().SizeCurve(Cv(0, 0.05f, 0.3f, 0.7f, 1, 1)).Fade(0.2f);
        Sys(r, "GooBlobs", Alp("GooSplat", "Green", 1.3f), R(0.8f, 1.4f), R(2.2f, 4.5f), R(6, 14), 0, 40, 0.1f)
            .Burst(0, 20, 26).Burst(0.2f, 10).Sphere(1.2f).Pos(0, 1.5f, 0).Grav(1.3f).Rot(180).Spin(100).Drag(0.8f).SizeCurve(Cv(0, 0.4f, 0.2f, 1, 1, 0.1f)).Fade(0.5f);
        Sys(r, "Droplets", Alp("Droplet", "Green", 1.4f), R(1.4f, 2.2f), R(0.6f, 1.2f), R(8, 18), 0, 50, 0.1f)
            .Burst(0, 24, 30).Burst(0.2f, 14).Sphere(1f).Pos(0, 1.5f, 0).Grav(2.4f).Bounce(r, 0.5f).Stretch(1.6f, 0.04f).Fade(0.7f);
        Sys(r, "DropGlow", Add("Glow", "Green", 3), R(1f, 1.5f), R(0.5f, 0.9f), R(6, 15), 0, 30, 0.1f)
            .Burst(0, 16, 20).Sphere(1f).Pos(0, 1.5f, 0).Grav(2.4f).Bounce(r, 0.5f).SizeCurve(Cv(0, 1, 1, 0)).Fade(0.2f);
        Sys(r, "Sparks", Add("Spark", "White", 4), R(0.4f, 0.9f), R(0.9f, 1.6f), R(12, 26), 0, 40, 0.1f).Burst(0, 20, 26).Burst(0.2f, 10).Sphere(0.8f).Pos(0, 1.5f, 0).Grav(1f).Stretch(3f, 0.05f).Tint(White, Green).Fade(0.3f);
        Sys(r, "Debris", Solid("Shell", Color.white), R(1.4f, 2.0f), R(0.35f, 0.9f), R(8, 16), 0, 24, 0.1f).Burst(0, 14, 18).Sphere(0.8f).Pos(0, 1.5f, 0).Grav(2.4f).Bounce(r, 0.4f).Chunks()
            .Tint(new Color(0.22f, 0.11f, 0.3f), new Color(0.5f, 0.18f, 0.35f)).SizeCurve(Cv(0, 1, 0.85f, 1, 1, 0));
        Sys(r, "Smoke", Alp("Smoke", "Green", 0.9f), R(2.0f, 2.8f), R(4f, 7f), R(0.5f, 2f), 0.1f, 20, 0.5f).Burst(0, 6, 8).Burst(0.25f, 6).Sphere(2f).Pos(0, 1f, 0).Rot(180).Spin(20)
            .Tint(new Color(0.3f, 0.45f, 0.3f, 0.6f), new Color(0.15f, 0.15f, 0.18f, 0.6f)).SizeCurve(Cv(0, 0.4f, 1, 1.4f)).Fade(0.05f);
        Sys(r, "Splat", Alp("GooSplat", "Green", 1.0f), R(2.4f, 2.6f), R(6f, 9f), 0, 0.1f, 6, 0.1f).Burst(0, 3).Sphere(2f).Pos(0, 0.03f, 0).Horiz().Rot(180)
            .SizeCurve(Cv(0, 0.2f, 0.1f, 1, 1, 1.05f)).Tint(new Color(0.55f, 0.9f, 0.4f, 0.9f)).Fade(0.7f);
        Sys(r, "SplatGlow", Add("GooSplat", "Green", 1.2f), R(1.2f, 1.5f), R(5f, 7f), 0, 0.1f, 4, 0.1f).Burst(0, 2).Sphere(1.5f).Pos(0, 0.05f, 0).Horiz().Rot(180)
            .SizeCurve(Cv(0, 0.2f, 0.1f, 1, 1, 1.05f)).Fade(0.1f);
        Save(r);
    }

    static void XPOrb()
    {
        var r = Root("VFX_XPOrb", 1f, true);
        var core = Sys(r, "Core", Add("Glow", "Cyan", 4), 0.7f, 0.55f, 0, 0, 4, 1f);
        { var m = core.main; m.loop = true; var e = core.emission; e.rateOverTime = 5; }
        core.SizeCurve(Cv(0, 0.8f, 0.5f, 1.15f, 1, 0.8f)).Tint(new Color(0.7f, 1f, 0.8f)).Fade(0.3f);
        var halo = Sys(r, "Halo", Add("Glow", "Green", 2.5f), 0.9f, 1.4f, 0, 0, 4, 1f);
        { var m = halo.main; m.loop = true; var e = halo.emission; e.rateOverTime = 4; }
        halo.SizeCurve(Cv(0, 0.6f, 0.5f, 1, 1, 0.6f)).Fade(0.1f);
        var spk = Sys(r, "Sparkle", Add("Star", "White", 4), R(0.4f, 0.7f), R(0.15f, 0.3f), R(0.2f, 0.8f), 0, 20, 1f);
        { var m = spk.main; m.loop = true; var e = spk.emission; e.rateOverTime = 14; }
        spk.Sphere(0.25f).Rot(180).Spin(90).Tint(Cyan, Green).SizeCurve(Cv(0, 0, 0.3f, 1, 1, 0)).Fade();
        var trail = Sys(r, "Trail", Add("Glow", "Cyan", 3), R(0.3f, 0.45f), R(0.25f, 0.35f), 0, 0, 40, 1f);
        { var m = trail.main; m.loop = true; var e = trail.emission; e.rateOverTime = 0; e.rateOverDistance = 10; }
        trail.Sphere(0.05f).Tint(Cyan, Green).SizeCurve(Cv(0, 1, 1, 0)).Fade();
        Save(r);
    }

    static void LevelUp()
    {
        var r = Root("VFX_LevelUp", 1.8f);
        Sys(r, "Flash", Add("Glow", "White", 2.6f), R(0.35f, 0.4f), 5f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.8f, 0).SizeCurve(Cv(0, 0.3f, 0.2f, 1, 1, 0.2f)).Fade();
        Sys(r, "Star", Add("Star", "Cyan", 4), R(0.4f, 0.5f), 6f, 0, 0, 2, 0.1f).Burst(0, 1).Pos(0, 0.9f, 0).Rot(180).SizeCurve(Cv(0, 0.5f, 0.25f, 1, 1, 0)).Fade();
        for (int i = 0; i < 4; i++)
        {
            var ring = Sys(r, "Ring" + i, Add("Ring", i % 2 == 0 ? "Cyan" : "Orange", 1.3f), 0.8f, 3.5f, 0, i * 0.12f, 2, 0.1f).Burst(0, 1).Pos(0, 0.1f, 0).Horiz()
                .SizeCurve(Cv(0, 0.25f, 0.4f, 1f, 1, 1.15f)).Fade(0.3f);
            var v = ring.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.y = 3.5f; v.x = 0; v.z = 0;
        }
        Sys(r, "Sparkles", Add("Star", "White", 4), R(0.7f, 1.2f), R(0.25f, 0.5f), 0, 0.05f, 50, 0.1f).Burst(0, 20, 24).Burst(0.15f, 14, 16).Circle(1.3f, true).Pos(0, 0.1f, 0).Rot(180).Spin(100)
            .Tint(Cyan, Orange).SizeCurve(Cv(0, 0, 0.2f, 1, 1, 0));
        { var sp = r.Find("Sparkles").GetComponent<PS>(); var v = sp.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = R(0, 0); v.z = R(0, 0); v.y = R(2f, 6f); sp.Fade(0.4f); }
        Sys(r, "Streaks", Add("Spark", "Cyan", 4), R(0.5f, 0.8f), R(0.6f, 1.1f), 0, 0, 16, 0.1f).Burst(0, 12, 14).Circle(1.0f, true).Pos(0, 0.1f, 0).Stretch(5f, 0.2f)
            .Tint(Cyan, White).Fade(0.3f);
        { var sp = r.Find("Streaks").GetComponent<PS>(); var v = sp.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = R(0, 0); v.z = R(0, 0); v.y = R(5f, 10f); }
        Save(r);
    }

    static void PlasmaTrail()
    {
        var go = new GameObject("VFX_PlasmaTrail");
        var t = go.AddComponent<TrailRenderer>();
        t.sharedMaterial = Add("Glow", "Cyan", 4);
        t.time = 0.18f; t.minVertexDistance = 0.08f; t.numCapVertices = 3; t.numCornerVertices = 2; t.autodestruct = false;
        t.widthCurve = Cv(0, 0.35f, 1, 0f); t.textureMode = LineTextureMode.Stretch; t.alignment = LineAlignment.View;
        t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; t.receiveShadows = false;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(new Color(0.4f, 0.9f, 1f), 1) },
                  new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
        t.colorGradient = g;
        Save(go.transform);
    }
}
#endif
