using UnityEngine;
using System.Collections;

public class armadilhaFlecha : MonoBehaviour {

	public  GameObject tempPrefab;
	public  Transform  spawnPoint;
	private bool	   acionador;

	public  float		intervalo;
	private float       contador;

	void Start () {
		contador = 0;
			
	}

	void Update(){
		contador += Time.deltaTime;		
	}


	void OnTriggerEnter2D(Collider2D colisor)
	{

		if(colisor.tag == "Player" && !acionador)
		{
			if (contador > intervalo){
				GameObject tmp = Instantiate(tempPrefab) as GameObject;
				tmp.transform.position = spawnPoint.position;
				tmp.GetComponent<Rigidbody2D>().AddForce (new Vector2(600,0));
				contador = 0;
			}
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