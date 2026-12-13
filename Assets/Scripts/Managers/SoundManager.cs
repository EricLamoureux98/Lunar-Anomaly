using System;
using UnityEngine;
using Random = UnityEngine.Random;

	
namespace LunarAnomaly
{
	[RequireComponent(typeof(AudioSource))]
	public class SoundManager : MonoBehaviour
	{
		[SerializeField] SoundList[] soundList;

		public static SoundManager Instance { get; private set; }
		
		[SerializeField] AudioSource musicSource;
		[SerializeField] AudioSource sfxSource;
		[SerializeField] AudioSource sfxVeriationSource;

		void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			Instance = this;

			if (Application.isPlaying)
			{
				transform.SetParent(null); // Make it root to prevent warning
				DontDestroyOnLoad(gameObject);					
			}
		}

        void OnValidate()
        {
            string [] names = Enum.GetNames(typeof(SoundType));
			Array.Resize(ref soundList, names.Length);
			for (int i = 0; i < soundList.Length; i++)
			{
				soundList[i].name = names[i];
			}
        }

        public static void PlaySound(SoundType sound, float volume = 1f)
		{
			if (Instance == null || Instance.sfxSource == null || Instance.sfxVeriationSource == null || Instance.musicSource == null)
			{
				Debug.Log("SoundManager instance not ready");
				return;
			}

			AudioClip[] clips = Instance.soundList[(int)sound].Sounds;
			
			if (clips == null || clips.Length == 0)
			{
				Debug.LogWarning($"No clips assigned for sound: {sound}");
				return;
			}

			AudioClip randomClip = clips[Random.Range(0, clips.Length)];

			Instance.sfxSource.PlayOneShot(randomClip, volume);
		}

		public static void PlaySoundWithVariation(SoundType sound, float volume = 1f)
		{
			if (Instance == null || Instance.sfxSource == null || Instance.sfxVeriationSource == null || Instance.musicSource == null)
			{
				Debug.Log("SoundManager instance not ready");
				return;
			}

			AudioClip[] clips = Instance.soundList[(int)sound].Sounds;
			
			if (clips == null || clips.Length == 0)
			{
				Debug.LogWarning($"No clips assigned for sound: {sound}");
				return;
			}

			AudioClip randomClip = clips[Random.Range(0, clips.Length)];

			Instance.sfxVeriationSource.pitch = Random.Range(0.85f, 1.15f);

			Instance.sfxVeriationSource.PlayOneShot(randomClip, volume);
		}

		public static void PlayMusic(SoundType sound, float volume = 1f)
		{
			if (Instance == null || Instance.sfxSource == null || Instance.sfxVeriationSource == null || Instance.musicSource == null)
			{
				Debug.Log("SoundManager instance not ready");
				return;
			}

			AudioClip[] clips = Instance.soundList[(int)sound].Sounds;

			if (clips == null || clips.Length == 0)
				return;

			Instance.musicSource.clip = clips[0];
			Instance.musicSource.volume = volume;
			Instance.musicSource.loop = true;

			Instance.musicSource.Play();
		}

		public static void StopMusic()
		{
			Instance.musicSource.Stop();
		}
	}

	public enum SoundType
	{
		Airlock,
		Mining,
		AmbientBanging,
		Music,
		Footstep,
		GainAtmosphere,
		LoseAtmosphere,
		Alarm,
		RockBreak,
		Pickup,
		OutpostBang,
		OutpostSqueak,
		SwitchFlip,
		MachineStart,
		LeverPull,
		AlienSeenFirstTime,
		MenuClick,
		OutpostButton,
		Repair,
		OutpostValve,
		MetalSlam,
		Breathing,
		Typewriter,
		Electricity,
		Heartbeat,
		OxygenWarning,
		DoorClose,
		DoorOpen,
		FootstepInterior,
		LaserScan,
		Suction,
		Pnumatic,
		DoorClick,
		ItemPlace,
		AlienClick,
		WardNothingHere,
		WardLetItSeeYou,
		Voices,
		AnomalyHighPitchShort,
		AnomalyHighPitchLong,
		AnomalayStartHum
	}

	[Serializable]
	public struct SoundList
	{
		public AudioClip[] Sounds { get => sounds; }
		[HideInInspector] public string name;
		[SerializeField] AudioClip[] sounds;
	}
}
