using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

// Authoring tool: regenerates every prefab in Assets/UI/Prefabs from the sprites. Menu: Tools/Build UI Prefabs.
public static class UIBuilder
{
    const string Dir = "Assets/UI/Prefabs/";
    static readonly Vector2 TL = new Vector2(0, 1), TC = new Vector2(.5f, 1), TR = new Vector2(1, 1), C = new Vector2(.5f, .5f),
        BL = new Vector2(0, 0), BC = new Vector2(.5f, 0), BR = new Vector2(1, 0);
    static Dictionary<string, Sprite> sprites;

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
    static Sprite S(string n) => sprites[n];
    static TMP_FontAsset F(string n) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/UI/Fonts/" + (n == "Audiowide" ? "Audiowide-Regular" : n) + " SDF.asset");
    static AudioClip A(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_ElevenLabs_TEST/" + n + ".mp3");

    static RectTransform Rt(string n, Transform p, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(p, false);
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        return r;
    }

    static RectTransform Str(string n, Transform p, float inset = 0, float l = -1, float b = -1, float r_ = -1, float t = -1)
    {
        var r = Rt(n, p, C, Vector2.zero, Vector2.zero);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(l >= 0 ? l : inset, b >= 0 ? b : inset);
        r.offsetMax = new Vector2(-(r_ >= 0 ? r_ : inset), -(t >= 0 ? t : inset));
        return r;
    }

    // ppu = how many times the 9-slice borders are enlarged relative to the sprite (1 = native).
    static Image Im(RectTransform r, string sprite, Color? col = null, float scale = 1, bool raycast = false)
    {
        var i = r.gameObject.AddComponent<Image>();
        if (sprite != null)
        {
            i.sprite = S(sprite);
            if (i.sprite.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1 / scale; }
        }
        i.color = col ?? Color.white;
        i.raycastTarget = raycast;
        return i;
    }

    // Dark-outline copy of the font material (the mockup text has a dark stroke); shares the font atlas.
    static Material Outline(string font)
    {
        string p = "Assets/UI/Fonts/" + font + " Outline.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (m) return m;
        m = new Material(F(font).material);
        m.EnableKeyword("OUTLINE_ON");
        m.SetColor("_OutlineColor", Hex("05090B"));
        m.SetFloat("_OutlineWidth", .22f);
        AssetDatabase.CreateAsset(m, p);
        return m;
    }

    static TMP_Text Tx(RectTransform r, string text, string font, float size, string hex, TextAlignmentOptions a = TextAlignmentOptions.Center)
    {
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = F(font); t.fontSize = size; t.color = Hex(hex); t.alignment = a; t.text = text;
        if (!font.StartsWith("Rajdhani")) t.fontSharedMaterial = Outline(font);
        t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.Normal; t.overflowMode = TextOverflowModes.Overflow;
        return t;
    }

    static Button Btn(Transform p, string label, Vector2 pos, Vector2 size)
    {
        var r = Rt(label, p, C, pos, size);
        var img = Im(r, "UI_Button_Normal", null, 1, true);
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.SpriteSwap;
        b.spriteState = new SpriteState { highlightedSprite = S("UI_Button_Normal"), selectedSprite = S("UI_Button_Normal"), pressedSprite = S("UI_Button_Pressed"), disabledSprite = S("UI_Button_Disabled") };
        Tx(Str("Label", r), label.ToUpper(), "Rajdhani-Bold", 40, "E8F4F6");
        return b;
    }

    static GameObject Save(GameObject go, string name)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(go, Dir + name + ".prefab");
        Object.DestroyImmediate(go);
        return p;
    }

    static RectTransform Root(string n, Vector2 anchor, Vector2 pos, Vector2 size) => Rt(n, null, anchor, pos, size);

    static RectTransform FullRoot(string n)
    {
        var r = Str(n, null);
        return r;
    }

    [MenuItem("Tools/Build UI Prefabs")]
    public static void Build()
    {
        sprites = new Dictionary<string, Sprite>();
        foreach (var g in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/UI/Sprites" }))
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(g));
            sprites[s.name] = s;
        }
        if (!AssetDatabase.IsValidFolder("Assets/UI/Prefabs")) AssetDatabase.CreateFolder("Assets/UI", "Prefabs");

