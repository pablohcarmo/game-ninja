using UnityEngine;
using System.Collections;

public class cam : MonoBehaviour {

	private	Transform Player;
	private float	  x;
	private float	  y;

	public	float	  ajusteX;
	public	float	  ajusteY;

	//EFEITO DA CAMERA COM O LERP
	public float	  transition;
	public bool		  efeitoDeCamera;

	//LIMITADOR DA CAMERA
	public Transform LimiteEsquerdo;
	public Transform LimiteDireito;


	public  bool		seguirY;
	private float		yCam;

	void Start () {
		Player = GameObject.Find ("Player").transform;
	}

	void Update () {
	}

	void LateUpdate(){
		x = Player.position.x;
		y = Player.position.y;

		yCam = transform.position.y;

		if (seguirY)
		{
			yCam = y + ajusteY;
		}

		if (x > LimiteEsquerdo.position.x && x < LimiteDireito.position.x)
		{
			if (efeitoDeCamera)
			{
				x = Player.position.x + ajusteX;
				y = Player.position.z + ajusteY;
				transform.position = Vector3.Lerp (transform.position, new Vector3 (x, yCam, transform.position.z), transition);

				ajusteX = 0f;
				//ajusteY = -5.9f;
				transition = 0.1f;
			}
			else
			{
				x = Player.position.x;
				y = Player.position.z;
				ajusteY = -5.9f;
				transform.position = new Vector3 (x + ajusteX, y + yCam, transform.position.z);
			}
		}
		else
		{
			if(efeitoDeCamera && transform.position.x > LimiteEsquerdo.position.x && transform.position.x < LimiteDireito.position.x)
			{
				transform.position = Vector3.Lerp (transform.position, new Vector3 (x, yCam, transform.position.z), transition);
			}
		}
		
	}
}