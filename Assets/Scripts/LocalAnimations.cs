using UnityEngine;
using System.Collections;

public class LocalAnimations : MonoBehaviour
{
	public float animationTime;
	public AnimationCurve animationCurve;
	
	public GameObject mainMenuCanvasGO;
	public GameObject gameplayCanvasGO;
	public RectTransform mainMenuRT;
	public RectTransform logoRT;
	public RectTransform selfPromotionRT;
	public Vector2[] mainMenuPositions; // 0 is off screen, 1 is onscreen
	public Vector2[] localHandPositions; // 0 is off screen, 1 is onscreen
	public Vector2[] localCardParentPositions; // 0 is off screen, 1 is onscreen
	public Vector2[] localPlayZonePositions; // 0 is off screen, 1 is onscreen before showdown, 2 is onscreen during showdown without special card zones, 3 is onscreen during showdown with special card zones
	public Vector2[] opponentPlayZonePositions; // 0 is off screen, 1 is onscreen during showdown
	public Vector2[] localHandPowerPositions; // 0 is off screen, 1 is onscreen before showdown, 2 is onscreen during showdown
	public Vector2[] opponentHandPowerPositions; // 0 is off screen, 1 is onscreen during showdown
	public Vector2[] shopPositions; // 0 is off screen, 1 is onscreen
	
	public delegate void CallbackFunction();
	
	void Start()
	{
		RevealMainMenu();
		gameplayCanvasGO.SetActive(false);
	}
	
	public void HideMainMenu()
	{
		mainMenuCanvasGO.SetActive(true);
		LocalInterface.instance.roomCodeInputField.interactable = false;
		LocalInterface.instance.playerNameInputField.interactable = false;
		LocalInterface.instance.quickJoinButton.ChangeDisabled(true);
		LocalInterface.instance.hostGameButton.ChangeDisabled(true);
		LocalInterface.instance.joinGameButton.ChangeDisabled(true);
		StartCoroutine(MoveRectTransform(mainMenuRT, mainMenuPositions[1], mainMenuPositions[0], DisableMainMenuCanvas));
	}
	
    public void RevealMainMenu()
	{
		mainMenuCanvasGO.SetActive(true);
		LocalInterface.instance.roomCodeInputField.interactable = false;
		LocalInterface.instance.playerNameInputField.interactable = false;
		LocalInterface.instance.quickJoinButton.ChangeDisabled(true);
		LocalInterface.instance.hostGameButton.ChangeDisabled(true);
		LocalInterface.instance.joinGameButton.ChangeDisabled(true);
		StartCoroutine(MoveRectTransform(mainMenuRT, mainMenuPositions[0], mainMenuPositions[1], EnableMainMenuInteraction));
	}
	
	public void HideGameplayInterface()
	{
		gameplayCanvasGO.SetActive(false);
	}
	
