using UnityEngine;
using Fusion;
using TMPro;
using System.Collections;
using Unity.Multiplayer.Playmode;
using System.Collections.Generic;

public class LocalInterface : MonoBehaviour
{
	public string version;
	public bool quickMatchASAP;
	
	
	public string localPlayerName {get;set;}
	
	// Singleton references
	public Menu menu;
	public FusionInterface fusionInterface;
	public GameManager gameManager;
	public NetworkRunner networkRunner;
	public LocalAnimations localAnimations;
	public RoundInformation roundInformation;
	public GameplayHelper gameplayHelper;
	public Baubles baubles;
	public LocalHand localHand;
	public PlayZone localPlayZone;
	public PlayZone opponentPlayZone;
	public DeckPreview deckPreview;
	public MouseOverDeck localDeckMouseOver;
	public MouseOverDeck localDiscardPileMouseOver;
	public HandEvaluation handEvaluation;
	public WinnerGraphic winnerGraphic;
	public Shop shop;
	
	// Prefabs
	public NetworkRunner networkRunnerPrefab;
	public GameObject playerPrefab;
	public GameObject gameManagerPrefab;
	
	public GameObject loadingSpinnerGO;
	public Label loadingSpinnerLabel;
	
	public Label versionLabel;
	
	public TMP_InputField roomCodeInputField;
	public TMP_InputField playerNameInputField;
	
	public MovingButton quickJoinButton;
	public MovingButton hostGameButton;
	public MovingButton joinGameButton;
	
	public Color[] suitColors; // ♠ = Black ♣ = Green ♥ = Red ♦ = Blue
	public Color defaultTextColor;
	public char[] unambiguousCharacters;
	public Vector2 referenceResolution;
	public float distanceDifferenceOfSelectedCard;
	public Vector3 scaleOfExpandedCard;
	public float cardExpansionTime;
	public float epsilon;
	
	public Label localHearts;
	public Label localSpades;
	public Label localDiamonds;
	public Label opponentHearts;
	public Label opponentSpades;
	public Label opponentDiamonds;

    public static LocalInterface instance;
	void Awake()
	{
		instance = this;
		var mppmTag = CurrentPlayer.ReadOnlyTags();
		if(mppmTag[0] == "p1")
		{
			playerNameInputField.text = "p1";
			localPlayerName = "p1";
		}
		if(mppmTag[0] == "p2")
		{
			playerNameInputField.text = "p2";
			localPlayerName = "p2";
		}
		if(mppmTag[0] == "p3")
		{
			playerNameInputField.text = "p3";
			localPlayerName = "p3";
		}
		if(mppmTag[0] == "p4")
		{
			playerNameInputField.text = "p4";
			localPlayerName = "p4";
		}
	}
	
	void Start()
	{
		versionLabel.ChangeText($"Version\n{version}");
		
		if(quickMatchASAP)
		{
			var mppmTag = CurrentPlayer.ReadOnlyTags();
			if(mppmTag[0] == "p1")
			{
				QuickPlayGame();
			}
			if(mppmTag[0] == "p2")
			{
				StartCoroutine(StartQuickGameAfterDelay(2));
			}
		}
	}
	
	public IEnumerator StartQuickGameAfterDelay(float delay)
	{
		yield return new WaitForSeconds(delay);
		QuickPlayGame();
	}
	
	public void MainMenuInputUpdated()
	{
		localPlayerName = playerNameInputField.text;
		if(playerNameInputField.text.Length > 0)
		{
			hostGameButton.ChangeDisabled(false);
			quickJoinButton.ChangeDisabled(false);
			if(roomCodeInputField.text.Length == 4)
			{
				joinGameButton.ChangeDisabled(false);
			}
			else
			{
				joinGameButton.ChangeDisabled(true);
			}
		}
		else
		{
			quickJoinButton.ChangeDisabled(true);
			hostGameButton.ChangeDisabled(true);
			joinGameButton.ChangeDisabled(true);
		}
	}
	
	public string CreateLobbyCode(int numberOfChars)
	{
		string lobbyCode = string.Empty;
		while(lobbyCode.Length < numberOfChars)
		{
			lobbyCode += unambiguousCharacters[UnityEngine.Random.Range(0, unambiguousCharacters.Length)];
		}
		return lobbyCode;
	}
	
	public void QuickPlayGame()
	{
		UpdateLoadingSpinner(true, "Connecting to Network");
		if(networkRunner != null)
		{
			Destroy(networkRunner.gameObject);
		}
		networkRunner = Instantiate(networkRunnerPrefab, Vector3.zero, Quaternion.identity);
		fusionInterface = networkRunner.GetComponent<FusionInterface>();
		
		fusionInterface.StartLobby(true);
	}
	
	public void StartPrivateGame(bool hostGame)
	{
		UpdateLoadingSpinner(true, hostGame ? "Setting Up Room" : "Joining Room");
		if(networkRunner != null)
		{
			Destroy(networkRunner.gameObject);
		}
		networkRunner = Instantiate(networkRunnerPrefab, Vector3.zero, Quaternion.identity);
		fusionInterface = networkRunner.GetComponent<FusionInterface>();
		
		fusionInterface.StartLobby(false, hostGame);
	}
	
	public void UpdateLoadingSpinner(bool active, string message = "")
	{
		loadingSpinnerGO.SetActive(active);
		if(active)
		{
			loadingSpinnerLabel.ChangeText(message);
		}
	}
	
