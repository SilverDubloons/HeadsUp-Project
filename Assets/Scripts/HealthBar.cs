using UnityEngine;

public class HealthBar : MonoBehaviour
{
	public Label healthLabel;
	public RectTransform fillMaskRT;
	public RectTransform fillRT;
	public float lastMaxHealth;
	public float lastHealth;
	
    public void HealthUpdated(float newHealth, float newMaxHealth)
	{
		healthLabel.ChangeText($"{LocalInterface.instance.ConvertFloatToString(newHealth)}/{LocalInterface.instance.ConvertFloatToString(newMaxHealth)}");
		
		if(lastHealth > newHealth)
		{	// damaged
			
		}
		else
		{	// healed
			
		}
		
		fillMaskRT.sizeDelta = new Vector2(106f * (newHealth / newMaxHealth), 20);
		fillRT.anchoredPosition = new Vector2((106f - 106f * (newHealth / newMaxHealth)) / 2, 0);
		lastHealth = newHealth;
		lastMaxHealth = newMaxHealth;
	}
}
