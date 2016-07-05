using UnityEngine;
using System.Collections;

public class bau : MonoBehaviour {

	public GameObject bauFechado;
	public GameObject bauAberto;
	public bool		  aberto;

	void Start () {
		bauAberto.SetActive (aberto);
		bauFechado.SetActive (!aberto);
	}

	void Update () {
	}

	public void interacao()
	{
		aberto = !aberto;
		bauAberto.SetActive (aberto);
		bauFechado.SetActive (!aberto);
		soundController.playSound (soundFX.OPEN);
	}
}
