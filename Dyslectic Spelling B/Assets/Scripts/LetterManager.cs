using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using Random = System.Random;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using Unity.VisualScripting;
public class LetterManager : MonoBehaviour
{
    public static char letterchoosen;
    public GameObject[] slotList;
    private static GameObject selectedSlot;
    private GameObject[] letteredSlots;
    public GameObject Camera;
    private int Spelled = 0;
    Words word;
    private char[] wordletters;
    public static char letter;
    public GameObject CloudUI;
    public GameObject SpeachUI;
    public GameObject FailedUI;
    public GameObject BackUI;
    public GameObject ContinueUI;
    public GameObject WinUI;
    public GameObject SlotTtext;
    public GameObject CloudTtext;
    public GameObject CheckTtext;
    private string combine;
    public TextMeshProUGUI TimerUI;
    public GameObject Cloudpos1;
    public GameObject Cloudpos2;
    public GameObject Cloudpos3;
    private bool TimerS;
    private float Timer = 120;
    public static bool spawning;
    public List<LevelWords> levelWords = new List<LevelWords>();
    private List<UnityEngine.Object> usedWords = new List<UnityEngine.Object>();
    public AudioSource audioSource;
    public static List<GameObject> Clouds = new List<GameObject>();
    public GameObject CloudPrefab;
    public static bool choosen;
    public static bool UI;
    public static bool sab = false;
    private string filePath = Application.dataPath + "\\MainSave.txt";
    private string[] saveLines;
    private int finished;
    private int tutoralA;
    private int tutoralB;
    private int tutoralC;
    private int tutoralD;
    private int startTutA;
    private int startTutB;
    private Achievments achive = new Achievments();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SlotTtext.SetActive(false);
        CloudTtext.SetActive(false);
        FailedUI.SetActive(false);
        CloudUI.SetActive(false);
        SpeachUI.SetActive(true);
        WinUI.SetActive(false);
        ResetSlots();
        TimerUI.text = Timer.ToString();
        ChooseWord();
        ReadSave();
    }

    // Update is called once per frame
    void Update()
    {
        if (choosen == true) // deletes clouds when player chooses them
        {
            CloudKill();
            CloudKill();
            CloudKill();
        }
        SlotChooseSab();
        if (TimerS == true) 
        {
            TempStop();
            if (spawning == true)
            {
                StartCoroutine(WaitAnime());
            }
            if (Timer > 0)
            {
                Tutorial(startTutA);
                Tutorial(startTutB);
                Timer -= Time.deltaTime;
                TimerUI.text = Mathf.CeilToInt(Timer).ToString();
            }
            else
            {
                Check();
            }
        }
    }
    //Choose word for spelling
    private void ChooseWord()
    {
        LevelWords currentLevelWord = levelWords[(int)Spelled / 10];
        //Picking new word from level
        int newWord = UnityEngine.Random.Range(0, currentLevelWord.word.Length);
        word = currentLevelWord.word[newWord];
        while (usedWords.Contains(word))
        {
            //Keep rolling until it doesnt contain word
            newWord = UnityEngine.Random.Range(0, currentLevelWord.word.Length);
            word = currentLevelWord.word[newWord];
        }
        wordletters = word.BreakingWord();
        audioSource.clip = word.GetAudio();
        audioSource.Play();
        for (int i = 0; i < slotList.Length; i++)
        {
            if (i > wordletters.Length - 1)
            {
                slotList[i].SetActive(false);
            }
        }
        usedWords.Add(word);
        if (!currentLevelWord.word.Contains(usedWords[0]))
        {
            usedWords.Clear();
        }
    }
    #region GamePlayButtons
    //Checks Word
    public void Check()
    {
        CombineSlots();
        TimerS = false;
        spawning = false;
        CloudUI.SetActive(false);
        ResetSlots();
        Camera.GetComponent<Animator>().Play("CameraToTeacher");
        StartCoroutine(WaitBack());
        UI = true;
        if (combine == word.GetWord())
        {
            Spelled++;
            if (Spelled == 40)
            {
                SceneManager.LoadScene(2);
                UpdateSave();
            }
            else
            {
                ChooseWord();
                SetTimer();
                combine = "";
                BDefine();
                if (Spelled == 1)
                {
                    if (achive.IsthisAchievementUnlocked("WordOne") == false)
                    {
                        achive.UnlockAchievement("WordOne");
                    }
                }
                else if (Spelled == 11)
                {
                    if (achive.IsthisAchievementUnlocked("WordEleven") == false)
                    {
                        achive.UnlockAchievement("WordEleven");
                    }
                    ButtonCode.speed = 70f;
                }
                else if (Spelled == 21)
                {
                    if (achive.IsthisAchievementUnlocked("WordTwoOne") == false)
                    {
                        achive.UnlockAchievement("WordTwoOne");
                    }
                    ButtonCode.speed = 90f;
                }
                else if (Spelled == 31)
                {
                    if (achive.IsthisAchievementUnlocked("WordThreeOne") == false)
                    {
                        achive.UnlockAchievement("WordThreeOne");
                    }
                    tutoralD = 0;
                    ButtonCode.speed = 100f;
                }
            }
        }
        else
        {
            FailedUI.SetActive(true);
            ContinueUI.SetActive(false);
            SpeachUI.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "You misspelled " + word.GetWord() + " You got " + Spelled + " correct!";
            usedWords.Clear();
            combine = "";
            ButtonCode.speed = 55f;
            UpdateSave();
        }
    }
    //Go to Spelling
    public void NowSpell()
    {
        spawning = true;
        UI = false;
        ButtonCode.speed = 55f;
        SpeachUI.SetActive(false);
        Camera.GetComponent<Animator>().Play("RCameraToTeacher");
        StartCoroutine(WaitBack());
        StartCoroutine(WaitAnime());
    }
    public void ListenAgain()
    {
        audioSource.clip = word.GetAudio();
        audioSource.Play();
    }
    public void Define()
    {
        SpeachUI.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = word.Origin();
        ContinueUI.SetActive(false);
        BackUI.SetActive(true);
    }
    public void BDefine()
    {
        SpeachUI.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Your word is  ";
        ContinueUI.SetActive(true);
        BackUI.SetActive(false);
    }
    //try again
    public void Retry()
    {
        FailedUI.SetActive(false);
        ContinueUI.SetActive(true);
        Spelled = 0;
        BDefine();
        SetTimer();
        ResetSlots();
        ChooseWord();
    }
    //back to menu
    public void BacktoMenu()
    {
        SceneManager.LoadScene(0);
    }
    //Quit game
    public void Quiting()
    {
        Application.Quit();
    }
    //Waits for animtion to play before turning on
    IEnumerator WaitBack()
    {
        yield return new WaitForSeconds(1);
        if (UI == true)
        {
            SpeachUI.SetActive(true);
        }
        else
        {
            CloudUI.SetActive(true);
        }
    }
    #endregion
    #region SlotCode
    // Checks if a slot is filled and gets the Letter for that slot
    public void CurrentSlot()
    {
        for (int i = 0; i < wordletters.Length; i++) 
        {
            if (slotList[i].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text == " " && slotList[i].activeInHierarchy == true)
            {
                selectedSlot = slotList[i].transform.GetChild(1).gameObject;
                letter = wordletters[i];
                break;
            }
        }
    }
    public static void AddtoSlot(string Letter)
    {
        selectedSlot.GetComponent<TextMeshProUGUI>().text = Letter;
        choosen = true; // deletes clouds
        sab = true; // gives chance to sabatoge
    }
    //Has a chance to pick a slot to sabatoge
    public void SlotChooseSab()
    {
        if (sab == true)
        {
            int chance;
            Random random = new Random();
            chance = random.Next(0, wordletters.Length);
            if (slotList[chance].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text != " ")
            {
                Sabatoge(slotList[chance]);
            }
            sab = false;
        }
    }
    // Uses different sabatogues based on how many words are Spelled
    public void Sabatoge(GameObject slot)
    {
        int chance;
        Random random = new Random();
        chance = random.Next(0, 10);
        if (Spelled <= 10)
        {
            if (chance == 2 || chance == 3 || chance == 4)
            {
                TutorialSab(tutoralA);
                switch (slot.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text)
                {
                    case "W":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "M":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "P":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "B":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "U":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "V":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "T":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "I":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "O":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "Q":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "F":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "E":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "Z":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                    case "S":
                        slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().flipLetters();
                        slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                        break;
                }
            }
        }
        else if (Spelled > 10 && Spelled <= 20)
        {
            if (chance == 2 || chance == 4 || chance == 3 || chance == 0)
            {
                slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().floatLetters();
                slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                TutorialSab(tutoralB);
            }
        }
        else if (Spelled > 30 && Spelled <= 40)
        {
            if (chance == 2 || chance == 4 || chance == 3 || chance == 0 || chance == 1)
            {
                slot.transform.GetChild(1).gameObject.GetComponent<SlotCode>().dispearLetters();
                slot.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("BadBlink");
                TutorialSab(tutoralD);
            }
        }
    }
    //choose the frist blank slot
    public void ChooseSlot()
    {
        for (int i = 0; i < wordletters.Length; i++) 
        {
            if (slotList[i].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text != " ")
            {
                letteredSlots[i] = slotList[i].transform.GetChild(1).gameObject;
            }
        }
    }
    //clears the slots and sets them all to active for the next round
    public void ResetSlots()
    {
        for (int i = 0; i < slotList.Length; i++)
        {
            slotList[i].SetActive(true);
            slotList[i].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = " ";
        }
    }
    //Used for combining all Letters of slots into one word
    private void CombineSlots()
    {
        for (int i = 0; i < wordletters.Length; i++)
        {
            combine += slotList[i].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text;
        }
    }
    #endregion
    #region Clouds
    public void CloudSpawn()
    {
        if (spawning == true && Clouds.Count == 0) 
        {
            choosen = false;
            CurrentSlot();//called to inform what letter clouds need to be spawning and what slot it's connected to
            GameObject Cloud = Instantiate(CloudPrefab);
            GameObject Cloud2 = Instantiate(CloudPrefab);
            GameObject Cloud3 = Instantiate(CloudPrefab);
            Cloud.transform.SetParent(transform, false);
            Cloud2.transform.SetParent(transform, false);
            Cloud3.transform.SetParent(transform, false);
            Cloud.transform.localPosition = Cloudpos1.transform.localPosition;
            Cloud2.transform.localPosition = Cloudpos2.transform.localPosition;
            Cloud3.transform.localPosition = Cloudpos3.transform.localPosition;
            Clouds.Add(Cloud);
            Clouds.Add(Cloud2);
            Clouds.Add(Cloud3);
            if (Spelled > 20 && Spelled <= 30)
            {
                if (Clouds.Count != 0)
                {
                    Clouds[0].GetComponent<ButtonCode>().Blur();
                    Clouds[1].GetComponent<ButtonCode>().Blur();
                    Clouds[2].GetComponent<ButtonCode>().Blur();
                    Tutorial(tutoralC);
                }
            }
        }
    }
    private void TempStop()
    {
        int slotnum = 0;
        for (int i = 0; i < wordletters.Length; i++)
        {
            if (slotList[i].transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text != " " && slotList[i].activeInHierarchy == true)
            {
                slotnum++;
            }
        }
        if (slotnum == wordletters.Length || UI == true)
        {
            choosen = true;
            spawning = false;
        }
        else
        {
            choosen = false;
            spawning = true;
        }
    }
    public void CloudKill()
    {
        if(Clouds.Count != 0)
        {
            Destroy(Clouds[0]);
            Clouds.RemoveAt(0);
        }
    }
    IEnumerator WaitAnime()
    {
        yield return new WaitForSeconds(1);
        CloudSpawn();
        TimerS = true;
    }
    #endregion
    private void SetTimer()
    {
        if (Spelled <= 10)
        {
            Timer = 120;
        }
        else if (Spelled > 10 && Spelled <= 20)
        {
            Timer = 100;
        }
        else if (Spelled > 20 && Spelled <= 30)
        {
            Timer = 80;
        }
        else
        {
            Timer = 60;
        }
    }
    #region Tutorial
    private void ReadSave()
    {
        if (File.Exists(filePath))
        {
            saveLines = File.ReadAllLines(filePath);
            finished = Convert.ToInt32(saveLines[0]);
            tutoralA = Convert.ToInt32(saveLines[1]);
            tutoralB = Convert.ToInt32(saveLines[2]);
            tutoralC = Convert.ToInt32(saveLines[3]);
            tutoralD = Convert.ToInt32(saveLines[4]);
            startTutA = Convert.ToInt32(saveLines[5]);
            startTutB = Convert.ToInt32(saveLines[6]);
        }
    }
    private void UpdateSave()
    {
        if (File.Exists(filePath))
        {
            saveLines[0] = (finished).ToString();
            saveLines[1] = (tutoralA).ToString();
            saveLines[2] = (tutoralB).ToString();
            saveLines[3] = (tutoralC).ToString();
            saveLines[4] = (tutoralD).ToString();
            saveLines[5] = (startTutA).ToString();
            saveLines[6] = (startTutB).ToString();
            File.WriteAllLines(filePath, saveLines);
        }
    }
    private void Tutorial(int play)
    {
        if (play == 1 && Spelled == 0 && startTutA == 0)
        {
            CheckTtext.SetActive(true);
            CloudTtext.SetActive(false);
        }
        else if (play == 1 && Spelled == 0 && startTutA == 1)
        {
            CloudTtext.SetActive(true);
        }
        else
        {
            CheckTtext.SetActive(false);
        }
    }
    private void TutorialSab(int play)
    {
        if (play == 1 && Spelled == 0)
        {
            SlotTtext.SetActive(true);
            SlotTtext.GetComponent<TextMeshProUGUI>().text = "Watch out for flipped letters. Drag the flipped letter out of the cloud!";
            startTutA = 0;
        }
        else if (play == 1 && Spelled == 10)
        {
            SlotTtext.SetActive(true);
            SlotTtext.GetComponent<TextMeshProUGUI>().text = "Watch out for floating letters. Drag the floating letter back down!";
            tutoralB = 0;
        }
        else if (play == 1 && Spelled == 20)
        {
            CloudTtext.SetActive(true);
            CloudTtext.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Some letter will not be fully clear when in their clouds. So be careful with what letter you pick!";
            tutoralC = 0;
        }
        else if (play == 1 && Spelled == 30)
        {
            SlotTtext.SetActive(true);
            SlotTtext.GetComponent<TextMeshProUGUI>().text = "Be on the look out for diseparing letters! Nothing can stop them!";
            tutoralD = 0;
        }
        else
        {
            SlotTtext.SetActive(false);
            CloudTtext.SetActive(false);
        }
    }
    #endregion
}
