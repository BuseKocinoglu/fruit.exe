using UnityEngine;

public class Bomb : MonoBehaviour {
    public AudioSource explodeSound;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            if (explodeSound != null)
                explodeSound.Play();
            FindObjectOfType<GameManager>().Explode();
        }
    }
}


            
