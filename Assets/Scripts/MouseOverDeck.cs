using UnityEngine;
using UnityEngine.EventSystems;

public class MouseOverDeck : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	public int[] rankQuantities;
	public int[] suitQuantities;
	public int[] cardQuantities;
	public int specialCardsQuantity;
	bool mouseOver;
	float mouseOverTime;
	
	public void GenerateDeckPreview(Player player, byte loc)
	{
		rankQuantities = new int[13];
		suitQuantities = new int[5];
		cardQuantities = new int[65];
		specialCardsQuantity = 0;
		for(int i = 0; i < player.deck.Count; i++)
		{
			if(player.deck[i].location == loc)
			{
				if(player.deck[i].specialCardNumber == 255)
				{
					rankQuantities[player.deck[i].rank]++;
					suitQuantities[player.deck[i].suit]++;
					cardQuantities[player.deck[i].suit * 13 + player.deck[i].rank]++;
				}
				else
				{
					specialCardsQuantity++;
				}
			}
		}
	}
	
	public void OnPointerEnter(PointerEventData pointerEventData)
    {
		LocalInterface.instance.deckPreview.PopulateDeckPreview(rankQuantities, suitQuantities, cardQuantities, specialCardsQuantity);
		mouseOver = true;
	}
	
	public void OnPointerExit(PointerEventData pointerEventData)
	{
		mouseOver = false;
	}
	
	void Update()
	{
		if(mouseOver && mouseOverTime < 1f && LocalInterface.instance.gameManager.showdownStage == -1)
		{
			mouseOverTime += Time.deltaTime * 4;
			LocalInterface.instance.deckPreview.UpdateNormalizedMouseOverTime(mouseOverTime);
		}
		else if(!mouseOver && mouseOverTime > 0)
		{
			mouseOverTime -= Time.deltaTime * 4;
			LocalInterface.instance.deckPreview.UpdateNormalizedMouseOverTime(mouseOverTime);
		}
	}
}
