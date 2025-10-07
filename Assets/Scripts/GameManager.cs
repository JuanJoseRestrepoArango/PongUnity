using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int PlayerGoals = 0;
    public int EnemyGoals = 0;
    public GameObject Coroutine;
    private Coroutine text;
    public GameObject coroutineEnemy;
    private coroutineEnemy points;


    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else { 
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        text = FindAnyObjectByType<Coroutine>();
        points = FindAnyObjectByType<coroutineEnemy>();

    }

    // Update is called once per frame
    public void IncreasePlayerPoints() {
        PlayerGoals += 1;
    }

    public void IncreaseEnemyPoints()
    {
        EnemyGoals += 1;
    }



}
