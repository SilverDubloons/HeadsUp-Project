using UnityEngine;
using Fusion;
using static Player;
using System.Collections.Generic;

public class GameManager : NetworkBehaviour
{
	[Networked] public NetworkObject player1NO {get;set;} // player 1 is the original master client
	[Networked] public NetworkObject player2NO {get;set;}
	[Networked] [OnChangedRender(nameof(OnCurrentRoundChanged))] public int currentRound {get;set;} = -10;
	[Networked] [OnChangedRender(nameof(OnCurrentHandChanged))] public int currentHand {get;set;} = -10;
	[Networked] [Capacity(3)] public NetworkArray<int> handWinners {get;}
	[Networked] TickTimer startNextRoundTimer {get;set;}
	[Networked] TickTimer startNextHandTimer {get;set;}
	[Networked] public float inGameAnimationTime {get;set;}
	[Networked] public bool showdownStarted {get;set;}
	[Networked] TickTimer showdownStageTimer {get;set;}
	[Networked] [OnChangedRender(nameof(OnShowdownStageChanged))] public int showdownStage {get;set;}
	[Networked] [Capacity(3)] public NetworkArray<byte> currentRoundBonusSuits {get;}
	
	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void SendPlayerNameToMasterRpc(PlayerRef player, string playerName)
    {
		Player clientPlayer = player2NO.GetComponent<Player>();
		clientPlayer.playerName = playerName;
		clientPlayer.owningPlayerRef = player;
		StartNewGame();
	}
	
	[Rpc(RpcSources.StateAuthority, RpcTargets.All)]
	public void RevealGameplayRpc()
	{
		LocalInterface.instance.localPlayZone.ResizePlayZone();
		LocalInterface.instance.opponentPlayZone.ResizePlayZone();
		LocalInterface.instance.localAnimations.RevealGameplayInterface();
	}
	
	public override void FixedUpdateNetwork()
	{
		if(startNextHandTimer.Expired(LocalInterface.instance.networkRunner))
		{
			StartNewHand();
			startNextHandTimer = TickTimer.None;
		}
		if(showdownStageTimer.Expired(LocalInterface.instance.networkRunner))
		{
			showdownStage++;
			showdownStageTimer = TickTimer.None;
		}
	}
	
	public Player GetPlayer(bool local = true)
	{
		Player player1 = player1NO.GetComponent<Player>();
		Player player2 = player2NO.GetComponent<Player>();
		if(LocalInterface.instance.fusionInterface.localPlayerRef == player1.owningPlayerRef)
		{
			if(local)
			{
				return player1;
			}
			else
			{
				return player2;
			}
		}
		else
		{
			if(local)
			{
				return player2;
			}
			else
			{
				return player1;
			}
		}
	}
	
	public void StartNewGame()
	{
		Player player1 = player1NO.GetComponent<Player>();
		player1.InitializeDeck();
		player1.discardsRemaining = LocalInterface.instance.gameplayHelper.baseDiscards;
		Player player2 = player2NO.GetComponent<Player>();
		player2.InitializeDeck();
		player2.discardsRemaining = LocalInterface.instance.gameplayHelper.baseDiscards;
		RevealGameplayRpc();
		inGameAnimationTime = LocalInterface.instance.localAnimations.animationTime;
		for(int i = 0; i < 3; i++)
		{
			currentRoundBonusSuits.Set(i, (byte)255);
		}
		currentRound = 0;
		StartNewRound();
		startNextHandTimer = TickTimer.CreateFromSeconds(LocalInterface.instance.networkRunner, inGameAnimationTime * 1.2f);
	}
	
	public void StartNewRound()
	{
		player1NO.GetComponent<Player>().ShuffleDeck();
		player2NO.GetComponent<Player>().ShuffleDeck();
		byte missingSuitFromLastRound = 255;
		if(currentRound > 0)
		{
			missingSuitFromLastRound = (byte)(6 - currentRoundBonusSuits[0] - currentRoundBonusSuits[1] - currentRoundBonusSuits[2]);
		}
		byte[] randomThreeSuits = LocalInterface.instance.gameplayHelper.GetRandomizedByteArray(4);
		while(randomThreeSuits[3] == missingSuitFromLastRound)
		{
			randomThreeSuits = LocalInterface.instance.gameplayHelper.GetRandomizedByteArray(4);
		}
		for(int i = 0; i < 3; i++)
		{
			currentRoundBonusSuits.Set(i, randomThreeSuits[i]);
		}
		currentHand = -1;
		currentRound++;
	}
	
	public void OnCurrentRoundChanged()
	{
		LocalInterface.instance.localPlayZone.HandUpdated();
		LocalInterface.instance.roundInformation.StartNewRound(currentRound, ConvertNetworkArrayToByteArray(currentRoundBonusSuits));
	}
	
	public byte[] ConvertNetworkArrayToByteArray(NetworkArray<byte> networkArray)
	{
		byte[] byteArray = new byte[networkArray.Length];
		for(int i = 0; i < networkArray.Length; i++)
		{
			byteArray[i] = networkArray[i];
		}
		return byteArray;
	}
	
