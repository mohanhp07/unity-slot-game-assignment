using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Reels & Symbols")]
    public List<ReelController> reels;
    public List<SymbolData> symbols;

    [Header("Controls & Lever")]
    public Button spinButton;
    public Button leverButton;
    public Image leverImage;
    public Sprite leverUpSprite;
    public Sprite leverDownSprite;
    public Button betMinusButton;
    public Button betPlusButton;

    [Header("HUD Text")]
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI betText;
    public TextMeshProUGUI winText;

    [Header("Win Popup")]
    public GameObject winPopupPanel;
    public TextMeshProUGUI winPopupText;
    public Button closePopupButton;

    [Header("Economy Settings")]
    public int startingCredits = 1000;
    public int currentBet = 10;
    public int betStep = 10;
    public int minBet = 10;
    public int maxBet = 100;

    private int credits;
    private int lastWin;
    private bool isRoundActive;

    private void Start()
    {
        credits = startingCredits;
        foreach (var reel in reels)
        {
            reel.Initialize(symbols);
        }

        if (spinButton != null) spinButton.onClick.AddListener(OnSpinRequested);
        if (leverButton != null) leverButton.onClick.AddListener(OnSpinRequested);
        if (betMinusButton != null) betMinusButton.onClick.AddListener(() => ChangeBet(-betStep));
        if (betPlusButton != null) betPlusButton.onClick.AddListener(() => ChangeBet(betStep));
        if (closePopupButton != null && winPopupPanel != null)
            closePopupButton.onClick.AddListener(() => winPopupPanel.SetActive(false));

        if (winPopupPanel != null) winPopupPanel.SetActive(false);
        UpdateHUD();
    }

   private void Update()
{
    if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !isRoundActive)
    {
        OnSpinRequested();
    }
}

    private void ChangeBet(int delta)
    {
        if (isRoundActive) return;
        currentBet = Mathf.Clamp(currentBet + delta, minBet, maxBet);
        UpdateHUD();
    }

    public void OnSpinRequested()
    {
        if (isRoundActive || credits < currentBet) return;
        StartCoroutine(RunSpinRound());
    }

    private IEnumerator RunSpinRound()
    {
        isRoundActive = true;
        credits -= currentBet;
        lastWin = 0;
        if (winPopupPanel != null) winPopupPanel.SetActive(false);
        UpdateHUD();
        SetControlsInteractable(false);

        if (leverImage != null && leverDownSprite != null)
            leverImage.sprite = leverDownSprite;

        foreach (var reel in reels)
        {
            reel.StartSpin();
        }

        yield return new WaitForSeconds(0.25f);
        if (leverImage != null && leverUpSprite != null)
            leverImage.sprite = leverUpSprite;

        List<SymbolData> results = new List<SymbolData>();
        for (int i = 0; i < reels.Count; i++)
        {
            results.Add(PickWeightedSymbol());
        }

        for (int i = 0; i < reels.Count; i++)
        {
            yield return new WaitForSeconds(0.55f);
            reels[i].StopSpin(results[i]);
        }

        yield return new WaitForSeconds(0.15f);
        EvaluateWin(results);

        SetControlsInteractable(true);
        isRoundActive = false;
    }

    private void EvaluateWin(List<SymbolData> results)
    {
        if (results.Count == 0) return;

        bool allMatch = true;
        SymbolData first = results[0];
        for (int i = 1; i < results.Count; i++)
        {
            if (results[i] != first)
            {
                allMatch = false;
                break;
            }
        }

        if (allMatch)
        {
            lastWin = currentBet * first.payoutMultiplier;
            credits += lastWin;
            UpdateHUD();

            if (winPopupPanel != null)
            {
                winPopupPanel.SetActive(true);
                if (winPopupText != null)
                    winPopupText.text = $"JACKPOT WIN!\n3x {first.symbolName.ToUpper()}\n+{lastWin} CREDITS";
            }
        }
        else
        {
            UpdateHUD();
        }
    }

    private SymbolData PickWeightedSymbol()
    {
        int totalWeight = 0;
        foreach (var s in symbols) totalWeight += s.spawnWeight;

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;
        foreach (var s in symbols)
        {
            cumulative += s.spawnWeight;
            if (roll < cumulative) return s;
        }
        return symbols[0];
    }

    private void SetControlsInteractable(bool state)
    {
        if (spinButton != null) spinButton.interactable = state && credits >= currentBet;
        if (leverButton != null) leverButton.interactable = state && credits >= currentBet;
        if (betMinusButton != null) betMinusButton.interactable = state;
        if (betPlusButton != null) betPlusButton.interactable = state;
    }

    private void UpdateHUD()
    {
        if (creditsText != null) creditsText.text = $"CREDITS: {credits}";
        if (betText != null) betText.text = $"BET: {currentBet}";
        if (winText != null) winText.text = $"WIN: {lastWin}";
    }
}