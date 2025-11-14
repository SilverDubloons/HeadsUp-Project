using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Player;

public class PlayZone : MonoBehaviour, IPointerClickHandler
{
	public RectTransform rt;
	
	public bool locked;
    public DropZone[] standardDropZones;
    public DropZone[] specialCardDropZones;
	public Image[] standardDropZoneXImages;
	public MovingButton lockHandButton;
	public Image lockHandButtonGraphic;
	public RectTransform lockHandButtonGraphicRT;
	public Sprite lockedSprite;
	public Sprite unlockedSprite;
	public Label handNameLabel;
	public Player player;
	public HandPower handPower;
	public GameObject specialCardGO;
	public RectTransform specialCardsRT;
	public RectTransform standardCardsRT;
	
	public void LockHandClicked()
	{
		ChangeLockStatus(true);
		CheckIfRecallButtonShouldBeActive();
		LocalInterface.instance.localHand.SelectedCardsUpdated();
		List<byte> lockedInCardIndices = new List<byte>();
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].cardPlaced)
			{
				standardDropZones[i].placedLocalCard.canMove = false;
				lockedInCardIndices.Add(standardDropZones[i].placedLocalCard.playerDeckIndex);
			}
		}
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(specialCardDropZones[i].cardPlaced)
			{
				specialCardDropZones[i].placedLocalCard.canMove = false;
				lockedInCardIndices.Add(specialCardDropZones[i].placedLocalCard.playerDeckIndex);
			}
		}
		byte[] lockInCardIndicesArray = lockedInCardIndices.ToArray();
		player.ChangeHandLockedInRpc(true, lockInCardIndicesArray);
	}
	
	public void ChangeLockStatus(bool isLocked)
	{
		if(player != LocalInterface.instance.gameManager.GetPlayer())
		{
			isLocked = true;
		}
		locked = isLocked;
		lockHandButton.ChangeDisabled(locked);
		if(locked)
		{
			lockHandButtonGraphic.sprite = lockedSprite;
			lockHandButtonGraphicRT.sizeDelta = new Vector2(lockedSprite.rect.width, lockedSprite.rect.height);
		}
		else
		{
			lockHandButtonGraphic.sprite = unlockedSprite;
			lockHandButtonGraphicRT.sizeDelta = new Vector2(unlockedSprite.rect.width, unlockedSprite.rect.height);
		}
	}
	
	public void HandUpdated()
	{
		// CheckIfRecallButtonShouldBeActive();
		List<LocalCard> cardsInPlayZone = new List<LocalCard>();
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].cardPlaced)
			{
				cardsInPlayZone.Add(standardDropZones[i].placedLocalCard);
			}
		}
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(specialCardDropZones[i].cardPlaced)
			{
				cardsInPlayZone.Add(specialCardDropZones[i].placedLocalCard);
			}
		}
		if(cardsInPlayZone.Count > 0)
		{
			if(player == LocalInterface.instance.gameManager.GetPlayer())
			{
				lockHandButton.ChangeDisabled(false);
			}
			LocalInterface.instance.localHand.recallButton.ChangeDisabled(false);
			List<Card> standardCardsInHand = new List<Card>();
			for(int i = 0; i < cardsInPlayZone.Count; i++)
			{
				if(!cardsInPlayZone[i].isSpecialCard)
				{
					standardCardsInHand.Add(player.deck[cardsInPlayZone[i].playerDeckIndex]);
				}
			}
			LocalInterface.instance.handEvaluation.EvaluateHand(standardCardsInHand, this, false);
		}
		else
		{
			lockHandButton.ChangeDisabled(true);
			LocalInterface.instance.localHand.recallButton.ChangeDisabled(true);
			handNameLabel.ChangeText(string.Empty);
			handPower.ClearHandPowerLabels();
		}
	}
	
	public void CheckIfRecallButtonShouldBeActive()
	{
		if(GetNumberOfPlacedCards() > 0 && !locked)
		{
			LocalInterface.instance.localHand.recallButton.ChangeDisabled(false);
		}
		else
		{
			LocalInterface.instance.localHand.recallButton.ChangeDisabled(true);
		}
	}
	
	public int GetNumberOfPlacedCards()
	{
		int numberOfPlacedCards = 0;
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].cardPlaced)
			{
				numberOfPlacedCards++;
			}
		}
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(specialCardDropZones[i].cardPlaced)
			{
				numberOfPlacedCards++;
			}
		}
		return numberOfPlacedCards;
	}
	
	public int GetNumberOfEmptyStandardDropZones()
	{
		int emptyStandardDropZones = 0;
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].gameObject.activeSelf && !standardDropZones[i].cardPlaced)
			{
				emptyStandardDropZones++;
			}
		}
		return emptyStandardDropZones;
	}
	
	public int GetNumberOfEmptySpecialCardDropZones()
	{
		int emptySpecialCardDropZones = 0;
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(specialCardDropZones[i].gameObject.activeSelf && !specialCardDropZones[i].cardPlaced)
			{
				emptySpecialCardDropZones++;
			}
		}
		return emptySpecialCardDropZones;
	}
	
	public List<DropZone> GetEmptyDropZones(DropZone[] dropzoneArray)
	{
		List<DropZone> emptyDropZones = new List<DropZone>();
		for(int i = 0; i < dropzoneArray.Length; i++)
		{
			if(!dropzoneArray[i].cardPlaced)
			{
				emptyDropZones.Add(dropzoneArray[i]);
			}
		}
		return emptyDropZones;
	}
	
	public int GetNumberOfStandardCards()
	{
		int numberOfStandardCards = 0;
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].cardPlaced)
			{
				if(!standardDropZones[i].placedLocalCard.isSpecialCard)
				{
					numberOfStandardCards++;
				}
			}
		}
		return numberOfStandardCards;
	}
	
	public void OnPointerClick(PointerEventData pointerEventData)
	{
		LocalInterface.instance.localHand.PlaySelectedClicked();
	}
	
	public void HandEvaluated(List<Card> cardsUsed, bool evaluatingOnlyCardsUsed, bool[] handsContained, bool isRoyalFlush = false)
	{
		if(cardsUsed != null)
		{
			if(GetNumberOfStandardCards() > cardsUsed.Count && !evaluatingOnlyCardsUsed && player.GetNumberOfBaublesOwnedByTag("UseAllCardsInPlayZone") == 0)
			{
				LocalInterface.instance.handEvaluation.EvaluateHand(cardsUsed, this, true);
				return;
			}
		}
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			standardDropZoneXImages[i].gameObject.SetActive(true);
			if(standardDropZones[i].cardPlaced)
			{
				if(!standardDropZones[i].placedLocalCard.isSpecialCard)
				{
					for(int j = 0; j < cardsUsed.Count; j++)
					{
						if(standardDropZones[i].placedLocalCard.id == cardsUsed[j].id)
						{
							standardDropZoneXImages[i].gameObject.SetActive(false);
							break;
						}
					}
				}
				else
				{
					standardDropZoneXImages[i].gameObject.SetActive(false);
				}
			}
			else
			{
				standardDropZoneXImages[i].gameObject.SetActive(false);
			}
		}
		int handTier = -1;
		for(int i = 17; i >= 0; i--)
		{
			if(handsContained[i])
			{
				handTier = i;
				handNameLabel.ChangeText(LocalInterface.instance.gameplayHelper.handNames[i]);
				break;
			}
		}
		float[] baseValue = new float[4];
		float[] multiplier = new float[4];
		if(handTier >= 0)
		{
			for(int i = 0; i < cardsUsed.Count; i++)
			{
				for(int j = 0; j < 4; j++)
				{
					baseValue[j] += cardsUsed[i].baseValue[j];
					multiplier[j] += cardsUsed[i].multiplier[j];
				}
			}
			string handTierString = handTier.ToString();
			if(handTier < 10)
			{
				handTierString = $"0{handTier.ToString()}"; 
			}
			for(int i = 0; i < handsContained.Length; i++)
			{
				if(handsContained[i])
				{
					for(int j = 0; j < 4; j++)
					{
						baseValue[j] += LocalInterface.instance.gameplayHelper.baseValuesOfHands[i];
						baseValue[j] += player.GetBaubleImpactByTag($"Hand{handTierString}Power");
						multiplier[j] += LocalInterface.instance.gameplayHelper.baseMultipliersOfHands[i];
						multiplier[j] += player.GetBaubleImpact2ByTag($"Hand{handTierString}Power");
					}
				}
			}
		}
		Debug.Log($"HandEvaluated playerName = {player.playerName} LocalInterface.instance.fusionInterface.localPlayerRef = {LocalInterface.instance.fusionInterface.localPlayerRef.ToString()}");
		
		if(player == LocalInterface.instance.gameManager.GetPlayer())
		{
			player.UpdateHandPowerRpc(baseValue, multiplier);
		}
		handPower.UpdateHandPowerLabels(baseValue, multiplier);
	}
	
	public void ResizePlayZone()
	{
		int numberOfStandardDropZones = 5 + player.GetBaubleImpactByTag("IncreaseStandardCardDropZoneCount");
		int numberOfSpecialCardDropZones = 1 + player.GetBaubleImpactByTag("IncreaseSpecialCardDropZoneCount") + (player.playerHasAddedSpecialCard ? 0 : -1);
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(i < numberOfStandardDropZones)
			{
				standardDropZones[i].gameObject.SetActive(true);
			}
			else
			{
				standardDropZones[i].gameObject.SetActive(false);
			}
		}
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(i < numberOfSpecialCardDropZones)
			{
				specialCardDropZones[i].gameObject.SetActive(true);
			}
			else
			{
				specialCardDropZones[i].gameObject.SetActive(false);
			}
		}
		if(numberOfSpecialCardDropZones <= 0)
		{
			specialCardGO.SetActive(false);
		}
		else
		{
			specialCardGO.SetActive(true);
			specialCardsRT.sizeDelta = new Vector2(4 + 48 * numberOfSpecialCardDropZones, specialCardsRT.sizeDelta.y);
		}
		standardCardsRT.sizeDelta = new Vector2(64 + 48 * numberOfStandardDropZones, standardCardsRT.sizeDelta.y);
	}
	
	public void SpawnOpponentsHand(byte[] lockedInCardIndicesArray)
	{
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			for(int j = standardDropZones[i].transform.childCount - 1; j >= 0; j--)
			{
				Destroy(standardDropZones[i].transform.GetChild(j).gameObject);
				standardDropZones[i].CardRemoved();
			}
		}
		int standardDropZoneIndex = 0;
		int specialCardDropZoneIndex = 0;
		int numberOfSpecialDropZones = GetNumberOfEmptySpecialCardDropZones();
		for(int i = 0; i < lockedInCardIndicesArray.Length; i++)
		{
			if(player.deck[lockedInCardIndicesArray[i]].specialCardNumber == 255 || specialCardDropZoneIndex >= numberOfSpecialDropZones)
			{
				LocalCard newCard = LocalInterface.instance.localHand.SpawnCard(player.deck[lockedInCardIndicesArray[i]], lockedInCardIndicesArray[i], Vector2.zero, standardDropZones[standardDropZoneIndex].transform, false);
				standardDropZones[standardDropZoneIndex].CardPlaced(newCard);
				standardDropZoneIndex++;
			}
			else
			{
				LocalCard newCard = LocalInterface.instance.localHand.SpawnCard(player.deck[lockedInCardIndicesArray[i]], lockedInCardIndicesArray[i], Vector2.zero, specialCardDropZones[specialCardDropZoneIndex].transform, false);
				specialCardDropZones[specialCardDropZoneIndex].CardPlaced(newCard);
				specialCardDropZoneIndex++;
			}
		}
		HandUpdated();
	}
	
	public void HandIsOver()
	{
		List<LocalCard> standardCardsInHand = new List<LocalCard>();
		List<LocalCard> specialCardsInHand = new List<LocalCard>();
		for(int i = 0; i < standardDropZones.Length; i++)
		{
			if(standardDropZones[i].cardPlaced)
			{
				if(standardDropZones[i].placedLocalCard.isSpecialCard)
				{
					specialCardsInHand.Add(standardDropZones[i].placedLocalCard);
				}
				else
				{
					standardCardsInHand.Add(standardDropZones[i].placedLocalCard);
				}
			}
		}
		for(int i = 0; i < specialCardDropZones.Length; i++)
		{
			if(specialCardDropZones[i].cardPlaced)
			{
				if(specialCardDropZones[i].placedLocalCard.isSpecialCard)
				{
					specialCardsInHand.Add(standardDropZones[i].placedLocalCard);
				}
				else
				{
					standardCardsInHand.Add(standardDropZones[i].placedLocalCard);
				}
			}
		}
		for(int i = 0; i < standardCardsInHand.Count; i++)
		{
			/* Card currentCard = player.deck[standardCardsInHand[i].playerDeckIndex];
			currentCard.location = 2;
			player.deck.Set(standardCardsInHand[i].playerDeckIndex, currentCard); */
			player.AdjustCardLocationByIndexRpc(standardCardsInHand[i].playerDeckIndex, 2);
			standardCardsInHand[i].dropZonePlacedIn.CardRemoved();
			standardCardsInHand[i].transform.SetParent(LocalInterface.instance.localHand.discardedCardsParent);
			standardCardsInHand[i].StartCoroutine(standardCardsInHand[i].Flip());
			standardCardsInHand[i].StartMove(LocalInterface.instance.localHand.localPlayerDiscardPileLocation, Vector3.zero, false, true);
		}
	}
}