        var damageNumber = BuildDamageNumber();
        var joysticks = BuildJoysticks();
        var weaponBar = BuildWeaponBar();
        var levelUp = BuildLevelUp();
        var banner = BuildBanner();
        var pause = BuildPause();
        var gameOver = BuildGameOver();
        BuildHud(damageNumber, joysticks, weaponBar, levelUp, banner, pause, gameOver);
        AssetDatabase.SaveAssets();
        Debug.Log("UI prefabs built");
    }

    static GameObject BuildDamageNumber()
    {
        var r = Root("DamageNumber", C, Vector2.zero, new Vector2(300, 100));
        Tx(r, "123", "ChakraPetch-Bold", 46, "E8F4F6");
        return Save(r.gameObject, "DamageNumber");
    }

    static GameObject BuildJoysticks()
    {
        var root = FullRoot("Joysticks");
        // Anchors must stay at canvas centre: OnScreenStick writes canvas-local positions into anchoredPosition.
        Stick(root, "Move", "UI_Joystick_Base_Move", "UI_Joystick_Knob_Move", new Vector2(-740, -328), "<Gamepad>/leftStick", false);
        Stick(root, "Aim", "UI_Joystick_Base", "UI_Joystick_Knob", new Vector2(745, -328), "<Gamepad>/rightStick", true);
        return Save(root.gameObject, "Joysticks");
    }

    static void Stick(Transform p, string n, string baseSprite, string knobSprite, Vector2 pos, string path, bool arrow)
    {
        var b = Rt(n + "Base", p, C, pos, new Vector2(230, 230));
        Im(b, baseSprite);
        var grp = b.gameObject.AddComponent<CanvasGroup>();
        RectTransform ar = null;
        if (arrow)
        {
            ar = Rt("Arrow", b, C, Vector2.zero, new Vector2(56, 56));
            Im(ar, "UI_Joystick_Arrow");
            ar.gameObject.SetActive(false);
        }
        var k = Rt(n + "Knob", p, C, pos, new Vector2(92, 92));
        Im(k, knobSprite);
        var st = k.gameObject.AddComponent<OnScreenStick>();
        st.controlPath = path;
        st.behaviour = OnScreenStick.Behaviour.ExactPositionWithDynamicOrigin;
        st.movementRange = 100;
        st.dynamicOriginRange = 420; // big invisible circle around the rest position = the thumb zone
        var v = k.gameObject.AddComponent<StickView>();
        v.baseRect = b; v.arrow = ar; v.baseGroup = grp;
    }

    static GameObject BuildWeaponBar()
    {
        var root = Root("WeaponBar", BC, new Vector2(0, 140), new Vector2(510, 110));
        string[] icons = { "Blaster", "Shotgun", "Laser", "Rocket" };
        for (int i = 0; i < 4; i++)
        {
            var s = Rt("Slot" + i, root, C, new Vector2(-199.5f + 133 * i, 0), new Vector2(110, 110));
            var frame = Im(s, i == 0 ? "UI_WeaponSlot_Selected" : "UI_WeaponSlot_Normal", null, .69f, true);
            var btn = s.gameObject.AddComponent<Button>();
            btn.targetGraphic = frame; btn.transition = Selectable.Transition.None;
            Im(Rt("Icon", s, C, Vector2.zero, new Vector2(74, 74)), "UI_Weapon_" + icons[i]);
            var cd = Im(Rt("Cooldown", s, C, Vector2.zero, new Vector2(110, 110)), "UI_WeaponSlot_CooldownRing", Hex("3FF6FF"));
            cd.type = Image.Type.Filled; cd.fillMethod = Image.FillMethod.Radial360; cd.fillOrigin = 2; cd.fillAmount = 0;
            var lk = Im(Rt("Lock", s, C, Vector2.zero, new Vector2(48, 48)), "UI_Icon_Lock");
            lk.gameObject.SetActive(false);
            Tx(Rt("Num", s, C, new Vector2(-38, 38), new Vector2(24, 24)), (i + 1).ToString(), "ChakraPetch-Bold", 18, i == 0 ? "FF7A1A" : "8FA6AD");
        }
        return Save(root.gameObject, "WeaponBar");
    }

    static GameObject BuildBanner()
    {
        var root = Root("Banner", C, new Vector2(0, 150), new Vector2(1100, 190));
        root.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
        Im(root, "UI_Banner", null, 1.4f);
        Tx(Str("Text", root), "WAVE 8", "Audiowide", 84, "FFC48A");
        root.gameObject.SetActive(false);
        return Save(root.gameObject, "Banner");
    }

    static GameObject BuildLevelUp()
    {
        var root = FullRoot("LevelUpPanel");
        root.gameObject.AddComponent<CanvasGroup>();
        Im(Str("Overlay", root), null, new Color(0, 0, 0, .65f), 1, true);
        var content = Str("Content", root); // scaled down on short (ultra-wide) screens, see HudView.ShowLevelUp
        var ban = Rt("LevelUpBanner", content, C, new Vector2(0, 295), new Vector2(690, 115));
        Im(ban, "UI_Banner", null, .9f);
        Tx(Str("Text", ban), "LEVEL UP", "Audiowide", 62, "FFC48A");

        for (int i = 0; i < 3; i++)
        {
            var wrap = Rt("Card" + i, content, C, new Vector2(-400 + 400 * i, -52), new Vector2(371, 536));
            var body = Rt("Body", wrap, C, Vector2.zero, new Vector2(360, 520));
            body.localScale = Vector3.one * 1.03f;
            var glow = Im(Rt("Glow", body, C, Vector2.zero, new Vector2(440, 600)), "UI_Card_Glow", null, 1);
            var fr = Rt("Frame", body, C, Vector2.zero, new Vector2(360, 520));
            var frame = Im(fr, "UI_Card_Frame_Epic", null, 1, true);
            var btn = fr.gameObject.AddComponent<Button>();
            btn.targetGraphic = frame; btn.transition = Selectable.Transition.None;
            var icon = Im(Rt("Icon", body, C, new Vector2(0, 142), new Vector2(118, 118)), "UI_Up_Damage");
            var title = Tx(Rt("Title", body, C, new Vector2(0, 23), new Vector2(290, 44)), "TITLE", "Rajdhani-Bold", 34, "E8F4F6");
            var desc = Tx(Rt("Desc", body, C, new Vector2(0, -88), new Vector2(262, 110)), "Description", "Rajdhani-SemiBold", 30, "E8F4F6", TextAlignmentOptions.Top);
            var rar = Tx(Rt("Rarity", body, C, new Vector2(0, -183), new Vector2(280, 32)), "EPIC", "Rajdhani-Bold", 24, "C04BFF");
            var clip = Str("ShineClip", body, 14);
            clip.gameObject.AddComponent<RectMask2D>();
            var sh = Im(Rt("Shine", clip, C, Vector2.zero, new Vector2(130, 760)), "UI_Shine", new Color(1, 1, 1, .5f));
            sh.rectTransform.localRotation = Quaternion.Euler(0, 0, 18);
        }
        root.gameObject.SetActive(false);
        return Save(root.gameObject, "LevelUpPanel");
    }

    static GameObject BuildPause()
    {
        var root = FullRoot("PauseMenu");
        root.gameObject.AddComponent<CanvasGroup>();
        Im(Str("Overlay", root), null, new Color(0, 0, 0, .7f), 1, true);
        var p = Rt("Panel", root, C, Vector2.zero, new Vector2(520, 580));
        Im(p, "UI_Panel", null, 1, true);
        Tx(Rt("Title", p, C, new Vector2(0, 215), new Vector2(440, 80)), "PAUSED", "Audiowide", 56, "3FF6FF");
        Btn(p, "Resume", new Vector2(0, 70), new Vector2(360, 96));
        Btn(p, "Restart", new Vector2(0, -50), new Vector2(360, 96));
        Btn(p, "Quit", new Vector2(0, -170), new Vector2(360, 96));
        root.gameObject.SetActive(false);
        return Save(root.gameObject, "PauseMenu");
    }

    static GameObject BuildGameOver()
    {
        var root = FullRoot("GameOver");
        root.gameObject.AddComponent<CanvasGroup>();
        Im(Str("Overlay", root), null, new Color(.1f, 0, 0, .78f), 1, true);
        var p = Rt("Panel", root, C, Vector2.zero, new Vector2(640, 700));
        Im(p, "UI_Panel", null, 1, true);
        Tx(Rt("Title", p, C, new Vector2(0, 270), new Vector2(580, 90)), "GAME OVER", "Audiowide", 62, "FF5A3A");
        string[] labels = { "WAVE REACHED", "KILLS", "TIME" };
        for (int i = 0; i < 3; i++)
        {
            float y = 110 - 90 * i;
            Tx(Rt("Label", p, C, new Vector2(-130, y), new Vector2(300, 50)), labels[i], "Rajdhani-SemiBold", 36, "8FA6AD", TextAlignmentOptions.Left);
            Tx(Rt("Value" + i, p, C, new Vector2(170, y), new Vector2(200, 56)), "0", "ChakraPetch-Bold", 46, i == 0 ? "FF7A1A" : "E8F4F6", TextAlignmentOptions.Right);
        }
        Btn(p, "Retry", new Vector2(0, -240), new Vector2(360, 96));
        root.gameObject.SetActive(false);
        return Save(root.gameObject, "GameOver");
    }

    static Transform Nest(GameObject prefab, Transform parent) => ((GameObject)PrefabUtility.InstantiatePrefab(prefab, parent)).transform;

    static void BuildHud(GameObject dn, GameObject joy, GameObject wb, GameObject lu, GameObject banner, GameObject pause, GameObject over)
    {
        var root = new GameObject("HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(HudView));
        var cv = root.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 10;
        var cs = root.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; cs.matchWidthOrHeight = .5f;
        var v = root.GetComponent<HudView>();
        var rt = root.transform;

        var dmgV = Im(Str("DamageVignette", rt), "UI_Vignette_Damage", new Color(1, 1, 1, 0)); v.damageVignette = dmgV;
        v.lowHpVignette = Im(Str("LowHpVignette", rt), "UI_Vignette_LowHP", new Color(1, 1, 1, 0));
        v.fxRoot = Str("DamageNumbers", rt);
        Nest(joy, rt);

        var sa = Str("SafeArea", rt);
        sa.gameObject.AddComponent<SafeArea>();

        // HP
        Im(Rt("Heart", sa, TL, new Vector2(75, -63), new Vector2(72, 72)), "UI_Icon_Heart");
        v.hpBar = Rt("HpBar", sa, TL, new Vector2(322, -60), new Vector2(425, 46));
        Im(v.hpBar, "UI_Bar_Frame");
        var hpIn = Str("Bar", v.hpBar, 0, 14, 9, 14, 9);
        v.hpChip = Im(Str("Chip", hpIn), "UI_Bar_Fill", new Color(1, 1, 1, .9f));
        v.hpFill = Im(Str("Fill", hpIn), "UI_Bar_Fill", Hex("36F28A"));
        v.hpText = Tx(Str("Text", v.hpBar), "200/200", "ChakraPetch-Bold", 26, "E8F4F6");

        // Level + XP
        v.levelText = Tx(Rt("Level", sa, TC, new Vector2(-380, -57), new Vector2(150, 50)), "LV 1", "Audiowide", 34, "78A6B8");
        var xp = Rt("XpBar", sa, TC, new Vector2(1, -56), new Vector2(650, 46));
        Im(xp, "UI_Bar_Frame");
        var xpIn = Str("Bar", xp, 0, 14, 9, 14, 9);
        v.xpFill = Im(Str("Fill", xpIn), "UI_Bar_Fill", Hex("2B9AB0"));
        v.xpFill.rectTransform.anchorMax = new Vector2(0, 1);
        for (int i = 1; i < 10; i++)
        {
            var sg = Rt("Seg" + i, xpIn, new Vector2(i / 10f, .5f), Vector2.zero, new Vector2(4, 24));
            Im(sg, "UI_Bar_Segment", new Color(1, 1, 1, .55f));
        }

        // Wave + pause
        var wave = Rt("Wave", sa, TR, new Vector2(-368, -65), new Vector2(350, 64));
        Im(wave, "UI_Banner", null, .5f);
        v.waveText = Tx(Str("Text", wave), "WAVE 1", "Audiowide", 38, "C9D6D8");
        var pr = Rt("PauseButton", sa, TR, new Vector2(-72, -65), new Vector2(84, 84));
        v.pauseButton = pr.gameObject.AddComponent<Button>();
        v.pauseButton.targetGraphic = Im(pr, "UI_Pause", null, 1, true);

        // Boss
        var boss = Rt("Boss", sa, TC, new Vector2(0, -140), new Vector2(900, 110));
        v.boss = boss.gameObject.AddComponent<CanvasGroup>();
        v.bossName = Tx(Rt("Name", boss, C, new Vector2(0, 28), new Vector2(500, 44)), "BROOD TITAN", "Audiowide", 32, "6FE03A");
        var bb = Rt("Bar", boss, C, new Vector2(0, -27), new Vector2(860, 56));
        Im(bb, "UI_Boss_BarFrame");
        var bIn = Str("Fill", bb, 0, 54, 17, 54, 17);
        v.bossChip = Im(Str("Chip", bIn), "UI_Bar_Fill", new Color(.85f, 1, .8f, .9f));
        v.bossFill = Im(Str("Fill", bIn), "UI_Bar_Fill", Hex("5FD42E"));
        Im(Rt("Skull", bb, C, new Vector2(-405, 0), new Vector2(68, 68)), "UI_Icon_Skull");
        boss.gameObject.SetActive(false);

        var wbi = Nest(wb, sa);
        var bn = Nest(banner, sa);
        var lui = Nest(lu, rt);
        var pi = Nest(pause, rt);
        var gi = Nest(over, rt);

        // wire
        v.slots = new SlotUI[4];
        for (int i = 0; i < 4; i++)
        {
            var s = wbi.Find("Slot" + i);
            v.slots[i] = new SlotUI { button = s.GetComponent<Button>(), frame = s.GetComponent<Image>(), icon = s.Find("Icon").GetComponent<Image>(), cooldown = s.Find("Cooldown").GetComponent<Image>(), lockIcon = s.Find("Lock").GetComponent<Image>() };
        }
        v.slotNormal = S("UI_WeaponSlot_Normal"); v.slotSelected = S("UI_WeaponSlot_Selected"); v.slotLocked = S("UI_WeaponSlot_Locked");

        v.levelUp = lui.GetComponent<CanvasGroup>();
        v.levelUpContent = (RectTransform)lui.Find("Content");
        v.levelUpBanner = (RectTransform)lui.Find("Content/LevelUpBanner");
        v.cards = new CardUI[3];
        for (int i = 0; i < 3; i++)
        {
            var c = lui.Find("Content/Card" + i); var b = c.Find("Body");
            v.cards[i] = new CardUI
            {
                root = (RectTransform)c, button = b.Find("Frame").GetComponent<Button>(), frame = b.Find("Frame").GetComponent<Image>(), glow = b.Find("Glow").GetComponent<Image>(),
                icon = b.Find("Icon").GetComponent<Image>(), shine = b.Find("ShineClip/Shine").GetComponent<Image>(),
                title = b.Find("Title").GetComponent<TMP_Text>(), desc = b.Find("Desc").GetComponent<TMP_Text>(), rarity = b.Find("Rarity").GetComponent<TMP_Text>()
            };
        }
        v.cardFrames = new[] { S("UI_Card_Frame_Common"), S("UI_Card_Frame_Rare"), S("UI_Card_Frame_Epic"), S("UI_Card_Frame_Legendary") };

        v.banner = bn.GetComponent<CanvasGroup>();
        v.bannerText = bn.Find("Text").GetComponent<TMP_Text>();

        v.pause = pi.GetComponent<CanvasGroup>(); v.pausePanel = pi.Find("Panel");
        v.resumeButton = pi.Find("Panel/Resume").GetComponent<Button>();
        v.restartButton = pi.Find("Panel/Restart").GetComponent<Button>();
        v.quitButton = pi.Find("Panel/Quit").GetComponent<Button>();
        v.gameOver = gi.GetComponent<CanvasGroup>(); v.gameOverPanel = gi.Find("Panel");
        v.goWave = gi.Find("Panel/Value0").GetComponent<TMP_Text>();
        v.goKills = gi.Find("Panel/Value1").GetComponent<TMP_Text>();
        v.goTime = gi.Find("Panel/Value2").GetComponent<TMP_Text>();
        v.retryButton = gi.Find("Panel/Retry").GetComponent<Button>();
        v.damageNumberPrefab = dn.GetComponent<TMP_Text>();

        v.sfx = root.AddComponent<AudioSource>(); v.sfx.playOnAwake = false; v.sfx.ignoreListenerPause = true;
        v.loop = root.AddComponent<AudioSource>(); v.loop.playOnAwake = false; v.loop.loop = true; v.loop.ignoreListenerPause = true;
        v.loop.clip = A("low_hp_heartbeat_loop");
        v.click = A("ui_click_01"); v.slam1 = A("ui_card_slam_01"); v.slam2 = A("ui_card_slam_02"); v.confirm = A("ui_confirm_01");
        v.back = A("ui_back"); v.pauseClip = A("ui_pause"); v.levelUpClip = A("level_up"); v.waveStart = A("wave_start");

        Save(root, "HUD");
    }
}
