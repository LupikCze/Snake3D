using UnityEngine;

public class SoundManager : MonoBehaviour
{
   public static SoundManager Instance;
   private AudioSource _audioSource;
   
   void Awake()
   {
       if (Instance == null)
       {
           Instance = this;
           DontDestroyOnLoad(gameObject); 
       }
       else
       {
           Destroy(gameObject);
       }

       _audioSource = GetComponent<AudioSource>();
   }
   
   public void PlaySound(AudioClip clip)
   {
       if (GameData.Instance.isSoundOn)
       {
           _audioSource.PlayOneShot(clip);
       }
   }
}
