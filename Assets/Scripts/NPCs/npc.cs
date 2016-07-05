using UnityEngine;
using System.Collections;

public class npc : MonoBehaviour {

//	private	Rigidbody2D	playerRB;
//	private	Animator 	anime;
	
	private	float	 	movimentoX;
	public	float		Speed;

	public	Transform	groundCheck;

	public	int			vidaDoNPC;
	private bool		tomouDano;

//	Inteligencia Artificial
	public  Transform posA;
	public  Transform posB;

	private	float	  startTime;
	private	float	  JourneyLenght;

	public	Transform NPC;
	private string	  idMovimento;

//	Dano
//	public	float		tempoProxDano;
//	private	float		contadorProxDano;


	void Start () {
	
		//anime 	 = GetComponent<Animator>();
		//playerRB = GetComponent<Rigidbody2D>();

		NPC.position = posA.position;
		movimentoAtoB ();

	}
	
	void Update () {

		float distancia = (Time.time - startTime) * Speed;
		float journey = distancia / JourneyLenght;

		switch (idMovimento)
		{

			case "AB" :
				NPC.position = Vector3.Lerp (posA.position, posB.position, journey);
				if(NPC.position == posB.position)
				{
					Flip ();
					movimentoBtoA();
				}
				break;
		
			case "BA" :
				NPC.position = Vector3.Lerp (posB.position, posA.position, journey);
				if(NPC.position == posA.position)
				{
					Flip ();
					movimentoAtoB();
				}
				break;
		}
	}

	void Flip()
	{
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		transform.localScale = theScale;
	}

	void movimentoAtoB()
	{
		idMovimento = "AB";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posA.position, posB.position);
	}
	
	void movimentoBtoA()
	{
		idMovimento = "BA";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posB.position, posA.position);
	}

	void OnCollisionEnter2D(Collision2D colisor)
	{
		if (colisor.gameObject.name == "Shuriken")
		{
			Destroy(this.gameObject);
		}
	}
/*
	public void Dano(int qdeDeDano)
	{
		if (!tomouDano)
		{
			vidaDoNPC -= qdeDeDano;
			tomouDano = true;
			contadorProxDano = 0;
		}
	}
*/
}