using UnityEngine;
using Fusion;

public class FusionInterface : SimulationBehaviour, IPlayerJoined, IPlayerLeft
{
	public PlayerRef localPlayerRef;
	
    public async void StartLobby(bool quickPlay, bool hostGame = false)
	{
		string roomCode = string.Empty;
		StartGameArgs startGameArgs;
		if(quickPlay)
		{
			startGameArgs = new StartGameArgs()
			{
				GameMode = GameMode.Shared,
				IsVisible = true,
				SessionName = roomCode,
				EnableClientSessionCreation = true,
				PlayerCount = 2,
			};
		}
		else
		{
			if(hostGame)
			{
				roomCode = LocalInterface.instance.CreateLobbyCode(4).ToUpper();
				startGameArgs = new StartGameArgs()
				{
					GameMode = GameMode.Shared,
					IsVisible = false,
					SessionName = roomCode,
					EnableClientSessionCreation = true,
					PlayerCount = 2,
				};
			}
			else
			{
				roomCode = LocalInterface.instance.roomCodeInputField.text.ToUpper();
				if(string.IsNullOrEmpty(roomCode))
				{
					LocalInterface.instance.menu.DisplayError("Invalid Session Input");
					return;
				}
				startGameArgs = new StartGameArgs()
				{
					GameMode = GameMode.Shared,
					IsVisible = false,
					SessionName = roomCode,
					EnableClientSessionCreation = false,
					PlayerCount = 2,
				};
			}
		}
		LocalInterface.instance.localAnimations.HideMainMenu();
		StartGameResult result = await LocalInterface.instance.networkRunner.StartGame(startGameArgs);
		LocalInterface.instance.UpdateLoadingSpinner(false);
		if(result.Ok)
		{
			LocalInterface.instance.menu.disconnectButton.ChangeDisabled(false);
			if(hostGame)
			{
				LocalInterface.instance.UpdateLoadingSpinner(true, $"Waiting for Opponent\nCode = {roomCode}");
			}
			else
			{
				if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
				{
					LocalInterface.instance.UpdateLoadingSpinner(true, $"Searching for Opponent");
				}
			}
		}
		else
		{
			LocalInterface.instance.roomCodeInputField.text = string.Empty;
			LocalInterface.instance.localAnimations.RevealMainMenu();
			LocalInterface.instance.menu.DisplayError(result.ErrorMessage);
			return;
		}
	}
	
	public async void PlayerJoined(PlayerRef player)
	{
		if(player == LocalInterface.instance.networkRunner.LocalPlayer)
		{
			localPlayerRef = player;
			if(LocalInterface.instance.networkRunner.IsSharedModeMasterClient)
			{
				NetworkObject newGameManagerNO = LocalInterface.instance.networkRunner.Spawn(LocalInterface.instance.gameManagerPrefab, Vector3.zero, Quaternion.identity);
				LocalInterface.instance.gameManager = newGameManagerNO.GetComponent<GameManager>();
				NetworkObject newMasterClientPlayerNO = LocalInterface.instance.networkRunner.Spawn(LocalInterface.instance.playerPrefab, Vector3.zero, Quaternion.identity);
				LocalInterface.instance.gameManager.player1NO = newMasterClientPlayerNO;
				Player newMasterClientPlayer = newMasterClientPlayerNO.GetComponent<Player>();
				newMasterClientPlayer.playerName = LocalInterface.instance.localPlayerName;
				newMasterClientPlayer.owningPlayerRef = localPlayerRef;
				LocalInterface.instance.localPlayZone.player = newMasterClientPlayer;
				newMasterClientPlayer.hearts = 500f;
				newMasterClientPlayer.diamonds = 200f;
				
				NetworkObject newClientPlayerNO = LocalInterface.instance.networkRunner.Spawn(LocalInterface.instance.playerPrefab, Vector3.zero, Quaternion.identity);
				LocalInterface.instance.gameManager.player2NO = newClientPlayerNO;
				Player newClientPlayer = newClientPlayerNO.GetComponent<Player>();
				LocalInterface.instance.opponentPlayZone.player = newClientPlayer;
				newClientPlayer.hearts = 500f;
				newClientPlayer.diamonds = 200f;
			}
			else
			{
				GameObject gameManagerGO = GameObject.FindWithTag("GameManager");
				while(gameManagerGO == null)
				{
					await Awaitable.NextFrameAsync();
					gameManagerGO = GameObject.FindWithTag("GameManager");
				}
				LocalInterface.instance.gameManager = gameManagerGO.GetComponent<GameManager>();
				LocalInterface.instance.gameManager.SendPlayerNameToMasterRpc(player, LocalInterface.instance.localPlayerName);
				LocalInterface.instance.localPlayZone.player = LocalInterface.instance.gameManager.GetPlayer();
				LocalInterface.instance.opponentPlayZone.player = LocalInterface.instance.gameManager.GetPlayer(false);
				LocalInterface.instance.gameManager.GetPlayer().OnCurrencyChanged();
			}
		}
		else
		{
			LocalInterface.instance.UpdateLoadingSpinner(false);
		}
	}
	
	public void PlayerLeft(PlayerRef player)
	{
		
	}
}
