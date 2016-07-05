using UnityEngine;
using System.Collections;

public class movePlatform : MonoBehaviour {

	public  float speed;
	public  float timeToChange;
	private float timeTemp;

	private float timeToUpNDown;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		float x = transform.position.x;
		x += speed * Time.deltaTime;

		timeTemp += Time.deltaTime;

			if (timeTemp >= timeToChange)
			{
				timeTemp = 0;
				speed *= -1;
			}
		transform.position = new Vector3 (x, transform.position.y, transform.position.z);

	}
}

/*
 * 
 * MUDANDO O Y

 	if(timeTemp == 0)
		{
			float y = transform.position.y;
		
			x += speed * Time.deltaTime;
		
			timeTemp += Time.deltaTime;
			
			if (timeTemp >= timeToUpNDown)
			{
				timeTemp = 0;
				speed *= -1;
				transform.position = new Vector3 (transform.position.x, y, transform.position.z);
			}
}
 */