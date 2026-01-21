using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPool : MonoBehaviour
{
    [SerializeField] private AudioSource m_AudioSource;
    private List<AudioSource> m_AudioPool;

    void Start()
    {
        m_AudioPool = new List<AudioSource>();
    }

    public AudioSource GetAvailableSource()
    {
        for (int i = 0; i < m_AudioPool.Count; i++)
        {
            AudioSource source = m_AudioPool[i];
            if (!source.isPlaying)
            {
                return source;
            }
        }
        AudioSource newSource = Instantiate(m_AudioSource, transform);
        m_AudioPool.Add(newSource);
        return newSource;
    }
}
