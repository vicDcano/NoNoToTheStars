/****************************************************************************************************************************************************************
* 
* In this script we use the empty game object to spawn the enemies paint ball music notes
* and gather the data needed to spawn said music notes from the empty game object foward towards the statue.
*
****************************************************************************************************************************************************************/

using System.Collections.Generic;
using Melanchall.DryWetMidi.Interaction;
using UnityEngine;

public class Lane : MonoBehaviour
{
    [Header("Midi and Output")]
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode input; // Music note Key they will represent from the midi file

    [Header("Object")]
    public GameObject notePrefab; // The enemies paintball notes

    [Header("Note Movement")]
    // Put the notes from the midi file into an array and is set in a queue line
    public List<double> timpeStamps = new List<double>();
    public float speedLimit = 7f; // Adjusting the speed for the songs, will update this later to match the tempo for specific songs

    int spawnIndex = 0;

    // The data it was populated and gathered from the midi file for the specific lane will sync up to the song
    // With the time stamps from the midi file and will match the song itself, if done correctly
    public void SetTimeStamps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        // from the specific lane and its populated queue line will be called out from the time stamp to be release by the time it is needed
        foreach(var note in array)
        {
            if(note.NoteName == noteRestriction)
            {
                var metricTimeSpan = TimeConverter.ConvertTo<MetricTimeSpan> (note.Time, SongManager.midiFile.GetTempoMap());

                timpeStamps.Add((double)metricTimeSpan.Minutes * 60f+ metricTimeSpan.Seconds + metricTimeSpan.Milliseconds / 1000f);
            }
        }
    }

    // Update function to keep the lane in sync and matching while moving the notes from right to left
    // This also updates the index of the queue line moving to the next note in line
    void Update()
    {
        if(spawnIndex < timpeStamps.Count)
        {
            if(SongManager.GetAudioSourceTime() >= timpeStamps[spawnIndex] - SongManager.Instance.noteTime)
            {
                GameObject noteOrb = Instantiate(notePrefab, transform.position, Quaternion.identity, transform);

                Note noteScript = noteOrb.GetComponent<Note>();

                if(noteScript != null)
                {
                    noteScript.speed = speedLimit;
                }
                spawnIndex++;
            }
        }

    }

}
