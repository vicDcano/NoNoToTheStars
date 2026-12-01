/****************************************************************************************************************************************************************
* 
* This scripts monitors and manages the song and the lanes that releases the song notes 
*
****************************************************************************************************************************************************************/

using UnityEngine;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

public class SongManager : MonoBehaviour
{
    [Header("Files")]
    public static SongManager Instance;
    public AudioSource audioSource;

    [Header("References")]
    public Lane[] lanes; // Music notes coming out of, this is where the empty game objects are attached to

    [Header("Variables")]
    public float songDelayInSeconds; // Delays the notes of the song a bit for queueing
    public double marginOfError; // Seconds of the player is allowed to miss a note
    public int inputDelayInMilliseconds; // User input delay to make sure no accidental double taps
    public float noteTime; // Timing of the notes

    [Header("Music Notes and Music")]
    public string fileLocation; // Song location and file inserted here so it plays in the gameplay

    // This is the file for the notes data will come from and spawn the notes
    public static MidiFile midiFile; 

    // At the start of the game, we read the web address for the song for a midi file and song
    void Start()
    {
        Instance = this;

        // if(Application.streamingAssetsPath.StartsWith("http://") || Application.streamingAssetsPath.StartsWith("https://"))
        // {
        //     StartCoroutine(ReadFromWebsite());
        // }
        // else
        // {
        //     ReadFromFile();
        // }

        ReadFromFile(); // Read from the inspector of the file location for the midi file
    }
    
    // This void function reads the online portion of the midi file into our notes for the lanes
    // private IEnumerator ReadFromWebsite()
    // {
    //     using (UnityWebRequest www = UnityWebRequest.Get(Application.streamingAssetsPath + "/" + fileLocation))
    //     {
    //         yield return www.SendWebRequest();

    //         if (www.isNetworkError || www.isHttpError)
    //         {
    //             Debug.Log(www.error);
    //         }
    //         else
    //         {
    //             byte[] midiData = www.downloadHandler.data;
    //             using (MemoryStream stream = new MemoryStream(midiData))
    //             {
    //                 midiFile = MidiFile.Read(stream);
    //                 GetDataFromMidi();
    //             }
    //         }
    //     }
    // }

    // Reads the midi file from the file location within the project
    private void ReadFromFile()
    {
        midiFile = MidiFile.Read(Application.streamingAssetsPath + "/" + fileLocation); // important to read directly from Streaming Assets
        GetDataFromMidi(); // Enters the function to starts populating the queue lines
    }

    // This void function is to read the data of the mid files for the lanes to start queueing 
    // the notes and put time stamps for the notes to appear in the correct lane
    public void GetDataFromMidi()
    {
        var notes = midiFile.GetNotes(); // turn the data of notes of the midi file to notes
        var array = new Melanchall.DryWetMidi.Interaction.Note[notes.Count]; // Puts the notes into an array

        notes.CopyTo(array, 0);

        // For each lanes they will populate a specific lane with the time stamp of the notes from the midi file
        foreach(var lane in lanes)
        {
            lane.SetTimeStamps(array); //Specific lane will get their music notes
        }

        // Processing Notes
        Invoke(nameof(StartSong), songDelayInSeconds);
    }

    // Plays the song
    public void StartSong()
    {
        audioSource.Play();
    }

    // Syncs up the midi file and the song to match with the correct time stamps and tempo
    public static double GetAudioSourceTime()
    {
        return (double)Instance.audioSource.timeSamples /Instance.audioSource.clip.frequency;
    }

}
