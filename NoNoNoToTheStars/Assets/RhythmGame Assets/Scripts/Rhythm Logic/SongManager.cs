using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using System.IO;
using UnityEngine.Networking;

public class SongManager : MonoBehaviour
{
    [Header("Files")]
    public static SongManager Instance;
    public AudioSource audioSource;

    [Header("References")]
    public Lane[] lanes;
    public GameObject bulletSpawnPoint;

    [Header("Variables")]
    public float songDelayInSeconds;
    public double marginOfError; // Seconds of the player is allowed to miss a note
    public int inputDelayInMilliseconds;

    [Header("Music Notes and Music")]
    
    public string fileLocation;
    public float noteTime;
    public float noteHitX;

    public float noteSpawnX
    {
        get
        {
            return bulletSpawnPoint.transform.position.x;
        }
    }

    public float noteSpawnY
    {
        get
        {
            return bulletSpawnPoint.transform.position.y;
        }
    }
    
    public float noteDespawnX
    {
        get
        {
            return noteHitX - (noteSpawnX - noteHitX);
        }
    }

    public static MidiFile midiFile;

    void Start()
    {
        Instance = this;

        if(Application.streamingAssetsPath.StartsWith("http://") || Application.streamingAssetsPath.StartsWith("https://"))
        {
            StartCoroutine(ReadFromWebsite());
        }
        else
        {
            ReadFromFile();
        }
    }
    
    private IEnumerator ReadFromWebsite()
    {
        using (UnityWebRequest www = UnityWebRequest.Get(Application.streamingAssetsPath + "/" + fileLocation))
        {
            yield return www.SendWebRequest();

            if (www.isNetworkError || www.isHttpError)
            {
                Debug.Log(www.error);
            }
            else
            {
                byte[] midiData = www.downloadHandler.data;
                using (MemoryStream stream = new MemoryStream(midiData))
                {
                    midiFile = MidiFile.Read(stream);
                    GetDataFromMidi();
                }
            }
        }
    }

    private void ReadFromFile()
    {
        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation);
        GetDataFromMidi();
    }

    public void GetDataFromMidi()
    {
        var notes = midiFile.GetNotes();
        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count];

        notes.CopyTo(array, 0);

        foreach(var lane in lanes)
        {
            lane.SetTimeStamps(array);
        }

        // Processing Notes
        Invoke(nameof(StartSong), songDelayInSeconds);
    }

    public void StartSong()
    {
        audioSource.Play();
    }

    public static double GetAudioSourceTime()
    {
        return (double)Instance.audioSource.timeSamples /Instance.audioSource.clip.frequency;
    }

}
