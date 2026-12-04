using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace KurirRobot
{
    public sealed class CourierMusic : MonoBehaviour
    {
        private sealed class Voice
        {
            internal AudioSource Source;
            internal float Gain;
        }

        private static CourierMusic instance;
        private readonly List<Voice> voices = new List<Voice>();
        private Voice target;
        private Coroutine transition;

        internal static void Play(AudioClip clip)
        {
            if (clip == null)
                return;

            if (instance == null)
            {
                var player = new GameObject("Kurir Robot Music");
                DontDestroyOnLoad(player);
                instance = player.AddComponent<CourierMusic>();
            }
            instance.ChangeTrack(clip);
        }

        internal static void FadeOut(float duration)
        {
            if (instance != null)
                instance.BeginFade(null, duration);
        }

        private void OnEnable() => CourierAudio.VolumesChanged += ApplyVolume;

        private void OnDisable() => CourierAudio.VolumesChanged -= ApplyVolume;

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void ChangeTrack(AudioClip clip)
        {
            if (target != null && target.Source.clip == clip)
                return;

            var incoming = voices.Find(voice => voice.Source.clip == clip);
            if (incoming == null)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                source.priority = 96;
                source.clip = clip;
                source.volume = 0f;
                source.Play();
                incoming = new Voice { Source = source };
                voices.Add(incoming);
            }

            BeginFade(incoming, 0.9f);
        }

        private void BeginFade(Voice incoming, float duration)
        {
            if (transition != null)
                StopCoroutine(transition);

            target = incoming;
            transition = StartCoroutine(Crossfade(incoming, duration));
        }

        private IEnumerator Crossfade(Voice incoming, float duration)
        {
            var startGains = new float[voices.Count];
            for (var index = 0; index < voices.Count; index++)
                startGains[index] = voices[index].Gain;

            var elapsed = 0f;
            while (elapsed < duration)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                var progress = Mathf.Clamp01(elapsed / duration);
                for (var index = 0; index < voices.Count; index++)
                {
                    var voice = voices[index];
                    var start = startGains[index];
                    var end = voice == incoming ? 1f : 0f;
                    voice.Gain = Mathf.Sqrt(Mathf.Lerp(start * start, end, progress));
                }
                ApplyVolume();
            }

            for (var index = voices.Count - 1; index >= 0; index--)
            {
                var voice = voices[index];
                if (voice == incoming)
                    continue;

                voice.Source.Stop();
                Destroy(voice.Source);
                voices.RemoveAt(index);
            }
            transition = null;
        }

        private void ApplyVolume()
        {
            var volume = CourierAudio.MusicVolume;
            foreach (var voice in voices)
                voice.Source.volume = voice.Gain * volume;
        }
    }
}
