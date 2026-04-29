using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    [SerializeField] protected int value = 1;

    public int Value => value;

    public abstract void Collect();
}