using System;
using System.Collections;
using System.Collections.Generic;
using Melanchall.DryWetMidi.Interaction;
using UnityEngine;

public class Lane : MonoBehaviour
{
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode input;

    public GameObject notePrefab;

    List<Note> notes = new List<Note>();
    public List<double> timpeStamps = new List<double>();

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
                var note = Instantiate(notePrefab, transform);
                notes.Add(note.GetComponent<Note>());

                note.GetComponent<Note>().assignedTIme = (float)timpeStamps[spawnIndex];

                spawnIndex++;
            }
        }

        if(inputIndex < timpeStamps.Count)
        {
            double timeStamp = timpeStamps[inputIndex];
            double marginOfError = SongManager.Instance.marginOfError;
            double audioTime = SongManager.GetAudioSourceTime() - (SongManager.Instance.inputDelayInMilliseconds / 100.0);

            if(Input.GetKeyDown(input))
            {
                if(Math.Abs(audioTime - timeStamp) < marginOfError)
                {
                    Hit();
                    print($"Hit on {inputIndex} note");
                    Destroy(notes[inputIndex].gameObject);
                    inputIndex++;
                }

                else
                {
                    print($"Hit innaccurate on {inputIndex} note with {Math.Abs(audioTime - timeStamp)} delay");
                }
            }

            if(timeStamp + marginOfError <= audioTime)
            {
                Miss();
                print($"Missed {inputIndex} note");
                inputIndex++;
            }
        }
    }

    private void Hit()
    {
        
    }

    private void Miss()
    {
        
    }
}
