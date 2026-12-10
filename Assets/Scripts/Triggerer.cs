using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Triggerer : MonoBehaviour
{
    [SerializeField] bool changeMusic = false;
    [SerializeField] AudioSource[] tracks;
    [SerializeField] float maxVolume = 0.3f;
    [SerializeField] int newTrack;
    [SerializeField] bool gloryAndJoyAndHappinessAcrossPlanetEarth = false;

    public static int currentTrackIndex = 0;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (changeMusic)
            {
                StartCoroutine(FadeBetweenTwoTracks(currentTrackIndex, newTrack));
                currentTrackIndex = newTrack;
            }

            if (gloryAndJoyAndHappinessAcrossPlanetEarth)
            {
                SceneManager.LoadScene("SoLikeYouWin");
            }

            this.enabled = false;
        }
    }

    IEnumerator FadeBetweenTwoTracks(int track1Index, int track2Index)
    {
        float fadeDuration = 2f;
        float elapsedTime = 0f;

        float initialVolume1 = tracks[track1Index].volume;
        float initialVolume2 = tracks[track2Index].volume;
        tracks[track2Index].Play();
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;

            tracks[track1Index].volume = Mathf.Lerp(initialVolume1, 0f, t);
            tracks[track2Index].volume = Mathf.Lerp(initialVolume2, maxVolume, t);
            yield return null;
        }

        tracks[track1Index].volume = 0f;
        tracks[track2Index].volume = maxVolume;

        tracks[track1Index].Stop();
    }
}
