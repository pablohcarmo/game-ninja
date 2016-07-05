using UnityEngine;
using System.Collections;

public class tempoDeVida : MonoBehaviour {

	public 	float	timeLife;
	private	float	tempTime;


	// Use this for initialization
	void Start () {
		tempTime = 0;

	}
	
	// Update is called once per frame
	void Update () {

		tempTime += Time.deltaTime;
		if (tempTime >= timeLife)
		{
			Destroy(this.gameObject);
		}

	}

	void OnCollisionEnter2D()
	{
		Destroy (this.gameObject);
	}
}
