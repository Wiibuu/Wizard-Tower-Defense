using Unity.VisualScripting;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;

    public int stones = 0;
    public int wood = 0;
    public int monsterMats = 0;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddMonsterMats(int[] amount)
    {
        monsterMats += Random.Range(amount[0], amount[1]);
    }

    

}
