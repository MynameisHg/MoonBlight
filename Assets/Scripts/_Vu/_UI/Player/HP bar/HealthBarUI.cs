using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class HealthBarUI : ObserverBase<PlayerController>
{

    public Image hp;
    public Image hpFade;

    private Coroutine fadeRoutine;
    public float fadeSpeed = 0.2f;


    protected override void OnStartObserver()
    {
        var health = Owner.GetFeature<PlayerHealth>();
        var stats = Owner.GetFeature<PlayerStats>();

        Owner.GetFeature<PlayerHealth>().OnHealthChanged += UpdateHpBar;
        UpdateHpBar(health.CurrentHealth, stats.MaxHealth);
    }


    protected override void OnDestroyObserver()
    {
        Owner.GetFeature<PlayerHealth>().OnHealthChanged -= UpdateHpBar;
    }

    private void UpdateHpBar(int current, int max)
    {
        hp.fillAmount = (float)current / max;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(HpBarFade());
    }
    IEnumerator HpBarFade()
    {
        while (hpFade.fillAmount != hp.fillAmount)
        {
            hpFade.fillAmount = Mathf.MoveTowards(hpFade.fillAmount, hp.fillAmount, Time.deltaTime * fadeSpeed);
            yield return null;
        }
    }

   
}