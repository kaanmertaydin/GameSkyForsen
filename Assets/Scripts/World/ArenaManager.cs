using System.Collections.Generic;
using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    public static ArenaManager Instance;

    [SerializeField] private GameObject player;
    [SerializeField] public VictoryScreen victoryScreen;
    [SerializeField] private GameObject earthSpirit;
    [SerializeField] private GameObject stoneSpirit;
    [SerializeField] private GameObject skySpirit;
    [SerializeField] private GameObject fireSpirit;

    private List<GameObject> enemies = new List<GameObject>();
    private bool isActive = false;
    public static bool isFinished = false;
    private int remainingEnemies = 8;

    private void Awake()
    {
        Instance = this;
    }


    public void StartArena()
    {
        if(isActive) return;

        player.transform.position = new Vector3(129.423f, -19.943f, 0f);

        isActive = true;
        isFinished = false;
        remainingEnemies = 8;
        AudioManager.Instance.PlayArenaBGM();

        GameObject earthSpirit1 = Instantiate(earthSpirit,new Vector3(124.87f, -13.16f, 0f), Quaternion.identity);
        GameObject earthSpirit2 = Instantiate(earthSpirit,new Vector3(134f, -13.16f, 0f), Quaternion.identity);

        GameObject stoneSpirit1 = Instantiate(stoneSpirit,new Vector3(128.332f, -11.552f, 0f), Quaternion.identity);
        GameObject stoneSpirit2 = Instantiate(stoneSpirit,new Vector3(130.5f, -11.552f, 0f), Quaternion.identity);

        GameObject skySpirit1 = Instantiate(skySpirit,new Vector3(124.83f, -7.13f, 0f), Quaternion.identity);
        GameObject skySpirit2 = Instantiate(skySpirit,new Vector3(134.15f, -7.13f, 0f), Quaternion.identity);

        GameObject fireSpirit1 = Instantiate(fireSpirit,new Vector3(127.38f, -3.22f, 0f), Quaternion.identity);
        GameObject fireSpirit2 = Instantiate(fireSpirit,new Vector3(131.26f, -3.22f, 0f), Quaternion.identity);

        enemies.Add(earthSpirit1);
        enemies.Add(earthSpirit2);
        enemies.Add(stoneSpirit1);
        enemies.Add(stoneSpirit2);
        enemies.Add(skySpirit1);
        enemies.Add(skySpirit2);
        enemies.Add(fireSpirit1);
        enemies.Add(fireSpirit2);

        foreach(var enemyObject in enemies)
        {
            Enemy enemyScript = enemyObject.GetComponent<Enemy>();
            if(enemyScript == null) continue;
            enemyScript.OnDeath += OnEnemyDied;
        }
    }
    public void OnEnemyDied()
    {
        remainingEnemies--;
        if(remainingEnemies == 0)
            {
                Victory();
            }
    }
    public void Victory()
    {
        isFinished = true;
        isActive = false;
        victoryScreen.Victory();
    }
}