	public void DisconnectClicked()
	{
		networkRunner.Shutdown();
		if(localAnimations.gameplayCanvasGO.activeSelf)
		{
			localAnimations.HideGameplayInterface();
		}
		List<LocalCard> cardsInHand = localHand.GetAllCardsInHand();
		for(int i = 0; i < cardsInHand.Count; i++)
		{
			Destroy(cardsInHand[i].gameObject);
		}
		StartCoroutine(RevealMainMenu(localAnimations.animationTime));
		menu.disconnectButton.ChangeDisabled(true);
		menu.interactionBlocker.SetActive(false);
		menu.menuObject.SetActive(false);
	}
	
	public IEnumerator RevealMainMenu(float delay)
	{
		float t = 0;
		while(t < delay)
		{
			t += Time.deltaTime;
			yield return null;
		}
		localAnimations.RevealMainMenu();
	}
	
	public void TwitterClicked()
	{
		Application.OpenURL("https://twitter.com/SilverDubloons");
	}
	
	public void KoFiClicked()
	{
		Application.OpenURL("https://ko-fi.com/silverdubloons");
	}
	
	public void DiscordClicked()
	{
		Application.OpenURL("https://discord.gg/TdJJBgbWTf");
	}
	
	public string ConvertFloatToString(float f)
	{
		string prefix = "";
		if(f < 0)
		{
			prefix = "-";
		}
		f = Mathf.Abs(f);
		string suffix = "";
		string formattedNumber = "";
		if(f >= 1000000000000000)
		{
			suffix = "e" + (Mathf.Floor(Mathf.Log10(f) / 3) * 3).ToString();
			float exponentNumber = (f / Mathf.Pow(10, Mathf.Floor(Mathf.Log10(f) / 3) * 3));
			if(exponentNumber > 100)
			{
				formattedNumber = (f / Mathf.Pow(10, Mathf.Floor(Mathf.Log10(f) / 3) * 3)).ToString("0");
			}
			else if(exponentNumber > 10)
			{
				formattedNumber = (f / Mathf.Pow(10, Mathf.Floor(Mathf.Log10(f) / 3) * 3)).ToString("0.#");
			}
			else
			{
				formattedNumber = (f / Mathf.Pow(10, Mathf.Floor(Mathf.Log10(f) / 3) * 3)).ToString("0.##");
			}
		}
		else if(f >= 100000000000000)
		{
			formattedNumber = (f/1000000000000f).ToString("0");
			suffix = "T";
		}
		else if(f >= 10000000000000)
		{
			formattedNumber = (f/1000000000000f).ToString("0.#");
			suffix = "T";
		}
		else if(f >= 1000000000000)
		{
			formattedNumber = (f/1000000000000f).ToString("0.##");
			suffix = "T";
		}
		else if(f >= 100000000000)
		{
			formattedNumber = (f/1000000000f).ToString("0");
			suffix = "B";
		}
		else if(f >= 10000000000)
		{
			formattedNumber = (f/1000000000f).ToString("0.#");
			suffix = "B";
		}
		else if(f >= 1000000000)
		{
			formattedNumber = (f/1000000000f).ToString("0.##");
			suffix = "B";
		}
		else if(f >= 100000000)
		{
			formattedNumber = (f/1000000f).ToString("0");
			suffix = "M";
		}
		else if(f >= 10000000)
		{
			formattedNumber = (f/1000000f).ToString("0.#");
			suffix = "M";
		}
		else if(f >= 1000000)
		{
			formattedNumber = (f/1000000f).ToString("0.##");
			suffix = "M";
		}
		else if(f >= 100000)
		{
			formattedNumber = (f/1000f).ToString("0");
			suffix = "K";
		}
		else if(f > 100)
		{
			formattedNumber = f.ToString("0");
		}
		else if(f > 10)
		{
			formattedNumber = f.ToString("0.#");
		}
		else if(f > 1)
		{
			formattedNumber = f.ToString("0.##");
		}
		else
		{
			formattedNumber = f.ToString("0.###");
		}
		return prefix + formattedNumber + "" + suffix; // at < 100e longest string output is 7 digits ex 3.14e18
	}
	
	public string ConvertRankAndSuitToString(byte rank, byte suit)
	{
		string cardString = string.Empty;
		switch(rank)
		{
			case 0:
				cardString += "2";
				break;
			case 1:
				cardString += "3";
				break;
			case 2:
				cardString += "4";
				break;
			case 3:
				cardString += "5";
				break;
			case 4:
				cardString += "6";
				break;
			case 5:
				cardString += "7";
				break;
			case 6:
				cardString += "8";
				break;
			case 7:
				cardString += "9";
				break;
			case 8:
				cardString += "T";
				break;
			case 9:
				cardString += "J";
				break;
			case 10:
				cardString += "Q";
				break;
			case 11:
				cardString += "K";
				break;
			case 12:
				cardString += "A";
				break;
			default:
				cardString += "?";
				break;
		}
		switch(suit)
		{
			case 0:
				cardString += "s";
				break;
			case 1:
				cardString += "c";
				break;
			case 2:
				cardString += "h";
				break;
			case 3:
				cardString += "d";
				break;
			case 4:
				cardString += "r";
				break;
			default:
				cardString += "?";
				break;
		}
		return cardString;
	}
}
