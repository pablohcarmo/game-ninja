using UnityEngine;
using System.Collections;

public class armadilhaPedra : MonoBehaviour {

	public 	GameObject tempPrefab;
	public	Transform  spawnPoint;
	private	bool	   acionador;
			
	void OnTriggerEnter2D(Collider2D colisor)
	{
		if (colisor.tag == "Player" && !acionador)
		{
			GameObject tmp = Instantiate (tempPrefab) as GameObject;
			tmp.transform.position = spawnPoint.position;
			acionador = true;
		}
	}

	void OnTriggerExit2D(Collider2D colisor)
	{
		if (colisor.tag == "Player")
		{
			acionador = false;
		}
	}
}