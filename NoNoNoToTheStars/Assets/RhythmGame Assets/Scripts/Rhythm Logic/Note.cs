using UnityEngine;

public class Note : MonoBehaviour
{
    [Header("Note")]
    public Melanchall.DryWetMidi.MusicTheory.NoteName noteRestriction;
    public KeyCode input;

    double timeInstatiated;
    public float assignedTIme;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeInstatiated = SongManager.GetAudioSourceTime();
    }

    // Update is called once per frame
    void Update()
    {
        double timeSinceInstantiated = SongManager.GetAudioSourceTime() - timeInstatiated;

        float t = (float)(timeSinceInstantiated / (SongManager.Instance.noteTime * 2));

        

        if(t > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(Vector3.right * SongManager.Instance.noteSpawnX, Vector3.right * SongManager.Instance.noteHitX, t);
            GetComponent<SpriteRenderer>().enabled = true;
        }
    }
}
