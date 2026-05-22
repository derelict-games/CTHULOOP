using UnityEngine;
using static SpawnScript;

public class DialogueDumpScript : RyanBehaviour
{
    public DialogueDisplayScript _dialogue;
    public string[] dialogueArrayCthulhu;
    public string[] dialogueArrayCultist;
    public string[] dialogueArrayCurrent;
    public int dialogueIndexCurrent;

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    void Start()
    {
        _dialogue = GetComponent<DialogueDisplayScript>();
        CthulhuDialogueDump();
    }

    //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

    public void CthulhuDialogueDump()
    {
        dialogueArrayCthulhu = new string[6];
        dialogueArrayCthulhu[0] = "Ph'nglui mglw'nafh Y' R'lyeh wgah'nagl fhtagn";
        dialogueArrayCthulhu[1] = "Tharanak legeth'drn ya'LOOP nwngluii ot ph'nilgh'ri gn'thh";
        dialogueArrayCthulhu[2] = "Thge ahogog LO'OPwem hnah ph'nglui shuggog, Y' ahlloig, ah injlsilip ot shuggoth lloig l' chplor'gel nilgh'ri h' tnocilnts";
        dialogueArrayCthulhu[3] = "C'llll ah'lw'nafh rplothd pLOOPdna ot legeth ph'nglui miklst ot n'ghftog, mgepah mgepah'gotha cahf c'ahnythor";
        dialogueArrayCthulhu[4] = "Cahf ah nafl mglw'nafh hh' ahor syha'LOOP ah'legeth, ng or'azath syha'hnahh n'ghftephai n'gha ahornah ah'mglw'nafh";
        dialogueArrayCthulhu[5] = "Y' nefejd nilgh'ri ot ya nwngluii llll L'OOP l' zhro";
    }

