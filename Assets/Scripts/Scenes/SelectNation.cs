using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectNation : MonoBehaviour
{
    [Serializable]
    private class Explorer
    {
        public int nationId;
        public string faction;
        public string displayName;
        public string authority;
        [TextArea] public string biography;
        public Sprite portrait;
        public Sprite commissionIllustration;
        public Button option;
    }

    [Serializable]
    private class PrologueChapter
    {
        public Sprite illustration;
        public string heading;
        [TextArea] public string caption;
    }

    [SerializeField] private Explorer[] explorers;
    [SerializeField] private Sprite activeOption;
    [SerializeField] private Sprite inactiveOption;
    [SerializeField] private GameObject picker;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text factionName;
    [SerializeField] private TMP_Text explorerName;
    [SerializeField] private TMP_Text biography;

    [SerializeField] private PrologueChapter[] chapters;
    [SerializeField] private GameObject prologue;
    [SerializeField] private Image illustration;
    [SerializeField] private TMP_Text chapterNumber;
    [SerializeField] private TMP_Text chapterHeading;
    [SerializeField] private TMP_Text chapterCaption;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueLabel;

    [SerializeField] private string previousScene = "MainMenu";
    [SerializeField] private string nextScene = "Map01";

    private int selectedExplorer;
    private int chapterIndex;
    private bool leavingScene;

    private void Start()
    {
        SelectExplorer(0);
    }

    public void SelectExplorer(int index)
    {
        selectedExplorer = index;
        Explorer explorer = explorers[index];
        portrait.sprite = explorer.portrait;
        factionName.text = explorer.faction;
        explorerName.text = explorer.displayName;
        biography.text = explorer.biography;

        for (int i = 0; i < explorers.Length; i++)
            explorers[i].option.image.sprite = i == index ? activeOption : inactiveOption;
    }

    public void BackToTitle()
    {
        LoadScene(previousScene);
    }

    public void BeginPrologue()
    {
        picker.SetActive(false);
        prologue.SetActive(true);
        ShowChapter(0);
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }

    public void PreviousChapter()
    {
        if (chapterIndex > 0)
        {
            ShowChapter(chapterIndex - 1);
            return;
        }

        prologue.SetActive(false);
        picker.SetActive(true);
        EventSystem.current.SetSelectedGameObject(explorers[selectedExplorer].option.gameObject);
    }

    public void ContinuePrologue()
    {
        if (chapterIndex < chapters.Length - 1)
        {
            ShowChapter(chapterIndex + 1);
            return;
        }

        Settings.playerNationId = explorers[selectedExplorer].nationId;
        LoadScene(nextScene);
    }

    private void ShowChapter(int index)
    {
        chapterIndex = index;
        PrologueChapter chapter = chapters[index];
        Explorer explorer = explorers[selectedExplorer];
        illustration.sprite = index == 0 && explorer.commissionIllustration != null
            ? explorer.commissionIllustration
            : chapter.illustration;
        chapterNumber.text = $"Prologue  {index + 1} / {chapters.Length}";
        chapterHeading.text = chapter.heading;
        chapterCaption.text = chapter.caption.Replace("{authority}", explorer.authority);
        continueLabel.text = index == chapters.Length - 1 ? "Start Game" : "Continue";
    }

    private void LoadScene(string sceneName)
    {
        if (leavingScene)
            return;

        leavingScene = true;
        SceneManager.LoadScene(sceneName);
    }
}
