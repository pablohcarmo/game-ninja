using UnityEngine;
using System.Collections;

public class pedra : MonoBehaviour {

	private Player Player;

	public	int	   danoCausado;

	void Start(){
		Player = FindObjectOfType (typeof(Player)) as Player;
	}

	void OnCollisionEnter2D(Collision2D colisor)
	{
		if (colisor.gameObject.name == "Lava")
		{
			Destroy(this.gameObject);
		}
		if (colisor.gameObject.tag == "platMovel")
		{
			transform.SetParent(colisor.transform);
		}

	}

	void OnCollisionExit2D(Collision2D colisor)
	{
		transform.parent = null;
	}

	void OnTriggerEnter2D(Collider2D colisor)
	{
		if (colisor.gameObject.name == "headCheck")
		{
			Player.Dano(danoCausado);
		}
	}
}