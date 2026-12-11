using UnityEngine;

namespace Hokm
{
    public class UiAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip dealClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip loseClip;

        public void PlayClick() => Play(clickClip);
        public void PlayDeal()  => Play(dealClip);
        public void PlayWin()   => Play(winClip);
        public void PlayLose()  => Play(loseClip);

        private void Play(AudioClip clip)
        {
            if (sfxSource && clip) sfxSource.PlayOneShot(clip);
        }
    }
}