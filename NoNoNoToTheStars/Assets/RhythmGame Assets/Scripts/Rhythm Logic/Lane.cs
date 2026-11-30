using System;
using System.Collections;
using System.Collections.Generic;
using Melanchall.DryWetMidi.Interaction;
using Unity.VisualScripting;
using UnityEngine;

public class Lane : MonoBehaviour
{
    [Header("Midi and Output")]
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode input;

    [Header("Object")]
    public GameObject notePrefab; // The enemies notes

    [Header("Note Movement")]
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
