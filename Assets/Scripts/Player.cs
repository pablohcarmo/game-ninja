using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Player : MonoBehaviour {

	private	Rigidbody2D	playerRB;
	private	Animator 	anime;
	public	LayerMask	whatIsGround;

	private	float	 	movimentoX;
	private	float	 	movimentoY;
	public	float		Speed;
	public	bool		FacingRight;
	public	float		forceJump;
	public	float		forceGun;

	public	bool		wall;
	public	bool		grounded;

	public	Transform	groundCheck;
	public	Transform	spawnPoint;
	public	GameObject	prefab;
	public	GameObject	preFab2;

	public	int			vidaDoPersonagem;
	private bool		tomouDano;

	public	float		tempoProxDano;
	private	float		contadorProxDano;

	public	GameObject	ObjetoInteracao;

	//UI
	public Text			coins;
	public int			qtdeCoins;
	//public Text		timeOfGame;

	void Start () {
		anime 	 = GetComponent<Animator>();
		playerRB = GetComponent<Rigidbody2D>();
	}

	void Update(){ 
		grounded = Physics2D.OverlapCircle (groundCheck.position, 0.2f, whatIsGround);
		movimentoX = Input.GetAxis ("Horizontal");
		movimentoY = Input.GetAxis ("Vertical");
		playerRB.velocity = new Vector2 (movimentoX * Speed, playerRB.velocity.y);
		anime.SetBool ("grounded", grounded);
		anime.SetFloat ("speedY", playerRB.velocity.y);
		coins.text = qtdeCoins.ToString ();
		//timeOfGame.text = Mathf.RoundToInt(Time.time).ToString();

		if(Input.GetButtonDown("Jump") && grounded == true) {
			playerRB.AddForce (new Vector2(0, forceJump));

			if(tomouDano == false) {
				soundController.playSound(soundFX.JUMP);
			}
		}

/*		if (Input.GetButtonDown ("Fire1")) {
			GameObject tempPrefab = Instantiate (prefab) as GameObject;
			tempPrefab.transform.position = spawnPoint.position;
		}

		if (Input.GetButton ("Fire2")) {
			GameObject tempPrefab = Instantiate (preFab2) as GameObject;
			tempPrefab.transform.position = spawnPoint.position;
			tempPrefab.GetComponent<Rigidbody2D> ().AddForce (new Vector2 (forceGun, 0));
			soundController.playSound(soundFX.SHURIKEN);
		}

*/		if (Input.GetButtonDown ("Interacao") && ObjetoInteracao != null) {
			ObjetoInteracao.SendMessage("interacao", SendMessageOptions.DontRequireReceiver);
		}

		if (tomouDano) {
			contadorProxDano += Time.deltaTime;
			if (contadorProxDano >= tempoProxDano) {
				tomouDano = false;
			}
		}
		
		if (movimentoX > 0 && !FacingRight) {
			Flip();
		}
		if (movimentoX < 0 && FacingRight) {
			Flip();
		}
		
		if (movimentoX != 0 && grounded) {
			anime.SetBool ("walk", true);
		} else {
			anime.SetBool ("walk", false);
		}
		
		if (vidaDoPersonagem == 0) {
			Application.LoadLevel("tela_inicial");
		}
	}

	void Flip() {
		FacingRight = !FacingRight;
		Vector3 theScale = transform.localScale;
		theScale.x *= -1;
		forceGun *= -1;
		transform.localScale = theScale;
	}

	void OnTriggerEnter2D(Collider2D colisor) {
		switch (colisor.tag) {

		case "Interacao":
			ObjetoInteracao = colisor.gameObject;
			break;
		case "Coins":
			qtdeCoins += 1;
			Destroy (colisor.gameObject);
			break;
		}
	}

	void OnTriggerStay2D(Collider2D colisor) {

		switch(colisor.tag)
		{
		case "Door":
			if(Input.GetKeyDown(KeyCode.UpArrow)) {
			Application.LoadLevel("ninjaGame2");
		}
			break;
		}
		if (!colisor.isTrigger) { // && colisor.tag != "ignoreWall" )
			wall = true;
		}
	}

	void OnTriggerExit2D(Collider2D colisor) {
		wall = false;
		ObjetoInteracao = null;
	}

	void OnCollisionEnter2D(Collision2D colisor) {
		if (colisor.gameObject.tag == "platMovel") {
			transform.SetParent(colisor.transform);
		}
	}

	void OnCollisionExit2D(Collision2D colisor) {
		transform.parent = null;
	}

	public void Dano(int qdeDeDano) {
		if (!tomouDano) {
			soundController.playSound(soundFX.PAIN);
			vidaDoPersonagem -= qdeDeDano;
			tomouDano = true;
			contadorProxDano = 0;
		}
	}
}