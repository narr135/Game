using UnityEngine;
using UnityEngine.UI;

public abstract class HealthBarUI : MonoBehaviour
{
    public Image HealthBar;
    public float curHealth;

    protected abstract float CurrentHealth { get; }
    protected abstract float MaxHealth { get; }

    protected virtual void Start()
    {
        if (HealthBar == null)
            HealthBar = GetComponent<Image>();
    }

    protected virtual void Update()
    {
        curHealth = CurrentHealth;

        if (HealthBar != null && MaxHealth > 0f)
            HealthBar.fillAmount = Mathf.Clamp01(curHealth / MaxHealth);
    }
}
