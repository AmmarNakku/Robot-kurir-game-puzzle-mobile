using System;
using UnityEngine;

namespace KurirRobot
{
    public sealed class CourierAudio : MonoBehaviour
    {
        internal enum Effect { Click, CardLift, CardDrop, Step, Pickup, Delivered }

        [SerializeField] private AudioClip soundtrack;
        [SerializeField] private AudioClip victorySoundtrack;
        [SerializeField] private AudioSource effects;
        [SerializeField] private AudioClip click;
        [SerializeField] private AudioClip cardLift;
        [SerializeField] private AudioClip cardDrop;
        [SerializeField] private AudioClip step;
        [SerializeField] private AudioClip pickup;
        [SerializeField] private AudioClip delivered;

        private const string MusicKey = "KurirRobot.Volume.Music";
        private const string EffectsKey = "KurirRobot.Volume.Effects";
        internal static event Action VolumesChanged;

        internal static float MusicVolume => PlayerPrefs.GetFloat(MusicKey, 0.36f);
        internal static float EffectsVolume => PlayerPrefs.GetFloat(EffectsKey, 0.68f);
        internal static void SetMusicVolume(float value) => SetVolume(MusicKey, value);
        internal static void SetEffectsVolume(float value) => SetVolume(EffectsKey, value);

        private void OnEnable()
        {
            VolumesChanged += ApplyVolumes;
            ApplyVolumes();
        }

        private void Start() => PlaySceneMusic();

        internal void PlaySceneMusic() => CourierMusic.Play(soundtrack);

        internal void PlayVictoryMusic() => CourierMusic.Play(victorySoundtrack);

        private void OnDisable()
        {
            VolumesChanged -= ApplyVolumes;
            PlayerPrefs.Save();
        }

        private void ApplyVolumes()
        {
            if (effects != null)
                effects.volume = EffectsVolume;
        }

        private static void SetVolume(string key, float value)
        {
            PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
            VolumesChanged?.Invoke();
        }

        internal void Play(Effect effect)
        {
            var clip = effect switch
            {
                Effect.Click => click,
                Effect.CardLift => cardLift,
                Effect.CardDrop => cardDrop,
                Effect.Step => step,
                Effect.Pickup => pickup,
                Effect.Delivered => delivered,
                _ => null
            };
            if (effects != null && clip != null)
                effects.PlayOneShot(clip);
        }
    }
}
