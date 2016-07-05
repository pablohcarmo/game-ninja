using UnityEngine;
using System.Collections;

public class checkpoint : MonoBehaviour {

	void OnTriggerEnter2D (Collider2D col){

		if (col.tag == "Player")
		{
			Application.LoadLevel ("ninjaGame2");
		}
	} 

}