	public void RevealGameplayInterface()
	{
		gameplayCanvasGO.SetActive(true);
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.rt, localHandPositions[0], localHandPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.cardParent, localCardParentPositions[0], localCardParentPositions[1]));
		if(LocalInterface.instance.localPlayZone.specialCardDropZones[0].gameObject.activeSelf)
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[0], localPlayZonePositions[2]));
		}
		else
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[0], localPlayZonePositions[1]));
		}
		LocalInterface.instance.opponentPlayZone.rt.anchoredPosition = opponentPlayZonePositions[0];
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.handPower.rt, localHandPowerPositions[0], localHandPowerPositions[1]));
		LocalInterface.instance.opponentPlayZone.handPower.rt.anchoredPosition = opponentHandPowerPositions[0];
	}
	
	public void DisableMainMenuCanvas()
	{
		mainMenuCanvasGO.SetActive(false);
	}
	
	public void EnableMainMenuInteraction()
	{
		LocalInterface.instance.roomCodeInputField.interactable = true;
		LocalInterface.instance.playerNameInputField.interactable = true;
		LocalInterface.instance.MainMenuInputUpdated();
	}
	
	public IEnumerator MoveRectTransform(RectTransform rt, Vector2 startPosition, Vector3 endPosition, CallbackFunction endFunction = null)
	{
		float t = 0;
		while(t < animationTime)
		{
			t += Time.deltaTime;
			rt.anchoredPosition = Vector2.Lerp(startPosition, endPosition, animationCurve.Evaluate(t / animationTime));
			yield return null;
		}
		rt.anchoredPosition = endPosition;
		if(endFunction != null)
		{
			endFunction();
		}
	}
	
	public void RevealShowdown()
	{
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.rt, localHandPositions[1], localHandPositions[0]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.cardParent, localCardParentPositions[1], localCardParentPositions[0]));
		if(LocalInterface.instance.localPlayZone.specialCardDropZones[0].gameObject.activeSelf)
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[1], localPlayZonePositions[3]));
		}
		else
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[1], localPlayZonePositions[2]));
		}
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.rt, opponentPlayZonePositions[0], opponentPlayZonePositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.handPower.rt, localHandPowerPositions[1], localHandPowerPositions[2]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.handPower.rt, opponentHandPowerPositions[0], opponentHandPowerPositions[1]));
	}
	
	public void HideShowdown()
	{
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.rt, localHandPositions[0], localHandPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.cardParent, localCardParentPositions[0], localCardParentPositions[1]));
		if(LocalInterface.instance.localPlayZone.specialCardDropZones[0].gameObject.activeSelf)
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[3], localPlayZonePositions[1]));
		}
		else
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[2], localPlayZonePositions[1]));
		}
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.rt, opponentPlayZonePositions[1], opponentPlayZonePositions[0]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.handPower.rt, localHandPowerPositions[2], localHandPowerPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.handPower.rt, opponentHandPowerPositions[1], opponentHandPowerPositions[0]));
	}
	
	public void RevealShop()
	{
		if(LocalInterface.instance.localPlayZone.specialCardDropZones[0].gameObject.activeSelf)
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[3], localPlayZonePositions[0]));
		}
		else
		{
			StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[2], localPlayZonePositions[0]));
		}
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.rt, opponentPlayZonePositions[1], opponentPlayZonePositions[0]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.handPower.rt, localHandPowerPositions[2], localHandPowerPositions[0]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.opponentPlayZone.handPower.rt, opponentHandPowerPositions[1], opponentHandPowerPositions[0]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.shop.rt, shopPositions[0], shopPositions[1]));
	}
	
	public void HideShop()
	{
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.rt, localHandPositions[0], localHandPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localHand.cardParent, localCardParentPositions[0], localCardParentPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.rt, localPlayZonePositions[0], localPlayZonePositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.localPlayZone.handPower.rt, localHandPowerPositions[0], localHandPowerPositions[1]));
		StartCoroutine(MoveRectTransform(LocalInterface.instance.shop.rt, shopPositions[1], shopPositions[0]));
	}
	
	public void ScaleRTFast(RectTransform rt)
	{
		StartCoroutine(ScaleRTFastCoroutine(rt));
	}
	
	public IEnumerator ScaleRTFastCoroutine(RectTransform rt)
	{
		float t = 0;
		float scaleAnimationTimeFactor = 0.15f;
		float scaleMaximumIncrease = 1f;
		while(t < animationTime * scaleAnimationTimeFactor)
		{
			t += Time.deltaTime;
			rt.localScale = new Vector2(1f + (t / (animationTime * scaleAnimationTimeFactor) * scaleMaximumIncrease),1f + (t / (animationTime * scaleAnimationTimeFactor) * scaleMaximumIncrease));
			yield return null;
		}
		t = 0;
		while(t < animationTime * scaleAnimationTimeFactor)
		{
			t += Time.deltaTime;
			rt.localScale = new Vector2(1f + scaleMaximumIncrease - (t / (animationTime * scaleAnimationTimeFactor) * scaleMaximumIncrease),1f + scaleMaximumIncrease - (t / (animationTime * scaleAnimationTimeFactor) * scaleMaximumIncrease));
			yield return null;
		}
		rt.localScale = Vector2.one;
	}
}
