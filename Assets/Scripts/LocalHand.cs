using UnityEngine;
using System.Collections.Generic;
using static Player;
using System.Collections;

public class LocalHand : MonoBehaviour
{
	public RectTransform rt;
	
	public GameObject cardPrefab;
	public RectTransform cardParent;
	public RectTransform looseCardParent;
	public RectTransform discardedCardsParent;
	public Sprite[] rankSprites;
	public Sprite[] bigSuitSprites;
	public Sprite[] cardDetails;
	public Sprite[] nonStandardCardDetails;
	
	public MovingButton sortByRankButton;
	public MovingButton sortBySuitButton;
	public MovingButton selectAllButton;
	public MovingButton playSelectedButton;
	public MovingButton discardButton;
	public MovingButton recallButton;
	public int alwaysSortType; // 0 = no sorting, 1 = rank, 2 = suit
	public AnimationCurve handParabola;
	public AnimationCurve handRotationParabola;
	
	public Vector3 localPlayerDeckLocation;
	public Vector3 localPlayerDiscardPileLocation;
	
	public List<LocalCard> selectedCards;
	public int siblingIndexOfLooseCard = -1;
	public GameObject handAreaCardZone;
	public Label discardsRemainingLabel;
	
	public void ChangeAlwaysSortType(int sortType)
	{
		alwaysSortType = sortType;
		sortByRankButton.ChangeSpecailState(sortType == 1 ? true : false);
		sortBySuitButton.ChangeSpecailState(sortType == 2 ? true : false);
	}
	
	public void SortHand(int sortType)
	{
		if(sortType != alwaysSortType)
		{
			ChangeAlwaysSortType(0); 
		}
		List<LocalCard> cardsInHand = GetAllCardsInHand(false);
		if(sortType == 1)
		{
			cardsInHand.Sort((x,y) => 
			{
				int rankComparison = x.rank - y.rank;
				if(rankComparison != 0)
				{
					return rankComparison;
				}
				else
				{
					return x.suit - y.suit;
				}
			});
		}
		else
		{
			cardsInHand.Sort((x,y) => 
			{
				int suitComparison = x.suit - y.suit;
				if(suitComparison != 0)
				{
					return suitComparison;
				}
				else
				{
					return x.rank - y.rank;
				}
			});
		}
		for(int i = 0; i < cardsInHand.Count; i++)
		{
			cardsInHand[i].transform.SetSiblingIndex(i);
		}
	}
	
	public void ReorganizeHand()
	{
		if(alwaysSortType != 0)
		{
			SortHand(alwaysSortType);
		}
		float distanceBetweenCards = 50f;
		int visualCardsInHand = cardParent.childCount;
		if(siblingIndexOfLooseCard >= 0)
		{
			visualCardsInHand++;
		}
		if(visualCardsInHand > 8)
		{
			distanceBetweenCards = 400f / cardParent.childCount;
		}
		for(int i = 0; i < visualCardsInHand; i++)
		{
			if(i != siblingIndexOfLooseCard)
			{
				float xDestination = (visualCardsInHand - 1) * (distanceBetweenCards / 2f) - (visualCardsInHand - i - 1) * distanceBetweenCards; // -200 to 200
				float yDestination = handParabola.Evaluate((xDestination + 200f) / 400f) * 30 - 100;
				Vector2 destination = new Vector2(xDestination, yDestination);
				Vector3 destinationRotation = new Vector3(0, 0, handRotationParabola.Evaluate((xDestination + 200f) / 400f) * 30f);
				cardParent.GetChild((i < siblingIndexOfLooseCard || siblingIndexOfLooseCard < 0) ? i : i - 1).GetComponent<LocalCard>().StartMove(destination, destinationRotation);
			}
		}
		selectedCards.Clear();
		SelectedCardsUpdated();
	}
	
    public void DrawCards(byte[] cardIndicesToBeDrawnArray)
	{
		StartCoroutine(DrawCardsCoroutine(cardIndicesToBeDrawnArray));
	}
	
	public IEnumerator DrawCardsCoroutine(byte[] cardIndicesToBeDrawnArray)
	{
		for(int i = 0; i < cardIndicesToBeDrawnArray.Length; i++)
		{
			SpawnCard(LocalInterface.instance.gameManager.GetPlayer().deck[cardIndicesToBeDrawnArray[i]], cardIndicesToBeDrawnArray[i], localPlayerDeckLocation, cardParent);
			ReorganizeHand();
			yield return new WaitForSeconds(LocalInterface.instance.localAnimations.animationTime / 5);
		}
	}
	
