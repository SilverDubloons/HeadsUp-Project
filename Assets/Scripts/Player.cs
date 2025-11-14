using UnityEngine;
using Fusion;
using System.Collections.Generic;
using System;

public class Player : NetworkBehaviour
{
    [Networked] [OnChangedRender(nameof(OnPlayerNameChanged))]  public string playerName {get;set;}
	public Label playerNameLabel;
	[Networked] public PlayerRef owningPlayerRef {get;set;}
	[Networked] [Capacity(256)] [UnitySerializeField] [OnChangedRender(nameof(OnPlayerDeckChanged))] public NetworkLinkedList<Card> deck {get;}
	[Networked] [Capacity(256)] public NetworkArray<byte> currentRoundRandomOrder {get;}
	[Networked] public int cardsDrawnThisRound {get;set;}
	[Networked] [Capacity(256)] public NetworkArray<byte> baublesOwned {get;}
	[Networked] [OnChangedRender(nameof(OnDiscardsRemainingChanged))] public int discardsRemaining {get;set;}
	[Networked] [OnChangedRender(nameof(OnHandLockedInChanged))] public bool handLockedIn {get;set;}
	[Networked] [Capacity(14)] public NetworkArray<byte> lockedInCardIndices {get;}
	[Networked] public int cardsPlayedThisRound {get;set;}
	[Networked] public bool playerHasAddedSpecialCard {get;set;}
	[Networked] [OnChangedRender(nameof(OnCurrencyChanged))] public float hearts {get;set;}
	[Networked] [OnChangedRender(nameof(OnCurrencyChanged))] public float spades {get;set;}
	[Networked] [OnChangedRender(nameof(OnCurrencyChanged))] public float diamonds {get;set;}
	[Networked] [Capacity(4)] public NetworkArray<float> baseValues {get;}
	[Networked] [Capacity(4)] public NetworkArray<float> multipliers {get;}
	
	[System.Serializable]
	public struct Card : INetworkStruct
	{
		public byte rank; // 0 to 12, duece through ace
		public byte suit; // 0 = spade, 1 = club, 2 = heart, 3 = diamond, 4 = rainbow
		[Networked] [Capacity(4)] public NetworkArray<float> baseValue => default;
		[Networked] [Capacity(4)] public NetworkArray<float> multiplier => default;
		public byte specialCardNumber; // 255 = standard card
		public byte location; // 0 = in deck, 1 = in hand, 2 = in discard pile, 3 = destroyed at end of round (Used NSC's)
		public Guid id;
		public Card(byte r, byte s, byte nsc = (byte)255)
		{
			id = Guid.NewGuid();
			location = 0;
			specialCardNumber = nsc;
			rank = r;
			suit = s;
			if(nsc == (byte)255) // standard card
			{
				baseValue.Set(suit, GetBaseValueByRank(rank));
			}
		}
	}
	
	public int GetNumberOfStandardCardsInHand()
	{
		int standardCardsInHand = 0;
		for(int i = 0; i < deck.Count; i++)
		{
			if(deck[i].location == 1 && deck[i].specialCardNumber == (byte)255)
			{
				standardCardsInHand++;
			}
		}
		return standardCardsInHand;
	}
	
	public int GetNumberOfBaublesOwnedByTag(string tag)
	{
		return baublesOwned[LocalInterface.instance.baubles.baubleIdsByTag[tag]];
	}
	
	public int GetBaubleImpactByTag(string tag)
	{
		return baublesOwned[LocalInterface.instance.baubles.baubleIdsByTag[tag]] * LocalInterface.instance.baubles.GetBaubleByTag(tag).impact1;
	}
	
	public int GetBaubleImpact2ByTag(string tag)
	{
		return baublesOwned[LocalInterface.instance.baubles.baubleIdsByTag[tag]] * LocalInterface.instance.baubles.GetBaubleByTag(tag).impact2;
	}
	
