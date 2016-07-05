using UnityEngine;
using System.Collections;

	public enum soundFX{
		
		JUMP,
		OPEN,
		PAIN,
		SHURIKEN,
	}

public class soundController : MonoBehaviour {

	public  AudioClip Jump;
	public  AudioClip Open;
	public	AudioClip Pain;
	public	AudioClip Shuriken;

	private AudioSource audio;

	public static soundController instance;

	void Start () {
		audio = GetComponent<AudioSource> ();
		instance = this;
	}

	public static void playSound(soundFX currentSound)
	{
		switch (currentSound)
		{
		case soundFX.JUMP:
			instance.audio.PlayOneShot (instance.Jump);
			break;

		case soundFX.OPEN:
			instance.audio.PlayOneShot (instance.Open);
			break;

		case soundFX.PAIN:
			instance.audio.PlayOneShot (instance.Pain);
			break;

		case soundFX.SHURIKEN:
			instance.audio.PlayOneShot (instance.Shuriken);
			break;

		}
	}
}
