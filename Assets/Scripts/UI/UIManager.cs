using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public Slider healthBar;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI weaponNameText;

    [Header("Messages")]
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI waveBannerText;

    [Header("Damage Flash")]
    public Image damageFlashImage;

    [Header("Screens")]
    public GameObject pauseMenu;
    public GameObject gameOverScreen;
    public TextMeshProUGUI gameOverScoreText;
    public TextMeshProUGUI finalWaveText;

    [Header("Rarity Colors")]
    public Color colorCommon = Color.white;
    public Color colorUncommon = Color.green;
    public Color colorRare = Color.blue;
    public Color colorEpic = new Color(0.5f, 0f, 1f);
    public Color colorLegendary = Color.yellow;

    private Coroutine _messageRoutine;
    private Coroutine _bannerRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void UpdateHealthBar(float current, float max)
    {
        if (healthBar) healthBar.value = current / max;
        if (healthText) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    public void UpdateAmmo(int current, int max)
    {
        if (ammoText) ammoText.text = $"{current} / {max}";
    }

    public void UpdateWaveText(int wave)
    {
        if (waveText) waveText.text = $"Oleada: {wave}";
    }

    public void UpdateScore(int score)
    {
        if (scoreText) scoreText.text = $"Puntos: {score}";
    }

    public void UpdateWeaponName(string name, WeaponRarity rarity)
    {
        if (weaponNameText) weaponNameText.text = name;
    }

    public void ShowMessage(string msg, float duration = 3f)
    {
        if (_messageRoutine != null) StopCoroutine(_messageRoutine);
        _messageRoutine = StartCoroutine(MessageRoutine(msg, duration));
    }

    IEnumerator MessageRoutine(string msg, float duration)
    {
        if (messageText)
        {
            messageText.text = msg;
            messageText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(duration);
        if (messageText) messageText.gameObject.SetActive(false);
    }

    public void ShowWaveBanner(string text, float duration = 2.5f)
    {
        if (_bannerRoutine != null) StopCoroutine(_bannerRoutine);
        _bannerRoutine = StartCoroutine(BannerRoutine(text, duration));
    }

    IEnumerator BannerRoutine(string text, float duration)
    {
        if (waveBannerText)
        {
            waveBannerText.text = text;
            waveBannerText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(duration);
        if (waveBannerText) waveBannerText.gameObject.SetActive(false);
    }

    public void ShowRarityMessage(string itemName, WeaponRarity rarity)
    {
        string hex = ColorUtility.ToHtmlStringRGB(GetRarityColor(rarity));
        ShowMessage($"<color=#{hex}>[{rarity.ToString().ToUpper()}]</color> {itemName}", 4f);
    }

    public void ShowDamageFlash()
    {
        if (damageFlashImage) StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        if (damageFlashImage == null) yield break;
        damageFlashImage.color = new Color(1, 0, 0, 0.4f);
        yield return new WaitForSeconds(0.1f);
        float t = 0;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            damageFlashImage.color = new Color(1, 0, 0, Mathf.Lerp(0.4f, 0f, t / 0.3f));
            yield return null;
        }
        damageFlashImage.color = Color.clear;
    }

    public void ShowPauseMenu(bool show)
    {
        if (pauseMenu) pauseMenu.SetActive(show);
    }

    public void ShowGameOver()
    {
        if (gameOverScreen) gameOverScreen.SetActive(true);
        if (gameOverScoreText) gameOverScoreText.text = $"Puntos: {ScoreManager.Instance?.Score}";
        if (finalWaveText) finalWaveText.text = $"Oleada {WaveManager.Instance?.currentWave}";
    }

    Color GetRarityColor(WeaponRarity r)
    {
        return r switch
        {
            WeaponRarity.Common => colorCommon,
            WeaponRarity.Uncommon => colorUncommon,
            WeaponRarity.Rare => colorRare,
            WeaponRarity.Epic => colorEpic,
            WeaponRarity.Legendary => colorLegendary,
            _ => Color.white,
        };
    }
}