using UnityEngine;
using System.Collections;

public class WinnerGraphic : MonoBehaviour
{
	public RectTransform rt;
	
	public float xStart;
	public float yStartLocalNoSpecial;
	public float yStartLocalWithSpecial;
	public float yStartOpponent;
	public float animationTimeFactor;
	public float maxSpawnTime;
	
	public AnimationCurve movementCurve;
	public GameObject moveLeftPrefab;
	public float moveLeftSpawnX;
	public float maxMinMoveLeftSpawnY;
	public Transform moveLeftParent;
	public Vector2 moveLeftSpeedMinMax;
	
	private Vector2 endPos;
	
    public void StartWinnerGraphic(int winner) // 0 = tie, 1 = p1, 2 = p2
	{
		float yStart;
		if(winner == 0)
		{
			return;
		}
		if((winner == 1 && LocalInterface.instance.gameManager.player1NO.GetComponent<Player>() == LocalInterface.instance.localPlayZone.player) || (winner == 2 && LocalInterface.instance.gameManager.player2NO.GetComponent<Player>() == LocalInterface.instance.localPlayZone.player))
		{
			LocalInterface.instance.localAnimations.ScaleRTFast(LocalInterface.instance.localPlayZone.handPower.multiplierLabels[LocalInterface.instance.gameManager.currentRoundBonusSuits[LocalInterface.instance.gameManager.currentHand]].rt);
			LocalInterface.instance.localPlayZone.handPower.multiplierLabels[LocalInterface.instance.gameManager.currentRoundBonusSuits[LocalInterface.instance.gameManager.currentHand]].ChangeColor(Color.green);
			if(LocalInterface.instance.localPlayZone.specialCardDropZones[0].gameObject.activeSelf)
			{
				yStart = yStartLocalWithSpecial;
				
			}
			else
			{
				yStart = yStartLocalNoSpecial;
			}
		}
		else
		{
			LocalInterface.instance.localAnimations.ScaleRTFast(LocalInterface.instance.opponentPlayZone.handPower.multiplierLabels[LocalInterface.instance.gameManager.currentRoundBonusSuits[LocalInterface.instance.gameManager.currentHand]].rt);
			LocalInterface.instance.opponentPlayZone.handPower.multiplierLabels[LocalInterface.instance.gameManager.currentRoundBonusSuits[LocalInterface.instance.gameManager.currentHand]].ChangeColor(Color.green);
			yStart = yStartOpponent;
		}
		Vector2 startPos = new Vector2(xStart, yStart);
		rt.anchoredPosition = startPos;
		endPos = new Vector2(-xStart, yStart);
		StartCoroutine(AnimateWinnerGraphic());
		LocalInterface.instance.localAnimations.ScaleRTFast(LocalInterface.instance.roundInformation.roundSuitsRTs[LocalInterface.instance.gameManager.currentHand]);
	}
	
	public IEnumerator AnimateWinnerGraphic()
	{
		Vector2 startPos = rt.anchoredPosition;
		float t = 0;
		float nextSpawn = 0f;
		while(t < LocalInterface.instance.gameManager.inGameAnimationTime * animationTimeFactor)
		{
			t += Time.deltaTime;
			if(t > nextSpawn)
			{
				nextSpawn = t + Random.Range(0f, maxSpawnTime);
				GameObject newMoveLeftGO = Instantiate(moveLeftPrefab, Vector3.zero, Quaternion.identity, moveLeftParent);
				MoveLeft newMoveLeft = newMoveLeftGO.GetComponent<MoveLeft>();
				newMoveLeftGO.transform.localPosition = new Vector3(newMoveLeftGO.transform.localPosition.x, newMoveLeftGO.transform.localPosition.y, 0);
				newMoveLeft.rt.anchoredPosition = new Vector2(moveLeftSpawnX, Random.Range(-maxMinMoveLeftSpawnY, maxMinMoveLeftSpawnY));
				newMoveLeft.speed = Random.Range(moveLeftSpeedMinMax.x, moveLeftSpeedMinMax.y);
			}
			rt.anchoredPosition = Vector2.Lerp(startPos, endPos, movementCurve.Evaluate(t / (LocalInterface.instance.gameManager.inGameAnimationTime * animationTimeFactor)));
			yield return null;
		}
	}
}