	public void StartNewHand()
	{
		Debug.Log($"StartNewHand currentHand = {currentHand}");
		showdownStage = -1;
		currentHand++;
		Player player1 = player1NO.GetComponent<Player>();
		player1.DrawToFullHand();
		player1.handLockedIn = false;
		player1.spades = 0;
		Player player2 = player2NO.GetComponent<Player>();
		player2.DrawToFullHand();
		player2.handLockedIn = false;
		player2.spades = 0;
		showdownStarted = false;
	}
	
	public void OnCurrentHandChanged()
	{
		LocalInterface.instance.localPlayZone.HandUpdated();
		LocalInterface.instance.localPlayZone.ChangeLockStatus(false);
		LocalInterface.instance.roundInformation.ChangeRoundLights(currentHand);
		LocalInterface.instance.localPlayZone.handPower.ResetHandPowerLabelColors();
		LocalInterface.instance.opponentPlayZone.handPower.ResetHandPowerLabelColors();
	}
	
	[Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RequestShowdownStartRpc()
    {
		Showdown();
	}
	
	public void Showdown()
	{
		if(showdownStarted)
		{
			return;
		}
		showdownStarted = true;
		showdownStage = 0;
		showdownStageTimer = TickTimer.CreateFromSeconds(LocalInterface.instance.networkRunner, inGameAnimationTime);
	}

	public void OnShowdownStageChanged()
	{
		Debug.Log($"OnShowdownStageChanged showdownStage = {showdownStage}");
		Player player1 = player1NO.GetComponent<Player>();
		Player player2 = player2NO.GetComponent<Player>();
		switch(showdownStage)
		{
			case 0:
				// hide hand, reveal enemy play zone, put hand values in right place
				LocalInterface.instance.localAnimations.RevealShowdown();
				SetupNextShowdownStageTimer(1.5f);
				break;
			case 1:
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					Debug.Log($"Determining winner, I am the master client");
					List<Card> p1Cards = new List<Card>();
					for(int i = 0; i < player1.cardsPlayedThisRound; i++)
					{
						p1Cards.Add(player1.deck[player1.lockedInCardIndices[i]]);
					}
					List<Card> p2Cards = new List<Card>();
					for(int i = 0; i < player2.cardsPlayedThisRound; i++)
					{
						p2Cards.Add(player2.deck[player2.lockedInCardIndices[i]]);
					}
					PlayZone p1PlayZone;
					PlayZone p2PlayZone;
					if(LocalInterface.instance.localPlayZone.player == player1)
					{
						p1PlayZone = LocalInterface.instance.localPlayZone;
						p2PlayZone = LocalInterface.instance.opponentPlayZone;
					}
					else
					{
						p2PlayZone = LocalInterface.instance.localPlayZone;
						p1PlayZone = LocalInterface.instance.opponentPlayZone;
					}
					int handWinner = LocalInterface.instance.handEvaluation.CompareTwoHands(p1Cards, p1PlayZone, p2Cards, p2PlayZone);
					LocalInterface.instance.winnerGraphic.StartWinnerGraphic(handWinner);
					handWinners.Set(currentHand, handWinner);
					LocalInterface.instance.roundInformation.ChangeRoundLight(currentHand);
					DeclareWinnerRpc(handWinner);
					Debug.Log($"handWinner = {handWinner}");
				}
				SetupNextShowdownStageTimer(2f);
				break;
			case 2:
				// spades
				Debug.Log($"spades. player1.baseValues[0] = {player1.baseValues[0]} player1.multipliers[0] = {player1.multipliers[0]} player2.baseValues[0] = {player2.baseValues[0]} player2.multipliers[0] = {player2.multipliers[0]} handWinners[currentHand] = {handWinners[currentHand]} currentRoundBonusSuits[currentHand] = {currentRoundBonusSuits[currentHand]}");
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					if(player1.baseValues[0] > LocalInterface.instance.epsilon || player2.baseValues[0] > LocalInterface.instance.epsilon)
					{
						player1.spades += player1.baseValues[0] * player1.multipliers[0] * (handWinners[currentHand] == 1 && currentRoundBonusSuits[currentHand] == 0 ? 2 : 1);
						player2.spades += player2.baseValues[0] * player2.multipliers[0] * (handWinners[currentHand] == 2 && currentRoundBonusSuits[currentHand] == 0 ? 2 : 1);
						SetupNextShowdownStageTimer();
					}
					else
					{
						SetupNextShowdownStageTimer(0.1f);
					}
				}
				break;
			case 3:
				// clubs
				Debug.Log($"clubs. player1.baseValues[1] = {player1.baseValues[1]} player1.multipliers[1] = {player1.multipliers[1]} player2.baseValues[1] = {player2.baseValues[1]} player2.multipliers[1] = {player2.multipliers[1]} handWinners[currentHand] = {handWinners[currentHand]} currentRoundBonusSuits[currentHand] = {currentRoundBonusSuits[currentHand]} player1.spades = {player1.spades} player2.spades = {player2.spades}");
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					if(player1.baseValues[1] > LocalInterface.instance.epsilon || player2.baseValues[1] > LocalInterface.instance.epsilon)
					{
						float p1Clubs = player1.baseValues[1] * player1.multipliers[1] * (handWinners[currentHand] == 1 && currentRoundBonusSuits[currentHand] == 1 ? 2 : 1);
						float p1DamageToSpades = Mathf.Min(p1Clubs, player2.spades);
						player2.spades -= p1DamageToSpades;
						p1Clubs -= p1DamageToSpades;
						player2.hearts -= p1Clubs;
						float p2Clubs = player2.baseValues[1] * player2.multipliers[1] * (handWinners[currentHand] == 2 && currentRoundBonusSuits[currentHand] == 1 ? 2 : 1);
						float p2DamageToSpades = Mathf.Min(p2Clubs, player1.spades);
						player1.spades -= p2DamageToSpades;
						p2Clubs -= p2DamageToSpades;
						player1.hearts -= p2Clubs;
						SetupNextShowdownStageTimer();
					}
					else
					{
						SetupNextShowdownStageTimer(0.1f);
					}
				}
				break;
			case 4:
				// hearts
				Debug.Log($"hearts. player1.baseValues[2] = {player1.baseValues[2]} player1.multipliers[2] = {player1.multipliers[2]} player2.baseValues[2] = {player2.baseValues[2]} player2.multipliers[2] = {player2.multipliers[2]} handWinners[currentHand] = {handWinners[currentHand]} currentRoundBonusSuits[currentHand] = {currentRoundBonusSuits[currentHand]} player1.hearts = {player1.hearts} player2.hearts = {player2.hearts}");
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					if(player1.baseValues[2] > LocalInterface.instance.epsilon || player2.baseValues[2] > LocalInterface.instance.epsilon)
					{
						player1.hearts += player1.baseValues[2] * player1.multipliers[2] * (handWinners[currentHand] == 1 && currentRoundBonusSuits[currentHand] == 2 ? 2 : 1);
						player2.hearts += player2.baseValues[2] * player2.multipliers[2] * (handWinners[currentHand] == 2 && currentRoundBonusSuits[currentHand] == 2 ? 2 : 1);
						SetupNextShowdownStageTimer();
					}
					else
					{
						SetupNextShowdownStageTimer(0.1f);
					}
				}
				break;
			case 5:
				// diamonds
				Debug.Log($"diamonds. player1.baseValues[3] = {player1.baseValues[3]} player1.multipliers[3] = {player1.multipliers[3]} player2.baseValues[3] = {player2.baseValues[3]} player2.multipliers[3] = {player2.multipliers[3]} handWinners[currentHand] = {handWinners[currentHand]} currentRoundBonusSuits[currentHand] = {currentRoundBonusSuits[currentHand]} player1.diamonds = {player1.diamonds} player2.diamonds = {player2.diamonds}");
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					if(player1.baseValues[3] > LocalInterface.instance.epsilon || player2.baseValues[3] > LocalInterface.instance.epsilon)
					{
						player1.diamonds += player1.baseValues[3] * player1.multipliers[3] * (handWinners[currentHand] == 1 && currentRoundBonusSuits[currentHand] == 3 ? 2 : 1);
						player2.diamonds += player2.baseValues[3] * player2.multipliers[3] * (handWinners[currentHand] == 2 && currentRoundBonusSuits[currentHand] == 3 ? 2 : 1);
						SetupNextShowdownStageTimer(3f);
					}
					else
					{
						SetupNextShowdownStageTimer(0.1f);
					}
				}
				break;
			case 6:
				// hide showdown
				if(currentHand < 2)
				{
					LocalInterface.instance.localAnimations.HideShowdown();
				}
				else
				{
					LocalInterface.instance.localPlayZone.HandIsOver();
					// hide all gameplay ui
				}
				SetupNextShowdownStageTimer();
				break;
			case 7:
				if(currentHand < 2)
				{
					LocalInterface.instance.localPlayZone.HandIsOver();
					SetupNextShowdownStageTimer(0.5f);
				}
				else
				{
					// go to shop
					Debug.Log("headin' down to the ol' shop there eh");
					SetupNextShowdownStageTimer(0, true);
				}
				
				break;
				case 8:
				StartNewHand();
				SetupNextShowdownStageTimer(0, true);
				break;
		}
	}
	
	[Rpc(RpcSources.StateAuthority, RpcTargets.Proxies)]
    public void DeclareWinnerRpc(int handWinner)
    {
		LocalInterface.instance.roundInformation.ChangeRoundLight(currentHand);
		LocalInterface.instance.winnerGraphic.StartWinnerGraphic(handWinner);
		Showdown();
	}
	
	public void SetupNextShowdownStageTimer(float animationTimeFactor = 1f, bool stopTimer = false)
	{
		if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
		{
			if(stopTimer)
			{
				showdownStageTimer = TickTimer.None;
			}
			else
			{
				showdownStageTimer = TickTimer.CreateFromSeconds(LocalInterface.instance.networkRunner, inGameAnimationTime * animationTimeFactor);
			}
		}
	}
}
