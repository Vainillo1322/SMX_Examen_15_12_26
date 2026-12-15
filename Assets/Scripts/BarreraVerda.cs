using UnityEngine;
using UnityEngine.Audio;

public class BarreraVerda : MonoBehaviour
{
    int bolesLlimaDestruides = 0;
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "BolaLlima")
        {
            //Aqui es donde se reproduce el sonido de la bola lima al colisionar con la barrera verde, y se destruye dicha bola lima
            gameObject.GetComponent<AudioSource>().Play();
            Destroy(collision.gameObject);
            bolesLlimaDestruides++;
            ComptadorBolesLlimaDestruidesConsola();
        }
    }

    void ComptadorBolesLlimaDestruidesConsola()
    {
        Debug.Log("Boles llima destruïdes: " + bolesLlimaDestruides);
    }

}
