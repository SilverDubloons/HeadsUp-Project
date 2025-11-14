using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System;

public class LocalCard : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public byte rank;
	public byte suit;
	public bool isSpecialCard;
	public byte specialCardNumber;
	public float[] cardBaseValue;
	public float[] cardMultiplier;
	public Guid id;
	public byte playerDeckIndex;
	public RectTransform rt;
	public Image rankImage;
	public RectTransform rankImageRT;
	public Image bigSuitImage;
	public RectTransform bigSuitImageRT;
	public Image detailImage;
	public RectTransform detailImageRT;
	public GameObject front;
	public GameObject back;
	public bool canMove;
	public bool faceDown;
	public bool cardIsInShop;
	public int originalSiblingIndex;
	public DropZone dropZonePlacedIn;
	
	private IEnumerator moveCoroutine;
	public bool moving;
	
	public void StartMove(Vector2 destination, Vector3 destinationRotation, bool canMoveAtEnd = true, bool destroyAtEnd = false)
	{
		if(moving)
		{
			StopCoroutine(moveCoroutine);
		}
		moveCoroutine = MoveCard(destination, destinationRotation, canMoveAtEnd, destroyAtEnd);
		StartCoroutine(moveCoroutine);
	}
	
	public IEnumerator MoveCard(Vector2 destination, Vector3 destinationRotation, bool canMoveAtEnd = true, bool destroyAtEnd = false)
	{
		canMove = false;
		moving = true;
		Quaternion originalRotationQ = rt.localRotation;
		Quaternion destinationRotationQ = Quaternion.Euler(destinationRotation);
		Vector2 originalPosition = rt.anchoredPosition;
		float t = 0;
		float moveTime = LocalInterface.instance.localAnimations.animationTime / 5f;
		while(t < moveTime)
		{
			t += Time.deltaTime;
			rt.localRotation = Quaternion.Lerp(originalRotationQ, destinationRotationQ, t / moveTime);
			rt.anchoredPosition = Vector2.Lerp(originalPosition, destination, t / moveTime);
			yield return null;
		}
		rt.localRotation = destinationRotationQ;
		rt.anchoredPosition = destination;
		moving = false;
		canMove = canMoveAtEnd;
		if(destroyAtEnd)
		{
			Destroy(this.gameObject);
		}
	}
	
	public void ChangeCanMove(bool canCardMove)
	{
		if(!canCardMove)
		{
			rt.localScale = Vector3.one;
		}
		canMove = canCardMove;
	}
	
	public void ChangeFaceDown(bool isFaceDown)
	{
		faceDown = isFaceDown;
		front.SetActive(!faceDown);
		back.SetActive(faceDown);
	}
	
	public IEnumerator Flip(bool allowMovementAfterwards = true)
	{
		ChangeCanMove(false);
		Vector3 originalScale = rt.localScale;
		Vector3 destinationScale = rt.localScale;
		destinationScale.x = 0;
		float flipTime = LocalInterface.instance.localAnimations.animationTime / 4;
		float t = 0;
		while(t < flipTime)
		{
			t += Time.deltaTime;
			rt.localScale = Vector3.Lerp(originalScale, destinationScale, t / flipTime);
			yield return null;
		}
		ChangeFaceDown(!faceDown);
		t = 0;
		while(t < flipTime)
		{
			t += Time.deltaTime;
			rt.localScale = Vector3.Lerp(destinationScale, originalScale, t / flipTime);
			yield return null;
		}
		rt.localScale = Vector3.one;
		if(allowMovementAfterwards)
		{
			ChangeCanMove(true);
		}
	}
	
	public void OnPointerEnter(PointerEventData pointerEventData)
    {
		if(!cardIsInShop && !faceDown)
		{
			StartCoroutine(Expand());
		}
	}
	
	public IEnumerator Expand()
	{
		SoundManager.instance.PlayTickSound();
		float t = 0;
		Vector3 startingScale = Vector3.one;
		Vector3 endingScale = LocalInterface.instance.scaleOfExpandedCard;
		while (t < LocalInterface.instance.cardExpansionTime)
		{
			t += Time.deltaTime;
			rt.localScale = Vector3.Lerp(startingScale, endingScale, t / LocalInterface.instance.cardExpansionTime);
			yield return null;
		}
		rt.localScale = endingScale;
	}
	
	public void OnPointerExit(PointerEventData pointerEventData)
    {
		if(!cardIsInShop && !faceDown)
		{
			StartCoroutine(Contract());
		}
	}
	
	public IEnumerator Contract()
	{
		SoundManager.instance.PlayTickSound();
		float t = 0;
		Vector3 startingScale = LocalInterface.instance.scaleOfExpandedCard;
		Vector3 endingScale = Vector3.one;
		while (t < LocalInterface.instance.cardExpansionTime)
		{
			t += Time.deltaTime;
			rt.localScale = Vector3.Lerp(startingScale, endingScale, t / LocalInterface.instance.cardExpansionTime);
			yield return null;
		}
		rt.localScale = endingScale;
	}
	
	public void OnBeginDrag(PointerEventData pointerEventData)
    {
		if(cardIsInShop || !canMove)
		{
			return;
		}
		if(dropZonePlacedIn != null)
		{
			dropZonePlacedIn.CardRemoved();
			LocalInterface.instance.localPlayZone.HandUpdated();
			dropZonePlacedIn = null;
		}
		SoundManager.instance.PlayCardPickupSound();
		rt.rotation = Quaternion.identity;
		// rt.localScale = Vector3.one; // Maybe just leave it at the bigger version? Does Contract() either way so this looks good
		originalSiblingIndex = transform.GetSiblingIndex();
		transform.SetParent(LocalInterface.instance.localHand.looseCardParent);
	}
	
	public void OnDrag(PointerEventData pointerEventData)
    {
		if(cardIsInShop || !canMove)
		{
			return;
		}
		Vector2 mousePos = new Vector2((Input.mousePosition.x / Screen.width) * LocalInterface.instance.referenceResolution.x - LocalInterface.instance.referenceResolution.x / 2, (Input.mousePosition.y / Screen.height) * LocalInterface.instance.referenceResolution.y - LocalInterface.instance.referenceResolution.y / 2);
		rt.anchoredPosition = mousePos;
		rt.rotation = Quaternion.identity;
		List<RaycastResult> results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, results);
		foreach (RaycastResult result in results)
		{
			if(result.gameObject != null)
			{
				if(result.gameObject == LocalInterface.instance.localHand.handAreaCardZone)
				{
					int desiredIndex = 0;
					for(int i = 0; i < LocalInterface.instance.localHand.cardParent.childCount; i++)
					{
						if(rt.anchoredPosition.x < LocalInterface.instance.localHand.cardParent.GetChild(i).GetComponent<RectTransform>().anchoredPosition.x)
						{
							desiredIndex = i;
							break;
						}
						if(i == LocalInterface.instance.localHand.cardParent.childCount - 1)
						{
							desiredIndex = i + 1;
						}
					}
					LocalInterface.instance.localHand.siblingIndexOfLooseCard = desiredIndex;
					LocalInterface.instance.localHand.ReorganizeHand();
					return;
				}
			}
		}
		LocalInterface.instance.localHand.siblingIndexOfLooseCard = -1;
		LocalInterface.instance.localHand.ReorganizeHand();
	}
	
	public void OnEndDrag(PointerEventData pointerEventData)
	{
		if(cardIsInShop || !canMove)
		{
			return;
		}
		SoundManager.instance.PlayCardDropSound();
		Vector2 mousePos = new Vector2((Input.mousePosition.x / Screen.width) * LocalInterface.instance.referenceResolution.x - LocalInterface.instance.referenceResolution.x / 2, (Input.mousePosition.y / Screen.height) * LocalInterface.instance.referenceResolution.y - LocalInterface.instance.referenceResolution.y / 2);
		List<RaycastResult> results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, results);
		foreach (RaycastResult result in results)
		{
			if (result.gameObject != null)
			{
				if(result.gameObject == LocalInterface.instance.localHand.handAreaCardZone)
				{
					int desiredIndex = 0;
					for(int i = 0; i < LocalInterface.instance.localHand.cardParent.childCount; i++)
					{
						if(rt.anchoredPosition.x < LocalInterface.instance.localHand.cardParent.GetChild(i).GetComponent<RectTransform>().anchoredPosition.x)
						{
							desiredIndex = i;
							break;
						}
						if(i == LocalInterface.instance.localHand.cardParent.childCount - 1)
						{
							desiredIndex = i + 1;
						}
					}
					LocalInterface.instance.localHand.siblingIndexOfLooseCard = desiredIndex;
					transform.SetParent(LocalInterface.instance.localHand.cardParent);
					transform.SetSiblingIndex(desiredIndex);
					LocalInterface.instance.localHand.siblingIndexOfLooseCard = -1;
					if(desiredIndex != originalSiblingIndex)
					{
						LocalInterface.instance.localHand.ChangeAlwaysSortType(0);
					}
					LocalInterface.instance.localHand.ReorganizeHand();
					return;
				}
				DropZone dropZone;
				if(result.gameObject.transform.TryGetComponent(out dropZone))
				{
					if(!dropZone.locked && !LocalInterface.instance.localPlayZone.locked)
					{
						if(!dropZone.cardPlaced || dropZone.cardPlaced && dropZone.placedLocalCard.canMove)
						{
							if((!isSpecialCard && dropZone.specialCardsOnly) || (isSpecialCard && !dropZone.specialCardsOnly && LocalInterface.instance.gameManager.GetPlayer().GetNumberOfBaublesOwnedByTag("AllowSpecialCardsInStandardDropZones") == 0))
							{
								if(isSpecialCard)
								{
									Debug.Log("Can't place special cards into standard drop zones without the Finger Monster bauble");
								}
								else
								{
									Debug.Log("Standard cards can't go into special card drop zones");
								}
							}
							else
							{
								dropZonePlacedIn = dropZone;
								if(dropZone.cardPlaced)
								{
									dropZone.placedLocalCard.dropZonePlacedIn = null;
									dropZone.placedLocalCard.transform.SetParent(LocalInterface.instance.localHand.cardParent);
									dropZone.placedLocalCard.transform.SetSiblingIndex(0);
									if(dropZone.placedLocalCard.isSpecialCard)
									{
										dropZone.placedLocalCard.RevertToOriginalImage();
									}
									LocalInterface.instance.localHand.ReorganizeHand();
								}
								transform.SetParent(dropZone.transform);
								rt.anchoredPosition = Vector2.zero;
								dropZone.CardPlaced(this);
								if(isSpecialCard)
								{
									UpdateToDropZoneImage();
								}
								LocalInterface.instance.localPlayZone.HandUpdated();
								return;
							}
						}
					}
				}
			}
		}
		transform.SetParent(LocalInterface.instance.localHand.cardParent);
		transform.SetSiblingIndex(originalSiblingIndex);
		LocalInterface.instance.localHand.ReorganizeHand();
	}
	
	public void OnPointerClick(PointerEventData pointerEventData)
	{
		if(LocalInterface.instance.localHand.selectedCards.Contains(this))
		{
			LocalInterface.instance.localHand.selectedCards.Remove(this);
			LocalInterface.instance.localHand.SelectedCardsUpdated();
			rt.anchoredPosition = rt.anchoredPosition - Vector2.up * LocalInterface.instance.distanceDifferenceOfSelectedCard;
			SoundManager.instance.PlayCardDropSound();
		}
		else
		{
			if(transform.parent == LocalInterface.instance.localHand.cardParent && canMove)
			{
				LocalInterface.instance.localHand.selectedCards.Add(this);
				LocalInterface.instance.localHand.SelectedCardsUpdated();
				rt.anchoredPosition = rt.anchoredPosition + Vector2.up * LocalInterface.instance.distanceDifferenceOfSelectedCard;
				SoundManager.instance.PlayCardPickupSound();
			}
		}
	}
	
	public void RevertToOriginalImage()
	{
		
	}
	
	public void UpdateToDropZoneImage()
	{
		
	}
}
