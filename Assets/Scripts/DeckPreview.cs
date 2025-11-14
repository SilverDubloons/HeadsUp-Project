using UnityEngine;
using static Player;

public class DeckPreview : MonoBehaviour
{
	public RectTransform rt;
	
	public Label[] rankQuantitiesLabels;
    public Label[] suitQuantitiesLabels;
	public Label[] cardQuantitiesLabels;
	public Label specialCardQuantitiesLabel;
	public GameObject specialCardObject;
	public GameObject rainbowRowObject;
	public float normalizedMouseOverTime;
	public Vector2 offScreenPosition;
	public Vector2 offScreenHandPosition;
	public Vector2 offScreenCardParentPosition;
	public Vector2 offScreenPlayZonePosition;
	public Vector2 onScreenPosition;
	public Vector2 onScreenHandPosition;
	public Vector2 onScreenCardParentPosition;
	public Vector2 onScreenPlayZonePosition;
	public Vector2 rainbowModifier;
	
	public void PopulateDeckPreview(int[] rankQuantities, int[] suitQuantities, int[] cardQuantities, int specialCardsQuantity)
	{
		for(int i = 0; i < rankQuantities.Length; i++)
		{
			rankQuantitiesLabels[i].ChangeText(rankQuantities[i].ToString());
		}
		for(int i = 0; i < suitQuantities.Length; i++)
		{
			if(suitQuantities[4] == 0)
			{
				suitQuantitiesLabels[i].ChangeText(suitQuantities[i].ToString());
			}
			else
			{
				suitQuantitiesLabels[i].ChangeText($"{suitQuantities[i].ToString()}<color=green>({(suitQuantities[i] + suitQuantities[4]).ToString()})", true);
			}
		}
		for(int i = 0; i < cardQuantities.Length; i++)
		{
			cardQuantitiesLabels[i].ChangeText(cardQuantities[i].ToString());
		}
		if(specialCardsQuantity > 0)
		{
			specialCardObject.gameObject.SetActive(true);
			specialCardQuantitiesLabel.ChangeText(specialCardsQuantity.ToString());
		}
		else
		{
			specialCardObject.gameObject.SetActive(false);
		}
		if(suitQuantities[4] == 0)
		{
			rainbowModifier = new Vector2(0, -18);
			rainbowRowObject.SetActive(false);
			rt.sizeDelta = new Vector2(rt.sizeDelta.x, 122);
		}
		else
		{
			rainbowModifier = Vector2.zero;
			rainbowRowObject.SetActive(true);
			rt.sizeDelta = new Vector2(rt.sizeDelta.x, 140);
		}
	}
	
	public void UpdateNormalizedMouseOverTime(float newValue)
	{
		if(newValue < LocalInterface.instance.epsilon)
		{
			normalizedMouseOverTime = 0;
			rt.anchoredPosition = offScreenPosition + rainbowModifier;
			LocalInterface.instance.localHand.rt.anchoredPosition = offScreenHandPosition;
			LocalInterface.instance.localHand.cardParent.anchoredPosition = offScreenCardParentPosition;
			LocalInterface.instance.localPlayZone.rt.anchoredPosition = offScreenPlayZonePosition;
			return;
		}
		else if(newValue >= 1)
		{
			normalizedMouseOverTime = 1;
			rt.anchoredPosition = onScreenPosition + rainbowModifier;
			LocalInterface.instance.localHand.rt.anchoredPosition = onScreenHandPosition + rainbowModifier;
			LocalInterface.instance.localHand.cardParent.anchoredPosition = onScreenCardParentPosition + rainbowModifier;
			LocalInterface.instance.localPlayZone.rt.anchoredPosition = onScreenPlayZonePosition + rainbowModifier;
			return;
		}
		normalizedMouseOverTime = newValue;
		rt.anchoredPosition = Vector2.Lerp(offScreenPosition, onScreenPosition + rainbowModifier, normalizedMouseOverTime);
		LocalInterface.instance.localHand.rt.anchoredPosition = Vector2.Lerp(offScreenHandPosition, onScreenHandPosition + rainbowModifier, normalizedMouseOverTime);
		LocalInterface.instance.localHand.cardParent.anchoredPosition = Vector2.Lerp(offScreenCardParentPosition, onScreenCardParentPosition + rainbowModifier, normalizedMouseOverTime);
		LocalInterface.instance.localPlayZone.rt.anchoredPosition = Vector2.Lerp(offScreenPlayZonePosition, onScreenPlayZonePosition + rainbowModifier, normalizedMouseOverTime);
	}
}
