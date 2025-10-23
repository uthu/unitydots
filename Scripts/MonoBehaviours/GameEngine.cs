using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

public class GameEngine : MonoBehaviour
{
    public const int UNITS_LAYER = 6;

    public static GameEngine Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }

    public Transform targetTransform;
}
