using UnityEngine;
using System.Collections;

public class lava : MonoBehaviour {

	private	Material	currentMaterial;
	public	float		speedX;
	private	float		offset;
	
	void Start () {
		
		currentMaterial = GetComponent<Renderer> ().material;
	}
	
	void Update () {
		
		offset += 0.001f;
		currentMaterial.SetTextureOffset("_MainTex", new Vector2(offset * speedX, 0));
	}

	void OnCollisionEnter2D(Collision2D colisor)
	{
		if (colisor.gameObject.name == "Player")
		{
			Application.LoadLevel ("tela_inicial");
		}
	}
}