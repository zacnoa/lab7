using System;
using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(1f)] private float totalLife = 30f;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Collider finishTrigger;
    [SerializeField] private Collider[] damageTriggers;

    private const float ObstacleDamage = 10f;
    private const float FallLimit = -8f;

    private float health;
    private bool roundEnded;
    private float previousTimeScale;

    private void Start()
    {
        health = totalLife;
        healthBar.maxValue = totalLife;
        healthBar.value = health;

        var finishRenderer = finishTrigger.GetComponent<Renderer>();
        var finishAppearance = new MaterialPropertyBlock();
        finishAppearance.SetColor("_BaseColor", new Color(0.10f, 0.85f, 0.38f));
        finishAppearance.SetColor("_Color", new Color(0.10f, 0.85f, 0.38f));
        finishRenderer.SetPropertyBlock(finishAppearance);
    }

    private void Update()
    {
        if (!roundEnded && transform.position.y < FallLimit)
            TakeDamage(health);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (roundEnded)
            return;

        if (other == finishTrigger)
            EndRound("You Win!");
        else if (Array.IndexOf(damageTriggers, other) >= 0)
            TakeDamage(ObstacleDamage);
    }

    private void TakeDamage(float amount)
    {
        health = Mathf.Max(0f, health - amount);
        healthBar.value = health;

        if (health == 0f)
            EndRound("Game Over");
    }

    private void EndRound(string message)
    {
        roundEnded = true;
        GetComponent<ThirdPersonController>().enabled = false;
        GetComponent<StarterAssetsInputs>().cursorLocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        ShowResult(message);
    }

    private void OnDestroy()
    {
        if (roundEnded)
            Time.timeScale = previousTimeScale;
    }

    private void ShowResult(string message)
    {
        var canvas = new GameObject("Round Result", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        var overlay = canvas.GetComponent<Canvas>();
        overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        overlay.sortingOrder = 10;

        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 540f);
        scaler.matchWidthOrHeight = 0.5f;

        var backdrop = CreateImage("Backdrop", canvas.transform, new Color(0.04f, 0.06f, 0.09f, 0.84f));
        backdrop.rectTransform.anchorMin = Vector2.zero;
        backdrop.rectTransform.anchorMax = Vector2.one;
        backdrop.rectTransform.offsetMin = Vector2.zero;
        backdrop.rectTransform.offsetMax = Vector2.zero;

        var card = CreateImage("Result Card", backdrop.transform, new Color(0.10f, 0.15f, 0.21f));
        card.rectTransform.sizeDelta = new Vector2(320f, 174f);

        var heading = CreateLabel(message, card.transform, 36, Color.white);
        heading.rectTransform.sizeDelta = new Vector2(300f, 56f);
        heading.rectTransform.anchoredPosition = new Vector2(0f, 34f);

        var buttonBackground = CreateImage("Try Again", card.transform, new Color(0.42f, 0.90f, 0.63f));
        buttonBackground.rectTransform.sizeDelta = new Vector2(184f, 46f);
        buttonBackground.rectTransform.anchoredPosition = new Vector2(0f, -39f);

        var button = buttonBackground.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonBackground;
        button.onClick.AddListener(RestartScene);

        var label = CreateLabel("Try Again", button.transform, 22, new Color(0.04f, 0.12f, 0.10f));
        label.rectTransform.sizeDelta = buttonBackground.rectTransform.sizeDelta;
        button.Select();
    }

    private void RestartScene()
    {
        Time.timeScale = previousTimeScale;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        return image;
    }

    private static Text CreateLabel(string value, Transform parent, int size, Color color)
    {
        var label = new GameObject(value, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(parent, false);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontStyle = FontStyle.Bold;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }
}
