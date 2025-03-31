using System;
using UnityEngine;
using UomaWeb;

public class GameMaster : MonoBehaviour{
    public static GameMaster instance;
    private void Awake()
    {
        if (instance == null) instance = this;
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(UomaController.Instance.GetVirtualCurrency(null));
        StartCoroutine(UomaController.Instance.GetCompleteLevel(null));
    }
}
