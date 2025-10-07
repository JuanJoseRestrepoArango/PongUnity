using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coroutineEnemy : MonoBehaviour
{
    public TMPro.TMP_Text points;
    // Start is called before the first frame update
    void Start()
    {
        points = GetComponent<TMPro.TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        points.text = "Enemy: " + GameManager.instance.EnemyGoals;
    }
}

