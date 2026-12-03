using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Rarity { Common, Rare, Epic, Legendary }

[Serializable] public struct CardData { public string title, description; public Sprite icon; public Rarity rarity; }
[Serializable] public class CardUI { public RectTransform root; public Button button; public Image frame, glow, icon, shine; public TMP_Text title, desc, rarity; }
[Serializable] public class SlotUI { public Button button; public Image frame, icon, cooldown, lockIcon; }

// Single view for the whole HUD; gameplay only calls the public methods.
// Every tween uses unscaled time so the UI keeps animating while Time.timeScale = 0.
public class HudView : MonoBehaviour
{
    static readonly Color[] RarityColor = { Hex("9FB3B8"), Hex("3FA9FF"), Hex("C04BFF"), Hex("FFB21A") };
    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
    static void Fill(Image i, float v) => i.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(v), 1);

    [Header("HP")] public RectTransform hpBar; public Image hpFill, hpChip; public TMP_Text hpText;
    [Header("XP / wave")] public Image xpFill; public TMP_Text levelText, waveText;
    [Header("Boss")] public CanvasGroup boss; public TMP_Text bossName; public Image bossFill, bossChip;
    [Header("FX")] public Image damageVignette, lowHpVignette; public RectTransform fxRoot; public TMP_Text damageNumberPrefab;
    [Header("Weapons")] public SlotUI[] slots; public Sprite slotNormal, slotSelected, slotLocked;
    [Header("Level up")] public CanvasGroup levelUp; public RectTransform levelUpContent, levelUpBanner; public CardUI[] cards; public Sprite[] cardFrames;
    [Header("Banner")] public CanvasGroup banner; public TMP_Text bannerText;
    [Header("Menus")] public CanvasGroup pause, gameOver; public Transform pausePanel, gameOverPanel; public TMP_Text goWave, goKills, goTime;
    public Button pauseButton, resumeButton, restartButton, quitButton, retryButton;
    [Header("Audio")] public AudioSource sfx, loop; // loop = low-HP heartbeat
    public AudioClip click, slam1, slam2, confirm, back, pauseClip, levelUpClip, waveStart;

    public Action<int> onWeaponSelected;
    public Action onPause, onResume, onRestart, onQuit, onRetry;

    float hp = 1;
    int level, slam;
    bool low;
    Tween hpChipT, bossChipT, xpT, lowT, bannerT;
    Vector2 bannerPos, bossPos;
    Vector2[] cardPos;

    void Awake()
    {
        bannerPos = ((RectTransform)banner.transform).anchoredPosition;
        bossPos = ((RectTransform)boss.transform).anchoredPosition;
        cardPos = new Vector2[cards.Length];
        for (int i = 0; i < cards.Length; i++) cardPos[i] = cards[i].root.anchoredPosition;

        for (int i = 0; i < slots.Length; i++)
        {
            int k = i;
            slots[i].button.onClick.AddListener(() =>
            {
                if (slots[k].lockIcon.gameObject.activeSelf) { Play(back); return; }
                SetWeapon(k);
                onWeaponSelected?.Invoke(k);
            });
        }
        pauseButton.onClick.AddListener(() => { ShowPause(); onPause?.Invoke(); });
        resumeButton.onClick.AddListener(() => { Hide(pause); Play(back); onResume?.Invoke(); });
        restartButton.onClick.AddListener(() => { Play(confirm); onRestart?.Invoke(); });
        quitButton.onClick.AddListener(() => { Play(back); onQuit?.Invoke(); });
        retryButton.onClick.AddListener(() => { Play(confirm); onRetry?.Invoke(); });
    }

    void Play(AudioClip c) { if (c) sfx.PlayOneShot(c); }

    void Show(CanvasGroup g, Transform pop)
    {
        g.gameObject.SetActive(true);
        g.alpha = 0;
        g.DOFade(1, 0.2f).SetUpdate(true);
        pop.localScale = Vector3.one * 0.85f;
        pop.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    void Hide(CanvasGroup g) => g.DOFade(0, 0.15f).SetUpdate(true).OnComplete(() => g.gameObject.SetActive(false));

    // Chip = trailing white bar that catches up after a short delay when the value drops.
    static Tween Chip(Image chip, Tween old, float v)
    {
        old?.Kill();
        if (v >= chip.rectTransform.anchorMax.x) { Fill(chip, v); return null; }
        return DOTween.To(() => chip.rectTransform.anchorMax.x, x => Fill(chip, x), v, 0.5f)
            .SetDelay(0.45f).SetEase(Ease.OutCubic).SetUpdate(true);
    }

    public void SetHP(int cur, int max)
    {
        float v = max > 0 ? Mathf.Clamp01((float)cur / max) : 0;
        hpText.text = cur + "/" + max;
        hpFill.color = Color.HSVToRGB(0.4f * Mathf.InverseLerp(0.1f, 0.6f, v), 0.85f, 1f); // red -> green
        Fill(hpFill, v);
        if (v < hp) FlashDamage();
        hpChipT = Chip(hpChip, hpChipT, v);
        hp = v;
        SetLowHp(v > 0 && v < 0.25f);
    }

    void SetLowHp(bool on)
    {
        if (on == low) return;
        low = on;
        lowT?.Kill();
        if (on)
        {
            lowHpVignette.color = new Color(1, 1, 1, 0.25f);
            lowT = lowHpVignette.DOFade(0.9f, 0.45f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);
            loop.Play();
        }
        else
        {
            lowT = lowHpVignette.DOFade(0, 0.3f).SetUpdate(true);
            loop.Stop();
        }
    }

    public void FlashDamage()
    {
        damageVignette.DOKill();
        damageVignette.color = Color.white;
        damageVignette.DOFade(0, 0.5f).SetUpdate(true);
        hpBar.DOComplete();
        hpBar.DOPunchScale(Vector3.one * 0.06f, 0.25f, 10).SetUpdate(true);
    }

    public void SetXP(float value01, int lvl)
    {
        levelText.text = "LV " + lvl;
        if (lvl != level) levelText.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f).SetUpdate(true);
        level = lvl;
        xpT?.Kill();
        xpT = DOTween.To(() => xpFill.rectTransform.anchorMax.x, x => Fill(xpFill, x), Mathf.Clamp01(value01), 0.3f).SetUpdate(true);
    }

    public void SetWave(int n)
    {
        waveText.text = "WAVE " + n;
        waveText.transform.DOComplete();
        waveText.transform.DOPunchScale(Vector3.one * 0.25f, 0.35f).SetUpdate(true);
    }

    public void ShowBoss(string bossTitle)
    {
        bossName.text = bossTitle;
        Fill(bossFill, 1);
        Fill(bossChip, 1);
        boss.gameObject.SetActive(true);
        boss.DOKill();
        boss.alpha = 0;
        boss.DOFade(1, 0.3f).SetUpdate(true);
        var rt = (RectTransform)boss.transform;
        rt.anchoredPosition = bossPos + Vector2.up * 60;
        rt.DOAnchorPos(bossPos, 0.4f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void SetBossHP(float value01)
    {
        Fill(bossFill, value01);
        bossChipT = Chip(bossChip, bossChipT, value01);
    }

    public void HideBoss()
    {
        boss.DOKill();
        boss.DOFade(0, 0.3f).SetUpdate(true).OnComplete(() => boss.gameObject.SetActive(false));
    }

    public void ShowBanner(string text)
    {
        var rt = (RectTransform)banner.transform;
        bannerT?.Kill();
        bannerText.text = text;
        banner.gameObject.SetActive(true);
        banner.alpha = 0;
        rt.anchoredPosition = bannerPos;
        rt.localScale = Vector3.one * 1.8f;
        bannerT = DOTween.Sequence().SetUpdate(true)
            .Join(banner.DOFade(1, 0.12f))
            .Join(rt.DOScale(1, 0.3f).SetEase(Ease.OutBack))
            .AppendInterval(1.3f)
            .Append(rt.DOAnchorPosX(bannerPos.x + 1500, 0.35f).SetEase(Ease.InBack))
            .Join(banner.DOFade(0, 0.35f))
            .OnComplete(() => banner.gameObject.SetActive(false));
        Play(waveStart);
    }

    public void ShowLevelUp(CardData[] data, Action<int> onPicked)
    {
        levelUp.gameObject.SetActive(true);
        levelUpContent.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)transform).rect.height / 1080f); // ultra-wide phones have a shorter canvas
        levelUp.DOKill();
        levelUp.alpha = 0;
        levelUp.DOFade(1, 0.2f).SetUpdate(true);
        levelUpBanner.DOComplete();
        levelUpBanner.DOPunchScale(Vector3.one * 0.25f, 0.4f, 6).SetUpdate(true);
        Play(levelUpClip);

        for (int i = 0; i < cards.Length; i++)
        {
            var c = cards[i];
            DOTween.Kill(c.root);
            c.root.gameObject.SetActive(i < data.Length);
            if (i >= data.Length) continue;

            int k = i;
            var d = data[i];
            var col = RarityColor[(int)d.rarity];
            c.frame.sprite = cardFrames[(int)d.rarity];
            c.icon.sprite = d.icon;
            c.title.text = d.title.ToUpper();
            c.desc.text = d.description;
            c.rarity.text = d.rarity.ToString().ToUpper();
            c.rarity.color = col;
            c.glow.color = new Color(col.r, col.g, col.b, 0.35f);
            c.shine.color = new Color(1, 1, 1, 0.5f);
            c.shine.rectTransform.anchoredPosition = new Vector2(-320, 0);
            c.button.interactable = false;
            c.button.onClick.RemoveAllListeners();
            c.button.onClick.AddListener(() => Pick(k, onPicked));
            c.root.anchoredPosition = cardPos[i] + Vector2.down * 900;
            c.root.localScale = Vector3.one * 0.85f;

            DOTween.Sequence().SetUpdate(true).SetId(c.root)
                .AppendInterval(0.25f + 0.18f * i)
                .Append(c.root.DOAnchorPos(cardPos[i], 0.5f).SetEase(Ease.OutBack, 1.4f))
                .Join(c.root.DOScale(1, 0.5f).SetEase(Ease.OutBack))
                .InsertCallback(0.25f + 0.18f * i + 0.3f, () => Play(slam++ % 2 == 0 ? slam1 : slam2))
                .AppendCallback(() => Idle(c, d.rarity));
        }
    }

    void Idle(CardUI c, Rarity r)
    {
        c.button.interactable = true;
        if (r >= Rarity.Epic)
            c.glow.DOFade(1, 0.8f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true).SetId(c.root);
        DOTween.Sequence().SetUpdate(true).SetId(c.root)
            .Append(c.shine.rectTransform.DOAnchorPosX(320, 0.7f).SetEase(Ease.InOutSine))
            .AppendInterval(2.2f).SetLoops(-1);
    }

    void Pick(int i, Action<int> onPicked)
    {
        foreach (var c in cards) { DOTween.Kill(c.root); c.button.interactable = false; }
        Play(confirm);
        var root = cards[i].root;
        root.localScale = Vector3.one;
        DOTween.Sequence().SetUpdate(true)
            .Append(root.DOPunchScale(Vector3.one * 0.15f, 0.25f, 8))
            .Append(levelUp.DOFade(0, 0.2f))
            .OnComplete(() => { levelUp.gameObject.SetActive(false); onPicked?.Invoke(i); });
    }

    public void SetWeapon(int index)
    {
        for (int i = 0; i < slots.Length; i++)
            if (!slots[i].lockIcon.gameObject.activeSelf) slots[i].frame.sprite = i == index ? slotSelected : slotNormal;
        var t = slots[index].button.transform;
        t.DOComplete();
        t.DOPunchScale(Vector3.one * 0.2f, 0.25f, 8).SetUpdate(true);
        Play(click);
    }

    public void SetWeaponLocked(int index, bool locked)
    {
        var s = slots[index];
        s.lockIcon.gameObject.SetActive(locked);
        s.frame.sprite = locked ? slotLocked : slotNormal;
        s.icon.color = locked ? new Color(1, 1, 1, 0.35f) : Color.white;
    }

    public void SetCooldown(int index, float remaining01) => slots[index].cooldown.fillAmount = remaining01;

    public void ShowDamageNumber(Vector3 worldPos, int amount, bool crit)
    {
        var cam = Camera.main;
        if (!cam) return;
        var sp = cam.WorldToScreenPoint(worldPos);
        if (sp.z < 0) return;
        var t = Instantiate(damageNumberPrefab, fxRoot); // no pooling yet; fine for tens per second
        var rt = (RectTransform)t.transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(fxRoot, sp, null, out var p);
        p.x += UnityEngine.Random.Range(-30f, 30f);
        rt.anchoredPosition = p;
        rt.localScale = Vector3.zero;
        t.text = amount.ToString();
        t.fontSize = crit ? 76 : 46;
        t.color = crit ? Hex("FF7A1A") : Hex("E8F4F6");
        float s = crit ? 1.25f : 1;
        DOTween.Sequence().SetUpdate(true)
            .Append(rt.DOScale(s, 0.15f).SetEase(Ease.OutBack))
            .Join(rt.DOAnchorPosY(p.y + 130, 0.9f).SetEase(Ease.OutCubic))
            .Insert(0.5f, t.DOFade(0, 0.4f))
            .OnComplete(() => Destroy(t.gameObject));
    }

    public void ShowPause() { Play(pauseClip); Show(pause, pausePanel); }

    public void ShowGameOver(int wave, int kills, float seconds)
    {
        goWave.text = wave.ToString();
        goKills.text = kills.ToString();
        goTime.text = (int)seconds / 60 + ":" + ((int)seconds % 60).ToString("00");
        Show(gameOver, gameOverPanel);
    }
}
