using UnityEngine;
using System.Collections;

public class checkpoint2 : MonoBehaviour {
	
	void OnTriggerEnter2D (Collider2D col){
		
		if (col.tag == "Player")
		{
			Application.LoadLevel ("ninjaGame");
		}
	} 
	
}
