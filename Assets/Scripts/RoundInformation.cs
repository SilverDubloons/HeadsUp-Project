using UnityEngine;
using UnityEngine.UI;
using Fusion;

public class RoundInformation : MonoBehaviour
{
    public Image[] roundSuits;
	public RectTransform[] roundSuitsRTs;
	public Image[] roundLights;
	public Label roundNumberLabel;
	
	public Color currentRoundColor;
	public Color futureRoundColor;
	public Color wonRoundColor;
	public Color lostRoundColor;
	public Color tiedRoundColor;
	
	public void StartNewRound(int roundNumber, byte[] roundSuitsByteArray)
	{
		roundNumberLabel.ChangeText($"{roundNumber}");
		for(int i = 0; i < 3; i++)
		{
			roundLights[i].color = futureRoundColor;
			roundSuits[i].sprite = LocalInterface.instance.localHand.bigSuitSprites[roundSuitsByteArray[i]];
			roundSuitsRTs[i].sizeDelta = new Vector2(LocalInterface.instance.localHand.bigSuitSprites[roundSuitsByteArray[i]].rect.width, LocalInterface.instance.localHand.bigSuitSprites[roundSuitsByteArray[i]].rect.height);
			roundSuits[i].color = LocalInterface.instance.suitColors[roundSuitsByteArray[i]];
		}
	}
	
	public Color GetRelevantColorForHand(int handNumber)
	{
		int winningPlayer = LocalInterface.instance.gameManager.handWinners[handNumber];
		if(winningPlayer == 0)
		{
			return tiedRoundColor;
		}
		if((winningPlayer == 1 && LocalInterface.instance.gameManager.player1NO.GetComponent<Player>() == LocalInterface.instance.localPlayZone.player) || (winningPlayer == 2 && LocalInterface.instance.gameManager.player2NO.GetComponent<Player>() == LocalInterface.instance.localPlayZone.player))
		{
			return wonRoundColor;
		}
		else
		{
			return lostRoundColor;
		}
	}
	
	public void ChangeRoundLight(int handNumber)
	{
		roundLights[handNumber].color = GetRelevantColorForHand(handNumber);
	}
	
	public void ChangeRoundLights(int handNumber)
	{
		switch(handNumber)
		{
			case -1:	// when new round starts, at shop phase
				roundLights[0].color = futureRoundColor;
				roundLights[1].color = futureRoundColor;
				roundLights[2].color = futureRoundColor;
				break;
			case 0:
				roundLights[0].color = currentRoundColor;
				roundLights[1].color = futureRoundColor;
				roundLights[2].color = futureRoundColor;
				break;
			case 1:
				roundLights[0].color = GetRelevantColorForHand(0);
				roundLights[1].color = currentRoundColor;
				roundLights[2].color = futureRoundColor;
				break;
			case 2:
				roundLights[0].color = GetRelevantColorForHand(0);
				roundLights[1].color = GetRelevantColorForHand(1);
				roundLights[2].color = currentRoundColor;
				break;
			case 3:	// post hand being declared, before shop phase
				roundLights[0].color = GetRelevantColorForHand(0);
				roundLights[1].color = GetRelevantColorForHand(1);
				roundLights[2].color = GetRelevantColorForHand(2);
				break;
		}
	}
}
