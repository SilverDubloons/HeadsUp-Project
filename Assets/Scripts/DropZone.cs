using UnityEngine;

public class DropZone : MonoBehaviour
{
    public bool locked;
	public bool cardPlaced;
	public LocalCard placedLocalCard;
	public int dropZoneNumber;
	public bool specialCardsOnly;
	
	public void CardPlaced(LocalCard localCard)
	{
		cardPlaced = true;
		placedLocalCard = localCard;
	}
	
	public void CardRemoved()
	{
		cardPlaced = false;
		placedLocalCard = null;
	}
}
