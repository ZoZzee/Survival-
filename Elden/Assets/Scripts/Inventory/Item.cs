using JetBrains.Annotations;
using System;
using UnityEngine;


[CreateAssetMenu (fileName = "ItemData", menuName = "ScriptableObjects/Item", order = 0)]

public class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public bool stackable = false;

    public GameObject prefab;

    public Weapon weapon;
    public Usable usable;
    public Tool tool;
    public Build build;
}
[Serializable]
public class Usable
{
    public bool isUsable;
    public float healthAmount;
    public float hungerAmount;
    public float energyAmount;
}
[Serializable]
public class Tool
{
    public bool isTool;
    public float effectiveness;
    public float durability;

    public enum ToolType
    {
        Axe,
        Pickaxe
    }
    public ToolType type;
}
[Serializable]
public class Weapon
{
    public enum WeaponType
    {
        TwoHandedSword,
        OneHandedSwords,
        TwoHandedAxes,
        Staves,
        Bows
    }
    public bool isWeapon;
    public int attack;
    public int intellect;
    public int criticalStrike;
    public int defence;
    public int hp;
    public float haste;

}
[Serializable]
public class Build
{
    public bool isBuild;
    public GameObject prefab;
}