	public void DrawToFullHand()
	{
		int standardCardsInHand = GetNumberOfStandardCardsInHand();
		List<byte> cardIndicesToBeDrawn = new List<byte>();
		while(standardCardsInHand < LocalInterface.instance.gameplayHelper.baseHandSize + GetBaubleImpactByTag("IncreaseHandSize") && cardsDrawnThisRound < deck.Count)
		{
			Card currentCard = deck[currentRoundRandomOrder[cardsDrawnThisRound]];
			currentCard.location = 1;
			deck.Set(currentRoundRandomOrder[cardsDrawnThisRound], currentCard);
			if(deck[currentRoundRandomOrder[cardsDrawnThisRound]].specialCardNumber == (byte)255)
			{
				standardCardsInHand++;
			}
			cardIndicesToBeDrawn.Add(currentRoundRandomOrder[cardsDrawnThisRound]);
			cardsDrawnThisRound++;
		}
		byte[] cardIndicesToBeDrawnArray = cardIndicesToBeDrawn.ToArray();
		if(owningPlayerRef == LocalInterface.instance.fusionInterface.localPlayerRef)
		{
			LocalInterface.instance.localHand.DrawCards(cardIndicesToBeDrawnArray);
		}
		else
		{
			DrawCardsRpc(owningPlayerRef, cardIndicesToBeDrawnArray);
		}
	}
	
	[Rpc(sources: RpcSources.StateAuthority, targets: RpcTargets.All)]
	public void DrawCardsRpc([RpcTarget] PlayerRef player, byte[] cardIndicesToBeDrawnArray)
	{
		LocalInterface.instance.localHand.DrawCards(cardIndicesToBeDrawnArray);
	}
	
	public void ShuffleDeck()
	{
		// Debug.Log($"{playerName} ShuffleDeck deckSize = {deck.Count.ToString()}");
		byte[] randomizedByteArray = LocalInterface.instance.gameplayHelper.GetRandomizedByteArray(deck.Count);
		for(int i = 0; i < deck.Count; i++)
		{
			// Debug.Log($"i = {i}");
			currentRoundRandomOrder.Set(i, randomizedByteArray[i]);
		}
	}
	
	public static float GetBaseValueByRank(byte r)
	{
		if(r < 8)
		{
			return r + 2;
		}
		else if(r < 12)
		{
			return 10;
		}
		else if(r == 12)
		{
			return 15;
		}
		else
		{
			Debug.LogError("GetBaseValueByRank called with value > 12");
			return 0;
		}
	}
	
	public void OnPlayerNameChanged()
	{
		gameObject.name = playerName;
	}
	
	public void InitializeDeck()
	{
		for(int i = 0; i < 52; i++)
		{
			int suitInt = i / 13;
			int rankInt = i % 13;
			deck.Add(new Card((byte)rankInt, (byte)suitInt));
		}
	}
	
