using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class time : MonoBehaviour {

	public	Text	timeOfGame;	
	private	int		minutos, segundos;

	void Start () {
		minutos	 = 0;
		segundos = 0;
	}
	
	void Update () {
		timeOfGame.text = Mathf.RoundToInt(Time.time).ToString();

		if (segundos == 60)
		{
			segundos = 0;
			minutos += 1;
		}
	}
}
