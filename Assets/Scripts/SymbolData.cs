using UnityEngine;

[CreateAssetMenu(fileName = "NewSymbol", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    public string symbolName;
    public Sprite icon;
    public int payoutMultiplier = 3;
    [Range(1, 100)]
    public int spawnWeight = 25;
}