	public void OnPlayerDeckChanged()
	{
		int cardsInDeck = 0;
		int cardsInHand = 0;
		int cardsInDiscard = 0;
		for(int i = 0; i < deck.Count; i++)
		{
			switch(deck[i].location)
			{
				case 0:
					cardsInDeck++;
					break;
				case 1:
					cardsInHand++;
					break;
				case 2:
					cardsInDiscard++;
					break;
				default:
					Debug.LogError("Card location not set properly");
					break;
			}
		}
		if(owningPlayerRef == LocalInterface.instance.fusionInterface.localPlayerRef)
		{
			LocalInterface.instance.gameplayHelper.localPlayerDeckSizeLabel.ChangeText(cardsInDeck.ToString());
			LocalInterface.instance.gameplayHelper.localPlayerDiscardPileSizeLabel.ChangeText(cardsInDiscard.ToString());
			LocalInterface.instance.localDeckMouseOver.GenerateDeckPreview(this, 0);
			LocalInterface.instance.localDiscardPileMouseOver.GenerateDeckPreview(this, 2);
		}
		else
		{
			LocalInterface.instance.gameplayHelper.opponentDeckSizeLabel.ChangeText(cardsInDeck.ToString());
			LocalInterface.instance.gameplayHelper.opponentDiscardPileSizeLabel.ChangeText(cardsInDiscard.ToString());
		}
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
	public void AdjustDiscardsRemainingRpc(int adjustment)
	{
		discardsRemaining += adjustment;
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
	public void AdjustDeckByIndexRpc(byte index, Card card)
	{
		deck.Set(index, card);
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
	public void AdjustCardLocationByIndexRpc(byte index, byte newLocation)
	{
		Card currentCard = deck[index];
		currentCard.location = newLocation;
		deck.Set(index, currentCard);
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
	public void RequestFullHandRpc()
	{
		DrawToFullHand();
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.All)]
	public void ChangeHandLockedInRpc(bool lockedIn, byte[] lockedInCardIndicesArray)
	{
		if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
		{
			cardsPlayedThisRound = lockedInCardIndicesArray.Length;
			for(int i = 0; i < lockedInCardIndicesArray.Length; i++)
			{
				lockedInCardIndices.Set(i, lockedInCardIndicesArray[i]);
			}
			handLockedIn = lockedIn;
		}
		if(owningPlayerRef != LocalInterface.instance.fusionInterface.localPlayerRef)
		{
			LocalInterface.instance.opponentPlayZone.SpawnOpponentsHand(lockedInCardIndicesArray);
		}
		if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
		{
			if(LocalInterface.instance.gameManager.GetPlayer(false).handLockedIn && LocalInterface.instance.gameManager.GetPlayer(true).handLockedIn)
			{
				LocalInterface.instance.gameManager.RequestShowdownStartRpc();
			}
		}
	}
	
	public void OnHandLockedInChanged()
	{
		
	}
	
	public void OnCurrencyChanged()
	{
		// Debug.Log($"OnCurrencyChanged. playerName = {playerName} owningPlayerRef = {owningPlayerRef.ToString()} LocalInterface.instance.fusionInterface.localPlayerRef = {LocalInterface.instance.fusionInterface.localPlayerRef.ToString()} hearts = {hearts} spades = {spades} diamonds = {diamonds}");
		if(owningPlayerRef == LocalInterface.instance.fusionInterface.localPlayerRef)
		{
			LocalInterface.instance.localHearts.ChangeText(LocalInterface.instance.ConvertFloatToString(hearts));
			if(spades <= LocalInterface.instance.epsilon)
			{
				LocalInterface.instance.localSpades.ChangeText(string.Empty);
			}
			else
			{
				LocalInterface.instance.localSpades.ChangeText(LocalInterface.instance.ConvertFloatToString(spades));
			}
			LocalInterface.instance.localDiamonds.ChangeText(LocalInterface.instance.ConvertFloatToString(diamonds));
		}
		else
		{
			LocalInterface.instance.opponentHearts.ChangeText(LocalInterface.instance.ConvertFloatToString(hearts));
			if(spades <= LocalInterface.instance.epsilon)
			{
				LocalInterface.instance.opponentSpades.ChangeText(string.Empty);
			}
			else
			{
				LocalInterface.instance.opponentSpades.ChangeText(LocalInterface.instance.ConvertFloatToString(spades));
			}
			LocalInterface.instance.opponentDiamonds.ChangeText(LocalInterface.instance.ConvertFloatToString(diamonds));
		}
	}
	
	public override void Spawned()
	{
		base.Spawned();
		OnCurrencyChanged();
	}
	
	[Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
	public void UpdateHandPowerRpc(float[] baseValues, float[] multipliers)
	{
		for(int i = 0; i < 4; i++)
		{
			this.baseValues.Set(i, baseValues[i]);
			this.multipliers.Set(i, multipliers[i]);
		}
	}
	
	void Update()
	{
		if(Input.GetKeyDown(KeyCode.Q))
		{
			Debug.Log($"playerName = {playerName} owningPlayerRef = {owningPlayerRef.ToString()} LocalInterface.instance.fusionInterface.localPlayerRef = {LocalInterface.instance.fusionInterface.localPlayerRef.ToString()}");
		}
	}
	
	public void OnDiscardsRemainingChanged()
	{
		if(owningPlayerRef == LocalInterface.instance.fusionInterface.localPlayerRef)
		{
			LocalInterface.instance.localHand.discardsRemainingLabel.ChangeText(discardsRemaining.ToString());
		}
	}
}
