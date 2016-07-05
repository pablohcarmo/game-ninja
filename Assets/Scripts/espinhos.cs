using UnityEngine;
using System.Collections;

public class espinhos : MonoBehaviour {

	private Player Player;	

	public int danoCausado;
	
	void Start () {
		Player = FindObjectOfType (typeof(Player)) as Player;
	}

	void Update () {
	}

	void OnTriggerStay2D(Collider2D colisor)
	{
		if (colisor.gameObject.tag == "Player")
		{
			Player.Dano(danoCausado);
		}
	}

}