	public LocalCard SpawnCard(Card card, byte playerDeckIndex, Vector2 spawnLocation, Transform parent, bool spawnFaceDown = true)
	{
		SoundManager.instance.PlayCardPickupSound();
		GameObject newCardGO = Instantiate(cardPrefab, spawnLocation, Quaternion.identity, parent);
		newCardGO.transform.localPosition = new Vector3(newCardGO.transform.localPosition.x, newCardGO.transform.localPosition.y, 0);
		newCardGO.transform.SetSiblingIndex(0);
		newCardGO.name = LocalInterface.instance.ConvertRankAndSuitToString(card.rank, card.suit);
		LocalCard newCard = newCardGO.GetComponent<LocalCard>();
		newCard.id = card.id;
		newCard.playerDeckIndex = playerDeckIndex;
		newCard.rt.anchoredPosition = spawnLocation;
		if(card.suit < 4)
		{
			newCard.rankImage.color = LocalInterface.instance.suitColors[card.suit];
			newCard.bigSuitImage.color = LocalInterface.instance.suitColors[card.suit];
			if(card.rank <= 8 || card.rank == 12)
			{
				newCard.detailImage.color = LocalInterface.instance.suitColors[card.suit];
			}
			newCard.rankImage.sprite = rankSprites[card.rank];
		}
		else
		{
			newCard.rankImage.sprite = rankSprites[card.rank + 13];
			newCard.rankImageRT.anchoredPosition = newCard.rankImageRT.anchoredPosition;
		}
		newCard.rankImageRT.sizeDelta = new Vector2(rankSprites[card.rank].rect.width, rankSprites[card.rank].rect.height);
		newCard.bigSuitImage.sprite = bigSuitSprites[card.suit];
		newCard.bigSuitImageRT.sizeDelta = new Vector2(bigSuitSprites[card.suit].rect.width, bigSuitSprites[card.suit].rect.height);
		int cardNumber = card.suit * 13 + card.rank;
		newCard.detailImage.sprite = cardDetails[cardNumber];
		newCard.detailImageRT.sizeDelta = new Vector2(cardDetails[cardNumber].rect.width, cardDetails[cardNumber].rect.height);
		newCard.rank = card.rank;
		newCard.suit = card.suit;
		newCard.specialCardNumber = card.specialCardNumber;
		newCard.cardBaseValue = new float[4];
		newCard.cardMultiplier = new float[4];
		for(int i = 0; i < 4; i++)
		{
			newCard.cardBaseValue[i] = card.baseValue[i];
			newCard.cardMultiplier[i] = card.multiplier[i];
		}
		if(spawnFaceDown)
		{
			newCard.ChangeFaceDown(true);
			newCard.StartCoroutine(newCard.Flip());
		}
		else
		{
			newCard.ChangeFaceDown(false);
		}
		return newCard;
	}
	
	public void SelectedCardsUpdated()
	{
		Player localPlayer = LocalInterface.instance.gameManager.GetPlayer();
		int localPlayerMaxCardsDiscardedAtOnce = LocalInterface.instance.gameplayHelper.baseMaxCardsDiscardedAtOnce + localPlayer.GetBaubleImpactByTag("AllowDiscardingMore");
		if(localPlayer.discardsRemaining > 0)
		{
			if(discardButton.disabled && selectedCards.Count > 0 && selectedCards.Count <= localPlayerMaxCardsDiscardedAtOnce && !LocalInterface.instance.localPlayZone.locked)
			{
				discardButton.ChangeDisabled(false);
			}
			else if((!discardButton.disabled && selectedCards.Count == 0 || selectedCards.Count > localPlayerMaxCardsDiscardedAtOnce) || LocalInterface.instance.localPlayZone.locked)
			{
				discardButton.ChangeDisabled(true);
			}
		}
		int numberOfStandardCardsSelected = GetNumberOfCardsOfTypeInList(selectedCards, false);
		int numberOfSpecialCardsSelected = GetNumberOfCardsOfTypeInList(selectedCards, true);
		int numberOfEmptyStandardDropZones = LocalInterface.instance.localPlayZone.GetNumberOfEmptyStandardDropZones();
		int numberOfEmptySpecialCardDropZones = LocalInterface.instance.localPlayZone.GetNumberOfEmptySpecialCardDropZones();
		
		if(selectedCards.Count > 0 && !LocalInterface.instance.localPlayZone.locked)
		{
			if(localPlayer.GetNumberOfBaublesOwnedByTag("AllowSpecialCardsInStandardDropZones") == 0)
			{
				if(numberOfStandardCardsSelected <= numberOfEmptyStandardDropZones && numberOfSpecialCardsSelected <= numberOfEmptySpecialCardDropZones)
				{
					playSelectedButton.ChangeDisabled(false);
				}
				else
				{
					playSelectedButton.ChangeDisabled(true);
				}
			}
			else
			{
				if(numberOfStandardCardsSelected <= numberOfEmptyStandardDropZones && numberOfStandardCardsSelected + numberOfSpecialCardsSelected < numberOfEmptyStandardDropZones + numberOfEmptySpecialCardDropZones)
				{
					playSelectedButton.ChangeDisabled(false);
				}
				else
				{
					playSelectedButton.ChangeDisabled(true);
				}
			}
		}
		else
		{
			playSelectedButton.ChangeDisabled(true);
		}
	}
	
