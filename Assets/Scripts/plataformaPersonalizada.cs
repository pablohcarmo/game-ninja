using UnityEngine;
using System.Collections;

public class plataformaPersonalizada : MonoBehaviour {

	public  Transform posA;
	public  Transform posB;
	public	Transform posC;

	private string	  idMovimento; //Armazena a identificaçao do movimento.

	public	float	  Speed;

	private	float	  startTime;
	private	float	  JourneyLenght;

	public	Transform objeto;
	
	void Start () {

		objeto.position = posA.position;
		movimentoAtoB ();

	}

	void Update () {
	
		float distancia = (Time.time - startTime) * Speed;
		float journey = distancia / JourneyLenght;



		switch (idMovimento)
		{
			case "AB" :
				objeto.position = Vector3.Lerp (posA.position, posB.position, journey);		 
				if(objeto.position == posB.position)
				{
					movimentoBtoC();
				}
				break;

			case "BC" :	
 				objeto.position = Vector3.Lerp (posB.position, posC.position, journey);
   				if(objeto.position == posC.position)
				{
					movimentoCtoB();
				}
				break;

			case "CB" :
				objeto.position = Vector3.Lerp (posC.position, posB.position, journey);
				if(objeto.position == posB.position)
				{
					movimentoBtoA();
				}
				break;

			case "BA" :
				objeto.position = Vector3.Lerp (posB.position, posA.position, journey);
				if(objeto.position == posA.position)
				{
					movimentoAtoB();
				}
				break;
		}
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

	void movimentoBtoC()
	{
		idMovimento = "BC";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posB.position, posC.position);
	}

	void movimentoCtoB()
	{
		idMovimento = "CB";
		startTime = Time.time;
		JourneyLenght = Vector3.Distance (posC.position, posB.position);
	}
}