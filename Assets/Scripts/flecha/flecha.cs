using UnityEngine;
using System.Collections;

public class flecha : MonoBehaviour {

	private Player	Player;

	public	int			danoCausado;
	public  float		intervalo;
	private float       contador;
	private Rigidbody2D flechaRB;
	
	void Start () {

		Player = FindObjectOfType (typeof(Player)) as Player;
		contador = 0;
	}

	void Update(){
		contador += Time.deltaTime;		

		if (contador > intervalo) {
			Destroy (this.gameObject);
		}
	} 


	void OnCollisionEnter2D(Collision2D colisor)
	{
		if (colisor.gameObject.tag == "Player")
		{
			Player.Dano(danoCausado);
		}
	}
}