	public int GetNumberOfCardsOfTypeInList(List<LocalCard> cards, bool special)
	{
		int cardsOfType = 0;
		for(int i = 0; i < cards.Count; i++)
		{
			if(cards[i].isSpecialCard == special)
			{
				cardsOfType++;
			}
		}
		return cardsOfType;
	}
	
	public void SelectAllClicked()
	{
		List<LocalCard> cardsInHand = GetAllCardsInHand();
		int cardsSelected = 0;
		for(int i = 0; i < cardsInHand.Count; i++)
		{
			if(!selectedCards.Contains(cardsInHand[i]))
			{
				selectedCards.Add(cardsInHand[i]);
				cardsInHand[i].rt.anchoredPosition = cardsInHand[i].rt.anchoredPosition + Vector2.up * LocalInterface.instance.distanceDifferenceOfSelectedCard;
				cardsSelected++;
			}
		}
		if(cardsSelected > 0)
		{
			SoundManager.instance.PlayCardPickupSound();
		}
		else
		{
			for(int i = 0; i < cardsInHand.Count; i++)
			{
				if(selectedCards.Contains(cardsInHand[i]))
				{
					selectedCards.Remove(cardsInHand[i]);
					cardsInHand[i].rt.anchoredPosition = cardsInHand[i].rt.anchoredPosition - Vector2.up * LocalInterface.instance.distanceDifferenceOfSelectedCard;
					cardsSelected++;
				}
			}
			if(cardsSelected > 0)
			{
				SoundManager.instance.PlayCardDropSound();
			}
		}
		SelectedCardsUpdated();
	}
	
	public List<LocalCard> GetAllCardsInHand(bool includeLooseCards = true)
	{
		List<LocalCard> cardsInHand = new List<LocalCard>();
		for(int i = 0; i < cardParent.childCount; i++)
		{
			if(cardParent.GetChild(i).GetComponent<LocalCard>() != null)
			{
				cardsInHand.Add(cardParent.GetChild(i).GetComponent<LocalCard>());
			}
		}
		if(includeLooseCards)
		{
			for(int i = 0; i < looseCardParent.childCount; i++)
			{
				if(looseCardParent.GetChild(i).GetComponent<LocalCard>() != null)
				{
					cardsInHand.Add(looseCardParent.GetChild(i).GetComponent<LocalCard>());
				}
			}
		}
		return cardsInHand;
	}
	
	public void RecallClicked()
	{
		//for(int i = 0; i < LocalInterface.instance.localPlayZone.standardDropZones.Length; i++)
		for(int i = LocalInterface.instance.localPlayZone.standardDropZones.Length - 1; i >= 0; i--)
		{
			if(LocalInterface.instance.localPlayZone.standardDropZones[i].cardPlaced)
			{
				LocalInterface.instance.localPlayZone.standardDropZones[i].placedLocalCard.dropZonePlacedIn = null;
				LocalInterface.instance.localPlayZone.standardDropZones[i].placedLocalCard.RevertToOriginalImage();
				LocalInterface.instance.localPlayZone.standardDropZones[i].placedLocalCard.transform.SetParent(cardParent);
				LocalInterface.instance.localPlayZone.standardDropZones[i].placedLocalCard.transform.SetSiblingIndex(0);
				LocalInterface.instance.localPlayZone.standardDropZones[i].CardRemoved();
			}
		}
		//for(int i = 0; i < LocalInterface.instance.localPlayZone.specialCardDropZones.Length; i++)
		for(int i = LocalInterface.instance.localPlayZone.specialCardDropZones.Length - 1; i >= 0; i--)
		{
			if(LocalInterface.instance.localPlayZone.specialCardDropZones[i].cardPlaced)
			{
				LocalInterface.instance.localPlayZone.specialCardDropZones[i].placedLocalCard.dropZonePlacedIn = null;
				LocalInterface.instance.localPlayZone.specialCardDropZones[i].placedLocalCard.RevertToOriginalImage();
				LocalInterface.instance.localPlayZone.specialCardDropZones[i].placedLocalCard.transform.SetParent(cardParent);
				LocalInterface.instance.localPlayZone.specialCardDropZones[i].placedLocalCard.transform.SetSiblingIndex(0);
				LocalInterface.instance.localPlayZone.specialCardDropZones[i].CardRemoved();
			}
		}
		LocalInterface.instance.localPlayZone.HandUpdated();
		SoundManager.instance.PlayCardSlideSound();
		recallButton.ChangeDisabled(true);
		ReorganizeHand();
	}
	
