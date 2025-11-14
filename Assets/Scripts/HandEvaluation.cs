using UnityEngine;
using static Player;
using System.Collections.Generic;
using System.Linq;

public class HandEvaluation : MonoBehaviour
{
	bool[] hand1ContainedHands;
	bool[] hand2ContainedHands;
	List<Card> hand1PlayedCards = new List<Card>();
	List<Card> hand2PlayedCards = new List<Card>();
	
    public void EvaluateHand(List<Card> hand, PlayZone playZone, bool evaluatingOnlyCardsUsed, bool evaluatingForComparison = false, bool evaluatingHand1 = false)
	{
		hand.Sort((x, y) =>
		{
			int rankSort = x.rank.CompareTo(y.rank);
			if(rankSort == 0)
			{
				return x.suit.CompareTo(y.suit);
			}
			else
			{
				return rankSort;
			}
		});
		int[] numberOfEachSuit = new int[5];
		for(int i = 0; i < hand.Count; i++)
		{
			numberOfEachSuit[hand[i].suit]++;
		}
		bool sevenOfAKind = false;
		bool hugeHouse = false;
		bool wideHouse = false;
		bool guestHouse = false;
		if(hand.Count >= 7)
		{
			if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
			{
				sevenOfAKind = true;
			}
			else
			{
				if((hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank != hand[5].rank && hand[5].rank == hand[6].rank) || (hand[0].rank == hand[1].rank && hand[1].rank != hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank))
				{
					hugeHouse = true;
				}
				else
				{
					if((hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank != hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank) || (hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank != hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank))
					{
						wideHouse = true;
					}
					else
					{
						if((hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank != hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank != hand[5].rank && hand[5].rank == hand[6].rank) || (hand[0].rank == hand[1].rank && hand[1].rank != hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank != hand[5].rank && hand[5].rank == hand[6].rank) || (hand[0].rank == hand[1].rank && hand[1].rank != hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank != hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank))
						{
							guestHouse = true;
						}
					}
				}
			}
		}
		bool sixOfAKind = false;
		bool stuffedHouse = false;
		bool doubleTriple = false;
		bool tripleDouble = false;
		
		List<Card> sixHand = new List<Card>();
		
		if(hand.Count >= 6)
		{
			if(sevenOfAKind)
			{
				sixOfAKind = true;
			}
			else if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
			{
				sixOfAKind = true;
				for(int i = 0; i < 6; i++)
				{
					sixHand.Add(hand[i]);
				}
			}
			else
			{
				if(hand.Count >= 7)
				{
					if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
					{
						sixOfAKind = true;
						for(int i = 1; i < 7; i++)
						{
							sixHand.Add(hand[i]);
						}
					}
				}
				if(!sixOfAKind)
				{
					if(hugeHouse || wideHouse || guestHouse)
					{
						if(hugeHouse || wideHouse)
						{
							stuffedHouse = true;
						}
						if(wideHouse)
						{
							doubleTriple = true;
						}
						if(guestHouse)
						{
							tripleDouble = true;
						}
					}
					else
					{
						if((hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank != hand[4].rank && hand[4].rank == hand[5].rank) || (hand[0].rank == hand[1].rank && hand[1].rank != hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank))
						{
							stuffedHouse = true;
							for(int i = 0; i < 6; i++)
							{
								sixHand.Add(hand[i]);
							}
						}
						else if(hand.Count >= 7)
						{
							if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[5].rank == hand[6].rank)
							{
								stuffedHouse = true;
								for(int i = 0; i < 7; i++)
								{
									if(i != 4)
									{
										sixHand.Add(hand[i]);
									}
								}
							}
							else if(hand[0].rank == hand[1].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
							{
								stuffedHouse = true;
								for(int i = 0; i < 7; i++)
								{
									if(i != 2)
									{
										sixHand.Add(hand[i]);
									}
								}
							}
							else if((hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[5].rank == hand[6].rank) || (hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank))
							{
								stuffedHouse = true;
								for(int i = 1; i < 7; i++)
								{
									sixHand.Add(hand[i]);
								}
							}
						}
						if(!stuffedHouse)
						{
							if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
							{
								doubleTriple = true;
								for(int i = 0; i < 6; i++)
								{
									sixHand.Add(hand[i]);
								}
							}
							else
							{
								if(hand.Count >= 7)
								{
									if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
									{
										doubleTriple = true;
										for(int i = 0; i < 7; i++)
										{
											if(i != 3)
											{
												sixHand.Add(hand[i]);
											}
										}
									}
									else if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
									{
										doubleTriple = true;
										for(int i = 1; i < 7; i++)
										{
											sixHand.Add(hand[i]);
										}
									}
								}
							}
							if(!doubleTriple)
							{
								if(hand[0].rank == hand[1].rank && hand[2].rank == hand[3].rank && hand[4].rank == hand[5].rank)
								{
									tripleDouble = true;
									for(int i = 0; i < 6; i++)
									{
										sixHand.Add(hand[i]);
									}
								}
								else
								{
									if(hand.Count >= 7)
									{
										if(hand[0].rank == hand[1].rank && hand[2].rank == hand[3].rank && hand[5].rank == hand[6].rank)
										{
											tripleDouble = true;
											for(int i = 0; i < 7; i++)
											{
												if(i != 4)
												{
													sixHand.Add(hand[i]);
												}
											}
										}
										else if(hand[0].rank == hand[1].rank && hand[3].rank == hand[4].rank && hand[5].rank == hand[6].rank)
										{
											tripleDouble = true;
											for(int i = 0; i < 7; i++)
											{
												if(i != 2)
												{
													sixHand.Add(hand[i]);
												}
											}
										}
										else if(hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank && hand[5].rank == hand[6].rank)
										{
											tripleDouble = true;
											for(int i = 1; i < 7; i++)
											{
												sixHand.Add(hand[i]);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		bool fiveOfAKind = false;
		List<Card> fiveOfAKindCards = new List<Card>();
		if(hand.Count >= 5)
		{
			if(sixOfAKind)
			{
				fiveOfAKind = true;
			}
			else if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank)
			{
				fiveOfAKind = true;
				for(int i = 0; i < 5; i++)
				{
					fiveOfAKindCards.Add(hand[i]);
				}
				/* if(HandIsFlush(fiveOfAKindCards, 5))
				{
					flushFive = true;
				} */
			}
			else if(hand.Count >= 6)
			{
				if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
				{
					fiveOfAKind = true;
					for(int i = 1; i < 6; i++)
					{
						fiveOfAKindCards.Add(hand[i]);
					}
				}
				else if(hand.Count >= 7)
				{
					if(hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
					{
						fiveOfAKind = true;
						for(int i = 2; i < 7; i++)
						{
							fiveOfAKindCards.Add(hand[i]);
						}
					}
				}
			}
		}
		bool fourOfAKind = false;
		List<Card> fourOfAKindCards = new List<Card>();
		if(hand.Count >= 4)
		{
			if(fiveOfAKind)
			{
				fourOfAKind = true;
			}
			else if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank)
			{
				fourOfAKind = true;
				for(int i = 0; i < 4; i++)
				{
					fourOfAKindCards.Add(hand[i]);
				}
			}
			else if(hand.Count >= 5)
			{
				if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank)
				{
					fourOfAKind = true;
					for(int i = 1; i < 5; i++)
					{
						fourOfAKindCards.Add(hand[i]);
					}
				}
				else if(hand.Count >= 6)
				{
					if(hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
					{
						fourOfAKind = true;
						for(int i = 2; i < 6; i++)
						{
							fourOfAKindCards.Add(hand[i]);
						}
					}
					else if(hand.Count >= 7)
					{
						if(hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
						{
							fourOfAKind = true;
							for(int i = 3; i < 7; i++)
							{
								fourOfAKindCards.Add(hand[i]);
							}
						}
					}
				}
			}
		}
		bool fullHouse = false;
		List<Card> fullHouseCards = new List<Card>();
		if(hand.Count >= 5)
		{
			if(hugeHouse || wideHouse || guestHouse || stuffedHouse || doubleTriple)
			{
				fullHouse = true;
			}
			else if(!fourOfAKind) 	// if you have four of a kind (or five of a kind, etc, which means you have four of a kind),
			{						// then you can't have a full house without also having one of the bigger housees
				if((hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank) || (hand[0].rank == hand[1].rank && hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank))
				{
					fullHouse = true;
					for(int i = 0; i < 5; i++)
					{
						fullHouseCards.Add(hand[i]);
					}
				}
				else if(hand.Count >= 6)
				{
					if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[4].rank == hand[5].rank)
					{
						fullHouse = true;
						for(int i = 0; i < 6; i++)
						{
							if(i != 3)
							{
								fullHouseCards.Add(hand[i]);
							}
						}
					}
					else if(hand[0].rank == hand[1].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
					{
						fullHouse = true;
						for(int i = 0; i < 6; i++)
						{
							if(i != 2)
							{
								fullHouseCards.Add(hand[i]);
							}
						}
					}
					else if((hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[4].rank == hand[5].rank) || (hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank))
					{
						fullHouse = true;
						for(int i = 1; i < 6; i++)
						{
							fullHouseCards.Add(hand[i]);
						}
					}
					else if(hand.Count >= 7)
					{
						if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank && hand[5].rank == hand[6].rank)
						{
							fullHouse = true;
							for(int i = 0; i < 7; i++)
							{
								if(i != 3 && i != 4)
								{
									fullHouseCards.Add(hand[i]);
								}
							}
						}
						else if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank && hand[5].rank == hand[6].rank)
						{
							fullHouse = true;
							for(int i = 1; i < 7; i++)
							{
								if(i != 4)
								{
									fullHouseCards.Add(hand[i]);
								}
							}
						}
						else if((hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank && hand[5].rank == hand[6].rank) || (hand[2].rank == hand[3].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank))
						{
							fullHouse = true;
							for(int i = 2; i < 7; i++)
							{
								fullHouseCards.Add(hand[i]);
							}
						}
						else if(hand[0].rank == hand[1].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
						{
							fullHouse = true;
							for(int i = 0; i < 7; i++)
							{
								if(i != 2 && i != 3)
								{
									fullHouseCards.Add(hand[i]);
								}
							}
						}
						else if(hand[1].rank == hand[2].rank && hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
						{
							fullHouse = true;
							for(int i = 1; i < 7; i++)
							{
								if(i != 3)
								{
									fullHouseCards.Add(hand[i]);
								}
							}
						}
					}
				}
			}
		}
		bool flush = false;
		bool straightFlush = false;
		bool royalFlush = false;
		List<Card> flushCards = new List<Card>();
		List<Card> straightFlushCards = new List<Card>();
		if(hand.Count >= LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAFlush - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForFlush") || hand.Count >= LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAStraightFlush - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForStraightFlush"))
		{
			List<int> foundFlushes = new List<int>();
			List<int> foundPossibleStraightFlushes = new List<int>();
			for(int i = 0; i < 4; i++)
			{
				if(numberOfEachSuit[i] + numberOfEachSuit[4] >= LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAFlush - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForFlush"))
				{
					flush = true;
					foundFlushes.Add(i);
				}
				if(numberOfEachSuit[i] + numberOfEachSuit[4] >= LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAStraightFlush - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForStraightFlush"))
				{
					foundPossibleStraightFlushes.Add(i);
				}
			}
			if(flush)
			{
				List<List<Card>> flushes = new List<List<Card>>();
				for(int i = 0; i < foundFlushes.Count; i++)
				{
					List<Card> flushHand = GetAllCardsOfSuit(hand, foundFlushes[i], false, true);
					flushes.Add(flushHand);
				}
				if(flushes.Count >= 1)
				{
					flushes.Sort(new HighCardComparer());
					flushCards = flushes[0];
				}
			}
			List<List<Card>> straightFlushes = new List<List<Card>>();
			for(int i = 0; i < foundPossibleStraightFlushes.Count; i++)
			{
				List<Card> flushToCheck = new List<Card>();
				for(int j = 0; j < hand.Count; j++)
				{
					if(hand[j].suit == foundPossibleStraightFlushes[i] || hand[j].suit == 4)
					{
						flushToCheck.Add(hand[j]);
					}
				}
				List<Card> straightFlushCardsToCheck = DoesHandContainStraight(flushToCheck, playZone.player.GetBaubleImpactByTag("IncreaseMaxGapInStraights"), LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAStraightFlush - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForStraightFlush"), playZone.player.GetNumberOfBaublesOwnedByTag("StraightsCanWrap") > 0 ? true : false);
				if(straightFlushCardsToCheck != null)
				{
					straightFlush = true;
					straightFlushes.Add(straightFlushCardsToCheck);
				}
			}
			if(straightFlush)
			{
				straightFlushes.Sort(new StraightComparer());
				if(straightFlushes[0][straightFlushes[0].Count - 1].rank == 12)
				{
					royalFlush = true;
				}
				straightFlushCards = straightFlushes[0];
			}
		}
		bool straight = false;
		List<Card> straightCards = DoesHandContainStraight(hand, playZone.player.GetBaubleImpactByTag("IncreaseMaxGapInStraights"), LocalInterface.instance.gameplayHelper.baseCardsNeededToMakeAStraight - playZone.player.GetBaubleImpactByTag("DecreaseCardsNeededForStraight"), playZone.player.GetNumberOfBaublesOwnedByTag("StraightsCanWrap") > 0 ? true : false);
		if(straightCards != null)
		{
			straight = true;
		}
		bool threeOfAKind = false;
		List<Card> threeOfAKindCards = new List<Card>();
		if(hand.Count >= 3)
		{
			if(fourOfAKind)
			{
				threeOfAKind = true;
			}
			else if(hand[0].rank == hand[1].rank && hand[1].rank == hand[2].rank)
			{
				threeOfAKind = true;
				for(int i = 0; i < 3; i++)
				{
					threeOfAKindCards.Add(hand[i]);
				}
			}
			else if(hand.Count >= 4)
			{
				if(hand[1].rank == hand[2].rank && hand[2].rank == hand[3].rank)
				{
					threeOfAKind = true;
					for(int i = 1; i < 4; i++)
					{
						threeOfAKindCards.Add(hand[i]);
					}
				}
				else if(hand.Count >= 5)
				{
					if(hand[2].rank == hand[3].rank && hand[3].rank == hand[4].rank)
					{
						threeOfAKind = true;
						for(int i = 2; i < 5; i++)
						{
							threeOfAKindCards.Add(hand[i]);
						}
					}
					else if(hand.Count >= 6)
					{
						if(hand[3].rank == hand[4].rank && hand[4].rank == hand[5].rank)
						{
							threeOfAKind = true;
							for(int i = 3; i < 6; i++)
							{
								threeOfAKindCards.Add(hand[i]);
							}
						}
						else if(hand.Count >= 7)
						{
							if(hand[4].rank == hand[5].rank && hand[5].rank == hand[6].rank)
							{
								threeOfAKind = true;
								for(int i = 4; i < 7; i++)
								{
									threeOfAKindCards.Add(hand[i]);
								}
							}
						}
					}
				}
			}
		}
		
		bool twoPair = false;
		List<Card> twoPairCards = new List<Card>();
		if(hand.Count >= 4)
		{
			if(fullHouse || tripleDouble || doubleTriple || stuffedHouse || guestHouse || wideHouse || hugeHouse)
			{
				twoPair = true;
			}
			else if(!threeOfAKind)	// if you have three+ of a kind, then you can't have two pair without having one of the
			{						// bigger houses
				if(hand[0].rank == hand[1].rank && hand[2].rank == hand[3].rank)
				{
					twoPair = true;
					for(int i = 0; i < 4; i++)
					{
						twoPairCards.Add(hand[i]);
					}
				}
				else if(hand.Count >= 5)
				{
					if(hand[0].rank == hand[1].rank && hand[3].rank == hand[4].rank)
					{
						twoPair = true;
						for(int i = 0; i < 5; i++)
						{
							if(i != 2)
							{
								twoPairCards.Add(hand[i]);
							}
						}
					}
					else if(hand[1].rank == hand[2].rank && hand[3].rank == hand[4].rank)
					{
						twoPair = true;
						for(int i = 1; i < 5; i++)
						{
							twoPairCards.Add(hand[i]);
						}
					}
					else if(hand.Count >= 6)
					{
						if(hand[0].rank == hand[1].rank && hand[4].rank == hand[5].rank)
						{
							twoPair = true;
							for(int i = 0; i < 6; i++)
							{
								if(i != 2 && i != 3)
								{
									twoPairCards.Add(hand[i]);
								}
							}
						}
						else if(hand[1].rank == hand[2].rank && hand[4].rank == hand[5].rank)
						{
							twoPair = true;
							for(int i = 1; i < 6; i++)
							{
								if(i != 3)
								{
									twoPairCards.Add(hand[i]);
								}
							}
						}
						else if(hand[2].rank == hand[3].rank && hand[4].rank == hand[5].rank)
						{
							twoPair = true;
							for(int i = 2; i < 6; i++)
							{
								twoPairCards.Add(hand[i]);
							}
						}
						else if(hand.Count >= 7)
						{
							if(hand[0].rank == hand[1].rank && hand[5].rank == hand[6].rank)
							{
								twoPair = true;
								for(int i = 0; i < 7; i++)
								{
									if(i != 2 && i != 3 && i != 4)
									{
										twoPairCards.Add(hand[i]);
									}
								}
							}
							else if(hand[1].rank == hand[2].rank && hand[5].rank == hand[6].rank)
							{
								twoPair = true;
								for(int i = 1; i < 7; i++)
								{
									if(i != 3 && i != 4)
									{
										twoPairCards.Add(hand[i]);
									}
								}
							}
							else if(hand[2].rank == hand[3].rank && hand[5].rank == hand[6].rank)
							{
								twoPair = true;
								for(int i = 2; i < 7; i++)
								{
									if(i != 4)
									{
										twoPairCards.Add(hand[i]);
									}
								}
							}
							else if(hand[3].rank == hand[4].rank && hand[5].rank == hand[6].rank)
							{
								twoPair = true;
								for(int i = 3; i < 7; i++)
								{
									twoPairCards.Add(hand[i]);
								}
							}
						}
					}
				}
			}
		}
		bool onePair = false;
		List<Card> onePairCards = new List<Card>();
		if(hand.Count >= 2)
		{
			if(twoPair || threeOfAKind || fullHouse || tripleDouble || doubleTriple || stuffedHouse || guestHouse || wideHouse || hugeHouse)
			{
				onePair = true;
			}
			else
			{
				if(hand[0].rank == hand[1].rank)
				{
					onePair = true;
					onePairCards.Add(hand[0]);
					onePairCards.Add(hand[1]);
				}
				else if(hand.Count >= 3)
				{
					if(hand[1].rank == hand[2].rank)
					{
						onePair = true;
						onePairCards.Add(hand[1]);
						onePairCards.Add(hand[2]);
					}
					else if(hand.Count >= 4)
					{
						if(hand[2].rank == hand[3].rank)
						{
							onePair = true;
							onePairCards.Add(hand[2]);
							onePairCards.Add(hand[3]);
						}
						else if(hand.Count >= 5)
						{
							if(hand[3].rank == hand[4].rank)
							{
								onePair = true;
								onePairCards.Add(hand[3]);
								onePairCards.Add(hand[4]);
							}
							else if(hand.Count >= 6)
							{
								if(hand[4].rank == hand[5].rank)
								{
									onePair = true;
									onePairCards.Add(hand[4]);
									onePairCards.Add(hand[5]);
								}
								else if(hand.Count >= 7)
								{
									if(hand[5].rank == hand[6].rank)
									{
										onePair = true;
										onePairCards.Add(hand[5]);
										onePairCards.Add(hand[6]);
									}
								}
							}
						}
					}
				}
			}
		}
		bool highCard = false;
		List<Card> highCardCards = new List<Card>();
		if(hand.Count >= 1)
		{
			highCard = true;
			highCardCards.Add(hand[hand.Count - 1]);
		}
		bool[] handsContained = new bool[18];
		handsContained[0] = highCard;
		handsContained[1] = onePair;
		handsContained[2] = twoPair;
		handsContained[3] = threeOfAKind;
		handsContained[4] = straight;
		handsContained[5] = flush;
		handsContained[6] = fullHouse;
		handsContained[7] = fourOfAKind;
		handsContained[8] = straightFlush;
		handsContained[9] = fiveOfAKind;
		handsContained[10] = tripleDouble;
		handsContained[11] = doubleTriple;
		handsContained[12] = stuffedHouse;
		handsContained[13] = sixOfAKind;
		handsContained[14] = guestHouse;
		handsContained[15] = wideHouse;
		handsContained[16] = hugeHouse;
		handsContained[17] = sevenOfAKind;
		
		if(!evaluatingForComparison)
		{
			for(int i = 17; i >= 0; i--)
			{
				if(handsContained[i])
				{
					if(i >= 14)
					{
						playZone.HandEvaluated(hand, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i >= 10)
					{
						playZone.HandEvaluated(sixHand, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 9)
					{
						playZone.HandEvaluated(fiveOfAKindCards, evaluatingOnlyCardsUsed, handsContained);
					}
					if(i == 8)
					{
						if(royalFlush)
						{
							playZone.HandEvaluated(straightFlushCards, evaluatingOnlyCardsUsed, handsContained, true);
						}
						else
						{
							playZone.HandEvaluated(straightFlushCards, evaluatingOnlyCardsUsed, handsContained);
						}
					}
					else if(i == 7)
					{
						playZone.HandEvaluated(fourOfAKindCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 6)
					{
						playZone.HandEvaluated(fullHouseCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 5)
					{
						playZone.HandEvaluated(flushCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 4)
					{
						playZone.HandEvaluated(straightCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 3)
					{
						playZone.HandEvaluated(threeOfAKindCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 2)
					{
						playZone.HandEvaluated(twoPairCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 1)
					{
						playZone.HandEvaluated(onePairCards, evaluatingOnlyCardsUsed, handsContained);
					}
					else if(i == 0)
					{
						playZone.HandEvaluated(highCardCards, evaluatingOnlyCardsUsed, handsContained);
					}
					return;
				}
			}
		}
		else
		{
			for(int i = 17; i >= 0; i--)
			{
				if(handsContained[i])
				{
					if(i >= 14)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = hand;
						}
						else
						{
							hand2PlayedCards = hand;
						}
					}
					else if(i >= 10)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = sixHand;
						}
						else
						{
							hand2PlayedCards = sixHand;
						}
					}
					else if(i == 9)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = fiveOfAKindCards;
						}
						else
						{
							hand2PlayedCards = fiveOfAKindCards;
						}
					}
					if(i == 8)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = straightFlushCards;
						}
						else
						{
							hand2PlayedCards = straightFlushCards;
						}
					}
					else if(i == 7)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = fourOfAKindCards;
						}
						else
						{
							hand2PlayedCards = fourOfAKindCards;
						}
					}
					else if(i == 6)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = fullHouseCards;
						}
						else
						{
							hand2PlayedCards = fullHouseCards;
						}
					}
					else if(i == 5)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = flushCards;
						}
						else
						{
							hand2PlayedCards = flushCards;
						}
					}
					else if(i == 4)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = straightCards;
						}
						else
						{
							hand2PlayedCards = straightCards;
						}
					}
					else if(i == 3)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = threeOfAKindCards;
						}
						else
						{
							hand2PlayedCards = threeOfAKindCards;
						}
					}
					else if(i == 2)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = twoPairCards;
						}
						else
						{
							hand2PlayedCards = twoPairCards;
						}
					}
					else if(i == 1)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = onePairCards;
						}
						else
						{
							hand2PlayedCards = onePairCards;
						}
					}
					else if(i == 0)
					{
						if(evaluatingHand1)
						{
							hand1PlayedCards = highCardCards;
						}
						else
						{
							hand2PlayedCards = highCardCards;
						}
					}
					if(evaluatingHand1)
					{
						hand1ContainedHands = handsContained;
					}
					else
					{
						hand2ContainedHands = handsContained;
					}
					return;
				}
			}
		}
		Debug.LogWarning("EvaluateHand reached endpoint with no hand evaluated");
	}
	
	public class HighCardComparer : IComparer<List<Card>>
	{
		public int Compare(List<Card> hand1, List<Card> hand2)
		{
			int rank1 = hand1.Count > 0 ? hand1[0].rank : -1;
			int rank2 = hand2.Count > 0 ? hand2[0].rank : -1;
			
			if(rank1 != rank2)
			{
				return rank2.CompareTo(rank1);
			}
			
			for(int i = 1; i < Mathf.Min(hand1.Count, hand2.Count); i++)
			{
				rank1 = hand1[i].rank;
				rank2 = hand2[i].rank;
				if(rank1 != rank2)
				{
					return rank2.CompareTo(rank1);
				}
			}
			return hand2.Count.CompareTo(hand1.Count);
		}
	}
	
	public List<Card> GetAllCardsOfSuit(List<Card> hand, int suit, bool uniqueRanksOnly, bool highestFirst)
	{
		List<Card> cardsOfDesiredSuit = new List<Card>();
		for(int i = 0; i < hand.Count; i++)
		{
			if(hand[i].suit == suit || hand[i].suit == 4)
			{
				if(uniqueRanksOnly)
				{
					bool rankIsUnique = true;
					for(int j = 0; j < cardsOfDesiredSuit.Count; j++)
					{
						if(cardsOfDesiredSuit[j].rank == hand[i].rank)
						{
							rankIsUnique = false;
							break;
						}
					}
					if(rankIsUnique)
					{
						cardsOfDesiredSuit.Add(hand[i]);
					}
				}
				else
				{
					cardsOfDesiredSuit.Add(hand[i]);
				}
			}
		}
		if(highestFirst)
		{
			cardsOfDesiredSuit.Sort((a, b) => b.rank.CompareTo(a.rank));
		}
		else
		{
			cardsOfDesiredSuit.Sort((a, b) => a.rank.CompareTo(b.rank));
		}
		return cardsOfDesiredSuit;
	}
	
	public class StraightComparer : IComparer<List<Card>>
	{
		public int Compare(List<Card> straight1, List<Card> straight2)
		{
			int highCard1 = straight1.Count > 0 ? straight1[straight1.Count - 1].rank : -1;
			int highCard2 = straight2.Count > 0 ? straight2[straight2.Count - 1].rank : -1;
			if(highCard1 != highCard2)
			{
				return highCard2.CompareTo(highCard1);
			}
			int i = -2;
			while(straight1.Count + i >= 0 && straight2.Count + i >= 0)
			{
				highCard1 = straight1[straight1.Count + i].rank;
				highCard2 = straight2[straight2.Count + i].rank;
				if(highCard1 != highCard2)
				{
					return highCard2.CompareTo(highCard1);
				}
				i--;
			}
			return straight2.Count.CompareTo(straight1.Count);
		}
	}
	
	public List<Card> DoesHandContainStraight(List<Card> hand, int maxGaps, int minLength, bool canWrap)
	{
		if(hand.Count >= minLength)
		{
			List<Card> uniqueRanks = new List<Card>();
			for(int card = 0; card < hand.Count; card++)
			{
				bool addToUniqueRanks = true;
				for(int uniqueRank = 0; uniqueRank < uniqueRanks.Count; uniqueRank++)
				{
					if(uniqueRanks[uniqueRank].rank == hand[card].rank)
					{
						addToUniqueRanks = false;
						break;
					}
				}
				if(addToUniqueRanks)
				{
					uniqueRanks.Add(hand[card]);
				}
			}
			int uniqueRanksInHand = uniqueRanks.Count;
			if(uniqueRanksInHand >= minLength)
			{
				List<Card> cardsUsedInStraight = new List<Card>();
				List<List<Card>> straights = new List<List<Card>>();
				if(minLength <= 1)
				{
					List<Card> oneCardStraight = new List<Card>();
					oneCardStraight.Add(hand[hand.Count - 1]);
					straights.Add(oneCardStraight);
				}
				int cardsInARow = 1;
				if(uniqueRanks[uniqueRanksInHand - 1].rank == 12 && !canWrap) // if there is an ace in hand
				{
					if(uniqueRanks[0].rank <= maxGaps)
					{
						cardsInARow++;
						cardsUsedInStraight.Add(uniqueRanks[uniqueRanksInHand - 1]);
						cardsUsedInStraight.Add(uniqueRanks[0]);
					}
				}
				for(int card = 0; card < uniqueRanksInHand - 1; card++)
				{
					if(uniqueRanks[card + 1].rank - uniqueRanks[card].rank <= 1 + maxGaps && uniqueRanks[card + 1].rank - uniqueRanks[card].rank > 0)
					{
						cardsInARow++;
						if(!cardsUsedInStraight.Contains(uniqueRanks[card]))
						{
							cardsUsedInStraight.Add(uniqueRanks[card]);
						}
						cardsUsedInStraight.Add(uniqueRanks[card + 1]);
					}
					else
					{
						if(cardsUsedInStraight.Count >= minLength)
						{
							straights.Add(cardsUsedInStraight.ToList());
						}
						cardsInARow = 1;
						cardsUsedInStraight.Clear();
					}
				}
				if(cardsUsedInStraight.Count >= minLength)	//		this here's the bit that makes it so wraps suck, but it is logical. Best straight  
				{											//		is best straight. Like with JQKA2 and straight length of 4, JQKA is an ace high
					straights.Add(cardsUsedInStraight.ToList());//	straight whereas JQKA2 is a 2 high straight, according to prescedent set by wheel.
				}
				if(canWrap && cardsInARow < uniqueRanksInHand)
				{
					if(uniqueRanks[uniqueRanksInHand - 1].rank - uniqueRanks[0].rank >= (12 - maxGaps))
					{
						cardsInARow++;
						if(!cardsUsedInStraight.Contains(uniqueRanks[uniqueRanksInHand - 1]))
						{
							cardsUsedInStraight.Add(uniqueRanks[uniqueRanksInHand - 1]);
						}
						if(!cardsUsedInStraight.Contains(uniqueRanks[0]))
						{
							cardsUsedInStraight.Add(uniqueRanks[0]);
						}
					}
					else
					{
						if(cardsUsedInStraight.Count >= minLength)
						{
							straights.Add(cardsUsedInStraight.ToList());
						}
						cardsInARow = 1;
						cardsUsedInStraight.Clear();
					}
					for(int card = 0; card < uniqueRanksInHand - 2; card++)
					{
						if(uniqueRanks[card + 1].rank - uniqueRanks[card].rank <= 1 + maxGaps && uniqueRanks[card + 1].rank - uniqueRanks[card].rank > 0)
						{
							cardsInARow++;
							if(!cardsUsedInStraight.Contains(uniqueRanks[card]))
							{
								cardsUsedInStraight.Add(uniqueRanks[card]);
							}
							if(!cardsUsedInStraight.Contains(uniqueRanks[card + 1]))
							{
								cardsUsedInStraight.Add(uniqueRanks[card + 1]);
							}
						}
						else
						{
							if(cardsUsedInStraight.Count >= minLength)
							{
								straights.Add(cardsUsedInStraight.ToList());
							}
							cardsInARow = 1;
							cardsUsedInStraight.Clear();
						}
					}
					if(cardsUsedInStraight.Count >= minLength)
					{
						straights.Add(cardsUsedInStraight.ToList());
					}
				}
				else
				{
					if(cardsUsedInStraight.Count >= minLength)
					{
						straights.Add(cardsUsedInStraight.ToList());
					}
				}
				if(straights.Count > 0)
				{
					straights.Sort(new StraightComparer());
					return straights[0];
				}
			}
			else
			{
				return null;
			}
		}
		else
		{
			return null;
		}
		return null;
	}
	public int CompareTwoHands(List<Card> hand1, PlayZone hand1PlayZone, List<Card> hand2, PlayZone hand2PlayZone) // 0 = tie, 1 = hand 1 wins, 2 = hand 2 wins
	{
		hand1.Sort((x, y) =>
		{
			int rankSort = x.rank.CompareTo(y.rank);
			if(rankSort == 0)
			{
				return x.suit.CompareTo(y.suit);
			}
			else
			{
				return rankSort;
			}
		});
		hand2.Sort((x, y) =>
		{
			int rankSort = x.rank.CompareTo(y.rank);
			if(rankSort == 0)
			{
				return x.suit.CompareTo(y.suit);
			}
			else
			{
				return rankSort;
			}
		});
		EvaluateHand(hand1, hand1PlayZone, false, true, true);
		EvaluateHand(hand2, hand2PlayZone, false, true, false);
		int highestHand = -1;
		for(int i = hand1ContainedHands.Length - 1; i >= 0; i--)
		{
			if(hand1ContainedHands[i] != hand2ContainedHands[i])
			{
				if(hand1ContainedHands[i])
				{
					return 1;
				}
				else
				{
					return 2;
				}
			}
			if(hand1ContainedHands[i] && hand2ContainedHands[i])
			{
				highestHand = i;
				break;
			}
		}
		if(highestHand == -1)
		{
			return 0;
		}
		if(highestHand == 4)
		{
			for(int i = 0; i < Mathf.Min(hand1PlayedCards.Count, hand2PlayedCards.Count); i++)
			{
				if(hand1PlayedCards[i].rank != hand2PlayedCards[i].rank)
				{
					break;
				}
				if(i == hand1PlayedCards.Count - 1 || i == hand2PlayedCards.Count - 1)
				{
					if(hand1PlayedCards.Count != hand2PlayedCards.Count)
					{
						if(hand1PlayedCards.Count > hand2PlayedCards.Count)
						{
							return 1;
						}
						else
						{
							return 2;
						}
					}
					List<Card> hand1NonStraightCards = RemoveOneListOfCardsFromAnother(hand1, hand1PlayedCards);
					List<Card> hand2NonStraightCards = RemoveOneListOfCardsFromAnother(hand1, hand1PlayedCards);
					return CompareHighCards(hand1NonStraightCards, hand2NonStraightCards);
				}
			}
			List<List<Card>> bothStraights = new List<List<Card>>();
			bothStraights.Add(hand1PlayedCards);
			bothStraights.Add(hand2PlayedCards);
			bothStraights.Sort(new StraightComparer());
			if(bothStraights[0] == hand1)
			{
				return 1;
			}
			if(bothStraights[0] == hand2)
			{
				return 2;
			}
			Debug.LogWarning("Straight comparison failed");
		}
		for(int i = 0; i < Mathf.Max(hand1PlayedCards.Count, hand2PlayedCards.Count); i++)
		{
			if(i >= hand1PlayedCards.Count || i >= hand2PlayedCards.Count)
			{
				if(i >= hand1PlayedCards.Count)
				{
					return 2;
				}
				else
				{
					return 1;
				}
			}
			if(hand1PlayedCards[i].rank != hand2PlayedCards[i].rank)
			{
				if(hand1PlayedCards[i].rank > hand2PlayedCards[i].rank)
				{
					return 1;
				}
				else
				{
					return 2;
				}
			}
		}
		List<Card> hand1Leftovers = RemoveOneListOfCardsFromAnother(hand1, hand1PlayedCards);
		List<Card> hand2Leftovers = RemoveOneListOfCardsFromAnother(hand2, hand2PlayedCards);
		return CompareHighCards(hand1Leftovers, hand2Leftovers);
	}
	
	public int CompareHighCards(List<Card> hand1, List<Card> hand2)
	{
		for(int i = 0; i < Mathf.Min(hand1.Count, hand2.Count); i++)
		{
			if(hand1[i].rank != hand2[i].rank)
			{
				if(hand1[i].rank > hand2[i].rank)
				{
					return 1;
				}
				else
				{
					return 2;
				}
			}
		}
		if(hand1.Count != hand2.Count)
		{
			if(hand1.Count > hand2.Count)
			{
				return 1;
			}
			else
			{
				return 2;
			}
		}
		return 0;
	}
	
	public List<Card> RemoveOneListOfCardsFromAnother(List<Card> baseList, List<Card> cardsToRemove)
	{
		List<Card> cardsRemaining = baseList;
		for(int i = 0; i < cardsToRemove.Count; i++)
		{
			cardsRemaining.Remove(cardsToRemove[i]);
		}
		return cardsRemaining;
	}
}
