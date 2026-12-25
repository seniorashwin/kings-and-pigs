using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Sprite barSprite;
    [SerializeField] private Sprite heartSprite;
    [SerializeField] private Vector2 screenOffset = new Vector2(8f, -8f);

    PlayerHealth health;
    Canvas canvas;
    Image[] hearts;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        BuildUI();
    }

    void OnEnable()
    {
        if (health != null) health.OnHealthChanged += Refresh;
        if (health != null) Refresh(health.CurrentHealth, health.MaxHealth);
    }

    void OnDisable()
    {
        if (health != null) health.OnHealthChanged -= Refresh;
    }

    void OnDestroy()
    {
        if (canvas != null) Destroy(canvas.gameObject);
    }

    void BuildUI()
    {
        if (health == null || barSprite == null || heartSprite == null) return;

        GameObject canvasGo = new GameObject("HealthBar", typeof(RectTransform));
        canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvas.pixelPerfect = true;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(320f, 180f);

        GameObject barGo = new GameObject("Bar", typeof(RectTransform), typeof(Image));
        RectTransform barRect = (RectTransform)barGo.transform;
        barRect.SetParent(canvasGo.transform, false);
        barRect.anchorMin = barRect.anchorMax = new Vector2(0f, 1f);
        barRect.pivot = new Vector2(0f, 1f);
        barRect.anchoredPosition = screenOffset;
        barRect.sizeDelta = barSprite.rect.size;

        Image barImage = barGo.GetComponent<Image>();
        barImage.sprite = barSprite;
        barImage.raycastTarget = false;

        int count = Mathf.Max(1, health.MaxHealth);
        hearts = new Image[count];
        for (int i = 0; i < count; i++)
        {
            GameObject heartGo = new GameObject("Heart" + i, typeof(RectTransform), typeof(Image));
            RectTransform heartRect = (RectTransform)heartGo.transform;
            heartRect.SetParent(barRect, false);
            heartRect.anchorMin = heartRect.anchorMax = Vector2.zero;
            heartRect.pivot = new Vector2(0.5f, 0.5f);
            // Live Bar heart slots are 11px apart, centered at (21.5, 16.5) from the bar bottom-left
            heartRect.anchoredPosition = new Vector2(21.5f + i * 11f, 16.5f);
            heartRect.sizeDelta = heartSprite.rect.size;

            Image heartImage = heartGo.GetComponent<Image>();
            heartImage.sprite = heartSprite;
            heartImage.raycastTarget = false;
            hearts[i] = heartImage;
        }
    }

    void Refresh(int currentHealth, int maxHealth)
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
            if (hearts[i] != null) hearts[i].enabled = i < currentHealth;
    }
}
