using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour {

	[SerializeField] private Slider slider;
	[SerializeField] private Gradient gradient;
	[SerializeField] private Image fill;
	[SerializeField] private GameObject boss;
	[SerializeField] private int MaxHealth = 4000;

	void Start() {
		SetMaxHealth(MaxHealth);
	}

	void Update() {
		slider.value = boss.GetComponent<Enemy>().Health;
		fill.color = fill.color = gradient.Evaluate(slider.normalizedValue);
	}

	public void SetMaxHealth(int health) {
		slider.maxValue = health;
		slider.value = health;
		fill.color = gradient.Evaluate(1f);
	}
}
