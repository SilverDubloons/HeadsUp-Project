using UnityEngine;

public class MoveLeft : MonoBehaviour
{
	public RectTransform rt;
    public float speed;
	public float spawnTime;
	public float lifetime;
	
	void Start()
	{
		spawnTime = Time.time;
	}
	
    void Update()
    {
        if(Time.time - spawnTime >= lifetime)
		{
			Destroy(this.gameObject);
		}
		rt.anchoredPosition = new Vector2(rt.anchoredPosition.x - speed * Time.deltaTime, rt.anchoredPosition.y);
    }
}
