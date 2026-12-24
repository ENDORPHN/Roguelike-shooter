using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : SingletonBase<AudioManager>
{
    [Header("AudioSources")]
    [SerializeField] private AudioSource m_MusicSource;
    [SerializeField] private AudioSource m_SFXSource;

    [Header("Clips")]
    [SerializeField] private AudioClip m_BackgroundMusic;
    [SerializeField] private AudioClip m_BaseButtonClickSound;
    [SerializeField] private AudioClip m_LevelUpSound;
    [SerializeField] private AudioClip m_ExpiriencePickupSound;
    [SerializeField] private AudioClip m_VictorySound;
    [SerializeField] private AudioClip m_GameOverSound;

    [Header("AudioMixerGroups")]
    [SerializeField] private AudioMixerGroup m_MusicGroup;
    [SerializeField] private AudioMixerGroup m_SFXGroup;

    private void Awake()
    {
        Init();

        if (m_MusicSource != null)
        {
            m_MusicSource.outputAudioMixerGroup = m_MusicGroup;
            m_MusicSource.loop = true;
            m_MusicSource.clip = m_BackgroundMusic;
            m_MusicSource.Play();
        }

        if (m_SFXSource != null)
        {
            m_SFXSource.outputAudioMixerGroup = m_SFXGroup;
        }
    }

    public void PlayButtonSound(AudioClip audioClip)
    {
        if (m_SFXSource == null) return;

        AudioClip clipToPlay;

        if (audioClip != null)
            clipToPlay = audioClip;
        else
            clipToPlay = m_BaseButtonClickSound;

        if(clipToPlay != null)
            m_SFXSource.PlayOneShot(clipToPlay);
    }

    public void PlayBaseButtonSound()
    {
        PlayButtonSound(null);
    }

    public void PlaySoundAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if(clip == null) return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = position;
        AudioSource source = temp.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = m_SFXGroup;
        source.spatialBlend = 1f;
        source.volume = volume;
        source.PlayOneShot(clip);
        Destroy(temp, clip.length);
    }

    public void PlayLevelUpSound()
    {
        if (m_SFXSource != null && m_LevelUpSound != null)
        {
            m_SFXSource.PlayOneShot(m_LevelUpSound);
        }
    }

    public void PlayExpiriencePickupSound()
    {
        if (m_SFXSource != null && m_ExpiriencePickupSound != null)
        {
            m_SFXSource.PlayOneShot(m_ExpiriencePickupSound);
        }
    }

    public void PlayVictorySound()
    {
        if (m_SFXSource != null && m_VictorySound != null)
        {
            m_SFXSource.PlayOneShot(m_VictorySound);
        }
    }

    public void PlayGameOverSound()
    {
        if (m_SFXSource != null && m_GameOverSound != null)
        {
            m_SFXSource.PlayOneShot(m_GameOverSound);
        }
    }
}
