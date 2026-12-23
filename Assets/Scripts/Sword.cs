using UnityEngine;


public class Sword : MonoBehaviour
{
    public int damage = 3;
    public AudioSource heroAudio;
    public AudioClip hitSound;      

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            collision.GetComponent<Boss>().Hurt(damage);
            heroAudio.PlayOneShot(hitSound);
        }

        if (collision.CompareTag("Minion"))
        {
            collision.GetComponent<Minion>().Hurt(damage);
            heroAudio.PlayOneShot(hitSound);
        }
    }
}
