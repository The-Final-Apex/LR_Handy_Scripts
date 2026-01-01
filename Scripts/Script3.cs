using UnityEngine;
using UnityEngine.UI;

public class QuickMenu : MonoBehaviour
{
    [Header("Menu UI")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    
    [Header("Sub Menus")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject saveLoadPanel;
    
    [Header("Settings")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider voiceSlider;
    [SerializeField] private Toggle autoSkipToggle;
    [SerializeField] private Slider textSpeedSlider;
    [SerializeField] private Toggle fullscreenToggle;
    
    [Header("Save/Load")]
    [SerializeField] private GameObject saveSlotPrefab;
    [SerializeField] private Transform saveSlotsParent;
    
    private bool isMenuOpen = false;
    
    void Start()
    {
        // Hide menu on start
        menuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        saveLoadPanel.SetActive(false);
        
        // Setup button events
        resumeButton.onClick.AddListener(ResumeGame);
        saveButton.onClick.AddListener(ShowSaveMenu);
        loadButton.onClick.AddListener(ShowLoadMenu);
        settingsButton.onClick.AddListener(ShowSettings);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        quitButton.onClick.AddListener(QuitGame);
        
        // Load settings
        LoadSettings();
    }
    
    void Update()
    {
        // Open/close menu with ESC key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }
    
    void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        menuPanel.SetActive(isMenuOpen);
        
        if (isMenuOpen)
        {
            // Pause game
            Time.timeScale = 0f;
            // Hide sub-menus
            settingsPanel.SetActive(false);
            saveLoadPanel.SetActive(false);
        }
        else
        {
            // Resume game
            Time.timeScale = 1f;
        }
    }
    
    void ResumeGame()
    {
        isMenuOpen = false;
        menuPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    void ShowSettings()
    {
        settingsPanel.SetActive(true);
        saveLoadPanel.SetActive(false);
    }
    
    void ShowSaveMenu()
    {
        saveLoadPanel.SetActive(true);
        settingsPanel.SetActive(false);
        RefreshSaveSlots();
    }
    
    void ShowLoadMenu()
    {
        saveLoadPanel.SetActive(true);
        settingsPanel.SetActive(false);
        RefreshSaveSlots();
    }
    
    void RefreshSaveSlots()
    {
        // Clear existing slots
        foreach (Transform child in saveSlotsParent)
        {
            Destroy(child.gameObject);
        }
        
        // Create save slots (example: 3 slots)
        for (int i = 1; i <= 3; i++)
        {
            GameObject slot = Instantiate(saveSlotPrefab, saveSlotsParent);
            SaveSlot slotScript = slot.GetComponent<SaveSlot>();
            
            if (slotScript != null)
            {
                slotScript.Setup(i, SaveSlot.SlotType.Save);
            }
        }
    }
    
    void LoadSettings()
    {
        // Load from PlayerPrefs
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        voiceSlider.value = PlayerPrefs.GetFloat("VoiceVolume", 0.8f);
        autoSkipToggle.isOn = PlayerPrefs.GetInt("AutoSkip", 1) == 1;
        textSpeedSlider.value = PlayerPrefs.GetFloat("TextSpeed", 0.05f);
        fullscreenToggle.isOn = Screen.fullScreen;
        
        // Apply settings immediately
        ApplySettings();
    }
    
    public void ApplySettings()
    {
        // Save to PlayerPrefs
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
        PlayerPrefs.SetFloat("VoiceVolume", voiceSlider.value);
        PlayerPrefs.SetInt("AutoSkip", autoSkipToggle.isOn ? 1 : 0);
        PlayerPrefs.SetFloat("TextSpeed", textSpeedSlider.value);
        
        // Apply to game
        Screen.fullScreen = fullscreenToggle.isOn;
        
        // Update your other systems
        if (FindObjectOfType<Scene03Events>())
        {
            FindObjectOfType<Scene03Events>().autoSkipEnabled = autoSkipToggle.isOn;
        }
        
        PlayerPrefs.Save();
    }
    
    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    
    void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    // Quick save/load from anywhere
    public void QuickSave(int slot = 1)
    {
        // Save current game state
        PlayerPrefs.SetInt("QuickSave_Slot" + slot + "_Scene", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.SetInt("QuickSave_Slot" + slot + "_Event", FindObjectOfType<Scene03Events>().eventPos);
        PlayerPrefs.SetString("QuickSave_Slot" + slot + "_Time", System.DateTime.Now.ToString("HH:mm"));
        PlayerPrefs.Save();
        
        Debug.Log("Game saved in slot " + slot);
    }
    
    public void QuickLoad(int slot = 1)
    {
        if (PlayerPrefs.HasKey("QuickSave_Slot" + slot + "_Scene"))
        {
            int scene = PlayerPrefs.GetInt("QuickSave_Slot" + slot + "_Scene");
            int eventPos = PlayerPrefs.GetInt("QuickSave_Slot" + slot + "_Event");
            
            // Load the scene and set event position
            SceneManager.LoadScene(scene);
            // Note: You'll need to pass the eventPos to the loaded scene
        }
    }
}