	public void PlaySelectedClicked()
	{
		if(LocalInterface.instance.localPlayZone.locked || selectedCards.Count == 0)
		{
			return;
		}
		List<DropZone> emptyStandardDropZones = LocalInterface.instance.localPlayZone.GetEmptyDropZones(LocalInterface.instance.localPlayZone.standardDropZones);
		List<DropZone> emptySpecialCardDropZones = LocalInterface.instance.localPlayZone.GetEmptyDropZones(LocalInterface.instance.localPlayZone.specialCardDropZones);
		selectedCards.Sort((x, y) => x.rt.anchoredPosition.x.CompareTo(y.rt.anchoredPosition.x));
		int standardCardIndex = 0;
		int specialCardIndex = 0;
		for(int i = 0; i < selectedCards.Count; i++)
		{
			if(selectedCards[i].isSpecialCard && specialCardIndex < emptySpecialCardDropZones.Count)
			{
				selectedCards[i].transform.SetParent(emptySpecialCardDropZones[specialCardIndex].transform);
				selectedCards[i].dropZonePlacedIn = emptySpecialCardDropZones[specialCardIndex];
				emptySpecialCardDropZones[specialCardIndex].CardPlaced(selectedCards[i]);
				selectedCards[i].UpdateToDropZoneImage();
				specialCardIndex++;
			}
			else
			{
				selectedCards[i].transform.SetParent(emptyStandardDropZones[standardCardIndex].transform);
				selectedCards[i].dropZonePlacedIn = emptyStandardDropZones[standardCardIndex];
				emptyStandardDropZones[standardCardIndex].CardPlaced(selectedCards[i]);
				standardCardIndex++;
			}
			selectedCards[i].StartMove(Vector3.zero, Vector3.zero);
		}
		selectedCards.Clear();
		SelectedCardsUpdated();
		LocalInterface.instance.localPlayZone.HandUpdated();
		ReorganizeHand();
		SoundManager.instance.PlayCardDropSound();
	}
	
	public void DiscardClicked()
	{
		SoundManager.instance.PlayCardSlideSound();
		DiscardCards(selectedCards);
		selectedCards.Clear();
		SelectedCardsUpdated();
		Player localPlayer = LocalInterface.instance.gameManager.GetPlayer();
		localPlayer.AdjustDiscardsRemainingRpc(-1);
		localPlayer.RequestFullHandRpc();
	}
	
	public void DiscardCards(List<LocalCard> cardsToDiscard)
	{
		int numberOfAces = 0;
		List<Vector2> locationsOfAces = new List<Vector2>();
		Player localPlayer = LocalInterface.instance.gameManager.GetPlayer();
		for(int i = 0; i < cardsToDiscard.Count; i++)
		{
			if(cardsToDiscard[i].rank == 12 && localPlayer.GetBaubleImpactByTag("DiscardAcesForMoney") > 0)
			{
				numberOfAces++;
				locationsOfAces.Add(cardsToDiscard[i].rt.anchoredPosition);
			}
			cardsToDiscard[i].transform.SetParent(discardedCardsParent);
			localPlayer.AdjustCardLocationByIndexRpc(cardsToDiscard[i].playerDeckIndex, 2);
			cardsToDiscard[i].StartMove(localPlayerDiscardPileLocation, Vector3.zero, false, true);
			if(!cardsToDiscard[i].faceDown)
			{
				cardsToDiscard[i].StartCoroutine(cardsToDiscard[i].Flip(false));
			}
		}
	}
}
