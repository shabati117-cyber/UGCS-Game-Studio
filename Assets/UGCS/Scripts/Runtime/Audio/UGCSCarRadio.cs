using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace UGCS
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class UGCSCarRadio : MonoBehaviour
    {
        [Serializable]
        public sealed class RadioTrack
        {
            public string title;
            public AudioClip clip;
        }

        [Header("Station")]
        [SerializeField] private string stationName = "إذاعة خاصة";
        [SerializeField] private List<RadioTrack> tracks = new List<RadioTrack>();
        [SerializeField] private bool playOnStart;
        [SerializeField] private bool loopPlaylist = true;

        [Header("Events")]
        public UnityEvent<string, int, int> onTrackChanged;
        public UnityEvent<bool> onPlaybackChanged;

        private AudioSource source;
        private int currentIndex = -1;

        public string StationName => stationName;
        public int TrackCount => tracks == null ? 0 : tracks.Count;
        public int CurrentIndex => currentIndex;
        public string CurrentTitle =>
            IsValidIndex(currentIndex) && tracks[currentIndex] != null
                ? tracks[currentIndex].title : string.Empty;
        public bool IsPlaying => source != null && source.isPlaying;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
        }

        private void Start()
        {
            if (playOnStart && TrackCount > 0)
                PlayTrack(0);
        }

        private void Update()
        {
            if (source == null || !source.isPlaying || source.clip == null)
                return;

            if (source.time >= source.clip.length - 0.08f)
                AdvanceAfterTrack();
        }

        public void Play()
        {
            if (TrackCount == 0) return;
            if (currentIndex < 0) { PlayTrack(0); return; }
            if (source.clip == null && IsValidIndex(currentIndex))
                source.clip = tracks[currentIndex].clip;
            if (source.clip == null) return;
            source.Play();
            onPlaybackChanged?.Invoke(true);
        }

        public void Pause()
        {
            if (source == null) return;
            source.Pause();
            onPlaybackChanged?.Invoke(false);
        }

        public void Stop()
        {
            if (source == null) return;
            source.Stop();
            onPlaybackChanged?.Invoke(false);
        }

        public void Next()
        {
            if (TrackCount == 0) return;
            int next = currentIndex + 1;
            if (next >= TrackCount) next = loopPlaylist ? 0 : TrackCount - 1;
            PlayTrack(next);
        }

        public void Previous()
        {
            if (TrackCount == 0) return;
            int previous = currentIndex - 1;
            if (previous < 0) previous = loopPlaylist ? TrackCount - 1 : 0;
            PlayTrack(previous);
        }

        public void PlayTrack(int index)
        {
            if (!IsValidIndex(index)) return;
            RadioTrack track = tracks[index];
            if (track == null || track.clip == null) return;

            currentIndex = index;
            source.Stop();
            source.clip = track.clip;
            source.time = 0f;
            source.Play();
            onTrackChanged?.Invoke(CurrentTitle, currentIndex + 1, TrackCount);
            onPlaybackChanged?.Invoke(true);
        }

        private void AdvanceAfterTrack()
        {
            if (currentIndex + 1 < TrackCount)
            {
                PlayTrack(currentIndex + 1);
                return;
            }

            if (loopPlaylist && TrackCount > 0)
            {
                PlayTrack(0);
                return;
            }

            Stop();
        }

        private bool IsValidIndex(int index)
        {
            return tracks != null && index >= 0 && index < tracks.Count;
        }
    }
}