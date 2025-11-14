using UnityEngine;
using UnityEngine.UI;

public class GameplayHelper : MonoBehaviour
{
    public int baseHandSize;
	public int baseDiscards;
	public int maxDeckSize;
	public int startingMoney;
	public int baseMaxCardsDiscardedAtOnce;
	public int baseCardsNeededToMakeAFlush;
	public int baseCardsNeededToMakeAStraight;
	public int baseCardsNeededToMakeAStraightFlush;
	public string[] handNames;
	public float[] baseValuesOfHands;
	public float[] baseMultipliersOfHands;
	
	public Label localPlayerDeckSizeLabel;
	public Label localPlayerDiscardPileSizeLabel;
	public Label opponentDeckSizeLabel;
	public Label opponentDiscardPileSizeLabel;
	
	public Image localPlayerDeckCardback;
	public Image localPlayerDiscardPileCardback;
	public Image opponentDeckCardback;
	public Image opponentDiscardPileCardback;
	
	public byte[] GetRandomizedByteArray(int size)
	{
		byte[] randomizedByteArray = new byte[size];
		for(int i = 0; i < size; i++)
		{
			randomizedByteArray[i] = (byte)i;
		}
		for(int i = 0; i < size; i++)
		{
			int r = UnityEngine.Random.Range(0, i + 1);
			byte temp = randomizedByteArray[i];
			randomizedByteArray[i] = randomizedByteArray[r];
			randomizedByteArray[r] = temp;
		}
		return randomizedByteArray;
	}
}