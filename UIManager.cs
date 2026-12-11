using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI stoneText;
    public TextMeshProUGUI woodText;
    public TextMeshProUGUI monsterMatsText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        coinText.SetText(PlayerStats.Instance.gold.ToString());
        stoneText.SetText(ResourceManager.Instance.stones.ToString());
        woodText.SetText(ResourceManager.Instance.wood.ToString());
        monsterMatsText.SetText(ResourceManager.Instance.monsterMats.ToString());
    }
}
