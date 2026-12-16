using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Reel Slot Images (Top to Bottom: Y = 300, 150, 0, -150, -300)")]
    public List<Image> slotImages;

    [Header("Spin Settings")]
    public float spinSpeed = 1800f;
    public float symbolSpacing = 150f;

    private List<SymbolData> symbolPool;
    private SymbolData[] currentSymbols;
    private SymbolData targetCenterSymbol;
    private bool isSpinning;

    public bool IsSpinning => isSpinning;
    public SymbolData CenterSymbol => targetCenterSymbol;

    public void Initialize(List<SymbolData> symbols)
    {
        symbolPool = symbols;
        currentSymbols = new SymbolData[slotImages.Count];

        for (int i = 0; i < slotImages.Count; i++)
        {
            SymbolData randomSym = GetRandomSymbol();
            currentSymbols[i] = randomSym;
            slotImages[i].sprite = randomSym.icon;
        }
        targetCenterSymbol = currentSymbols[2];
    }

    public void StartSpin()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinRoutine());
        }
    }

    public void StopSpin(SymbolData predeterminedCenter)
    {
        targetCenterSymbol = predeterminedCenter;
        isSpinning = false;
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;
        float bottomLimit = -symbolSpacing * 2.5f;

        while (isSpinning)
        {
            for (int i = 0; i < slotImages.Count; i++)
            {
                RectTransform rt = slotImages[i].rectTransform;
                rt.anchoredPosition -= new Vector2(0f, spinSpeed * Time.deltaTime);

                if (rt.anchoredPosition.y < bottomLimit)
                {
                    rt.anchoredPosition += new Vector2(0f, symbolSpacing * slotImages.Count);
                    SymbolData nextSym = GetRandomSymbol();
                    currentSymbols[i] = nextSym;
                    slotImages[i].sprite = nextSym.icon;
                }
            }
            yield return null;
        }

        // Snap cleanly into final 5-row alignment with targetCenterSymbol in the middle (index 2)
        float[] snapY = { 300f, 150f, 0f, -150f, -300f };
        for (int i = 0; i < slotImages.Count; i++)
        {
            slotImages[i].rectTransform.anchoredPosition = new Vector2(0f, snapY[i]);
            SymbolData sym = (i == 2 && targetCenterSymbol != null) ? targetCenterSymbol : GetRandomSymbol();
            currentSymbols[i] = sym;
            slotImages[i].sprite = sym.icon;
        }
    }

    private SymbolData GetRandomSymbol()
    {
        if (symbolPool == null || symbolPool.Count == 0) return null;
        int totalWeight = 0;
        foreach (var s in symbolPool) totalWeight += s.spawnWeight;

        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;
        foreach (var s in symbolPool)
        {
            cumulative += s.spawnWeight;
            if (roll < cumulative) return s;
        }
        return symbolPool[0];
    }
}