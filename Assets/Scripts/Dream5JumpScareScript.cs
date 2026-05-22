using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dream5JumpScareScript : RyanBehaviour
{
    public GameObject[] eyeballWatchers;
    GameObject dreamEndStuff;
    AudioClip[] monsterGurgleSounds;
    bool jumpScareTriggered;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Awake()
    {
        base.FindAllTheThings();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        dreamEndStuff = RyanMethod.FindGameObjectWithString("DreamEndStuff");
        eyeballWatchers = new GameObject[3];
        foreach (Transform child in dreamEndStuff.transform)
        {
            if (child.name == "EyeballWatcher1") eyeballWatchers[0] = child.gameObject;
            else if (child.name == "EyeballWatcher2") eyeballWatchers[1] = child.gameObject;
            else if (child.name == "EyeballWatcher3") eyeballWatchers[2] = child.gameObject;
        }
        monsterGurgleSounds = new AudioClip[3];
        monsterGurgleSounds[0] = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterGurgleSounds/Resources/MonsterGurgleSound10");
        monsterGurgleSounds[1] = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterGurgleSounds/Resources/MonsterGurgleSound1");
        monsterGurgleSounds[2] = Resources.Load<AudioClip>("Sounds/MonsterSounds/MonsterGurgleSounds/Resources/MonsterGurgleSound7");
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Update()
    {
        if (_playerState.hasEyeballOfCthulhu && Mathf.Abs(playerHeadObject.transform.position.y - eyeballWatchers[0].transform.position.y) < 1.5f && !jumpScareTriggered) JumpscarePlayer();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void JumpscarePlayer()
    {
        StartCoroutine(JumpscarePlayerCoroutine());
        playerHeadAudioSource.volume = 1;
        playerHeadAudioSource.pitch = 1;
        playerHeadAudioSource.PlayOneShot(monsterGurgleSounds[0]);
        playerHeadAudioSource.PlayOneShot(monsterGurgleSounds[0]);
        playerHeadAudioSource.PlayOneShot(monsterGurgleSounds[0]);
        playerHeadAudioSource.PlayOneShot(monsterGurgleSounds[0]);
        playerHeadAudioSource.PlayOneShot(monsterGurgleSounds[0]);
    }

    IEnumerator JumpscarePlayerCoroutine()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"Dream5JumpScareScript: JumpscarePlayer()");
        jumpScareTriggered = true;
        yield return new WaitForSeconds(0.25f);
        StartCoroutine(_camera.CameraLookAtCoroutine(eyeballWatchers[0], 20));
        for (int i = 0; i < eyeballWatchers.Length; i++)
        {
            AudioSource audioSource = eyeballWatchers[i].GetComponent<AudioSource>();
            audioSource.volume = 1;
            audioSource.pitch = 1;
            audioSource.PlayOneShot(monsterGurgleSounds[i]);
            _task.MoveObjectToPosition(eyeballWatchers[i], eyeballWatchers[i].transform.position + eyeballWatchers[i].transform.forward * 10, 30);
        }
    }
}