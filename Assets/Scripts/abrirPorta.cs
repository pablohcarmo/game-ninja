using UnityEngine;
using System.Collections;

public class abrirPorta: MonoBehaviour {
	
	public GameObject Wall;
	
	void OnTriggerEnter2D(Collider2D col)
	{
		//Debug.Log ("nome : " + col.transform.name);
		
		if (col.gameObject.name == "wallCheck")
		{
			Wall.SetActive (false);
			//transform.parent = col.transform;
			Destroy(this.gameObject);
		}
	}
	
}
