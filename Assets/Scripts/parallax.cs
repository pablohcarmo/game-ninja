using UnityEngine;
using System.Collections;

public class parallax : MonoBehaviour {

	public  Transform objeto;
	public	float	  parallaxScale;
	public	float	  smoothing;
	public  Transform cam;
	private Vector3	  previewCamPosition;

	// Use this for initialization
	void Start () {
		previewCamPosition = cam.position;
	}
	
	// Update is called once per frame
	void LateUpdate () {
		float movimentoParallax = (previewCamPosition.x - cam.position.x) * parallaxScale;
		float target = objeto.position.x + movimentoParallax;
		Vector3 objetoPosicao = new Vector3 (target, objeto.position.y, objeto.position.z);

		objeto.position = Vector3.Lerp (objeto.position, objetoPosicao, smoothing * Time.deltaTime);

		previewCamPosition = cam.position;
	}
}
