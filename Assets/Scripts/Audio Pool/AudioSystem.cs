using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ESound
{
    BUTTON_CONFIRMATION,
    ENEMY_PROJECTILE,
    TURRET_PROJECTILE,
    BOMB_ACQUIRED,
    BOMB_EXPLOSION,
    DIALOGUE_BOX,
    SCORE_UP,
    PLAYER_LASER,
    PLAYER_DAMAGE,
    PLAYER_HYPERDRIVE,
    PLAYER_DEATH,
    PLAYER_SHIELD,
    LEVEL_COMPLETE,
    ENEMY_DEATH,
    CLOSING_WALLS,
    METEOR_RAIN,
    PURPLE_TORNADO,
    PORTAL_ACTIVATION,
    BOSS_STOMP,
    BOSS_LAUGH,
    DEMO_START_BLAST_OFF
}
[System.Serializable]
public struct SoundConfig
{
    public ESound key;
    public AudioClip clip;
}
public class AudioSystem : MonoBehaviour
{
    private static AudioSystem m_Instance;

    private Dictionary<ESound, AudioClip> m_Sounds;

    [SerializeField] AudioPool m_AudioPool;
    [SerializeField] private List<SoundConfig> m_SoundList;

    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
            m_Sounds = new Dictionary<ESound, AudioClip>();
            foreach (SoundConfig config in m_SoundList)
            {
                m_Sounds.Add(config.key, config.clip);
            }
        }
        else { Destroy(gameObject); }
    }

    public static AudioSystem GetInstance()
    {
        return m_Instance;
    }

    public void PlaySound(ESound key, Vector3 position, float volume =- 1)
    {
        AudioClip clip = m_Sounds[key];
        AudioSource source = m_AudioPool.GetAvailableSource();

        source.clip = clip;
        source.transform.position = position;
        source.volume = 0.5f;
        if (volume != -1)
        {
            source.volume = volume;
        }
        source.Play();
    }
}
