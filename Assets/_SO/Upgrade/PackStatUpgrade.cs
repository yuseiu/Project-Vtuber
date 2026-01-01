using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PackStatUpgrade", menuName = "Upgrade/PackStatUpgrade")]
public class PackStatUpgrade : ScriptableObject
{
    public List<StatsUpgradeSO> packUpgrade;
}
