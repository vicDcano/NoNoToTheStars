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
    // Put the notes from the midi file into an array and is set in a que like line
    private List<Note> notes = new List<Note>();
    public List<double> timpeStamps = new List<double>();
    public float speedLimit = 7f;

    int spawnIndex = 0;
    int inputIndex = 0;

    public void SetTimeStamps(Melanchall.DryWetMidi.Interaction.Note[] array)
    {
        foreach(var note in array)
        {
            if(note.NoteName == noteRestriction)
            {
                var metricTimeSpan = TimeConverter.ConvertTo<MetricTimeSpan> (note.Time, SongManager.midiFile.GetTempoMap());

                timpeStamps.Add((double)metricTimeSpan.Minutes * 60f+ metricTimeSpan.Seconds + metricTimeSpan.Milliseconds / 1000f);
            }
        }
    }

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