    public void CultistDialogueDump()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDumpScript: CultistDialogueDumpConsolidator({_spawn.checkpointCurrent})");
        // POPULATE DIALOGUE ARRAY ACCORDING TO WHERE IN THE GAME WE ARE
        switch (_spawn.checkpointCurrent)
        {
            case (Checkpoint.Loop1):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "You... lost...",
                        "Here... Old R'lyeh...", 
                        "Trapped... loop...", 
                        "Our lord... incomplete...", 
                        "His eye... behind you... staring..."
                    };
                    break;
                }
            case (Checkpoint.Dream1Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Offer... Him... eye...",
                        "Let... Him... see...",
                    };
                    break;
                }
            case (Checkpoint.Dream1End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer... Him... eye...",
                            "Let... Him... see...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "His Majesty... pleased...",
                            "Go... next loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop2):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Old Cthulhu... dreaming...",
                        "Behold... His dream...",
                        "Another eye... lost inside...",
                        "Many false eyes... dangerous...",
                        "Beware... in there... every moment... brings despair...",
                        "Madness... delirium... lunacy... frenzy...",
                        "Linger overlong... you will go loopy... heh, heh, heh...",
                        "Enter... retrieve... true eye...",
                        "The eye... of the SERPENT...",
                    };
                    break;
                }
            case (Checkpoint.Dream2Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Enter... retrieve... true eye...",
                        "The eye... of the SERPENT...",
                    };
                    break;
                }
            case (Checkpoint.Dream2End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Good servant...",
                            "Cthulhu... pleased...",
                            "Barely... awoken...",
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Four... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop2End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Good servant...",
                            "Cthulhu... pleased...",
                            "Barely... awoken...",
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Four... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop3):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Do you... dream... too...?",
                        "Did dreams... bring you... to Him...?",
                        "Soon... the stars... will be ready...",
                        "When... He... sees...",
                        "So too... will we...",
                        "Enter... retrieve... true eye...",
                        "The eye... that FOLLOWS...",
                    };
                    break;
                }
            case (Checkpoint.Dream3Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Enter... retrieve... true eye...",
                        "The eye... that FOLLOWS...",
                    };
                    break;
                }
            case (Checkpoint.Dream3End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Three... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop3End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Three... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop4):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Faithful... pilgrimage... liberation... restoration...",
                        "Retrieve... the eye... that FOLLOWS...",
                    };
                    break;
                }
            case (Checkpoint.Dream4Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Retrieve... the eye... that FOLLOWS...",
                    };
                    break;
                }
            case (Checkpoint.Dream4End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Two... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop4End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Two... remain...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop5):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Didn't I... just... see... you...?",
                        "How long... has passed...",
                        "My mind... slipping...",
                        "The next eye... WHISPERS...",
                    };
                    break;
                }
            case (Checkpoint.Dream5Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "Retrieve... the eye... that WHISPERS..."
                    };
                    break;
                }
            case (Checkpoint.Dream5End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "To you... it whispers...",
                            "To me... it screams...",
                            "I still... hear... all of them...",
                            "My mind... needs... rest...",
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "The stars... nearly... right",
                            "Bring us... into... night...",
                            "Only one... remains...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop5End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "To you... it whispers...",
                            "To me... it shrieks...",
                            "Offer... eye...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "The stars... nearly... right",
                            "Bring us... into... night...",
                            "Only one... remains...",
                            "Next... loop...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop6):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "WHISPERS...",
                    };
                    break;
                }
            case (Checkpoint.Dream6Start):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "WHISPERS...",
                    };
                    break;
                }
            //case (Checkpoint.Dream6End | Checkpoint.Loop6End):
            //    {
            //        if (_playerState.hasEyeballOfCthulhu)
            //        {
            //            dialogueArrayCultist = new string[]
            //            {
            //                "Offer...",
            //            };
            //        }
            //        else
            //        {
            //            dialogueArrayCultist = new string[]
            //            {
            //                "The stars... nearly ready...",
            //                "Next... loop... final...",
            //                "No more... loops...",
            //                "You... can... escape...",
            //            };
            //        }
            //        break;
            //    }
            case (Checkpoint.Dream6End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "The stars... are... ready...",
                            "He... will... ascend...",
                            "Next... loop... final...",
                            "You... can... escape...",
                            "I... can... rest...",
                            "Heh... heh... heh...",
                        };
                    }
                    break;
                }
            case (Checkpoint.Loop6End):
                {
                    if (_playerState.hasEyeballOfCthulhu)
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "Offer...",
                        };
                    }
                    else
                    {
                        dialogueArrayCultist = new string[]
                        {
                            "The stars... are... ready...",
                            "He... will... ascend...",
                            "Next... loop... final...",
                            "You... can... escape...",
                            "I... can... rest...",
                            "Heh... heh... heh...",
                        };
                    }
                    break;
                }
            case (Checkpoint.LoopFinal):
                {
                    dialogueArrayCultist = new string[]
                    {
                        "...",
                    };
                    break;
                }
            default: break;
        }
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDumpScript: CultistDialogueDumpConsolidator(dialogueArrayCultist: {dialogueArrayCultist})");
    }

    public void DisplayCthulhuDialogue(int i)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDumpScript: DisplayCthulhuDialogue({i})");
        dialogueIndexCurrent = 0;
        dialogueArrayCurrent = new string[1] { dialogueArrayCthulhu[i] };
        _dialogue.DisplayDialogue(dialogueArrayCthulhu[i], null, true, _dialogue.dialogueFontCthulhu, _dialogue.fontSizeCthulhu);
    }

    public void DisplayCultistDialogue(int i)
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDumpScript: DisplayCultistDialogue({i})");
        dialogueArrayCurrent = dialogueArrayCultist;
        dialogueIndexCurrent = i;
        _dialogue.DisplayDialogue(dialogueArrayCurrent[dialogueIndexCurrent], "CULTIST", true);
    }

    public void MonolithSignText()
    {
        if (_dev.displayMethodEntryLogs) Debug.LogWarning($"DialogueDumpScript: MonolithSignText()");
        dialogueArrayCurrent = new string[1]
        {"That is not dead which can eternal lie... " +
            "And with strange eons, even death may die."};
        dialogueIndexCurrent = 0;
        _dialogue.DisplayDialogue(dialogueArrayCurrent[dialogueIndexCurrent], true);
    }
}
