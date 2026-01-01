using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PackSkillUpgrade", menuName = "Upgrade/PackSkillUpgrade")]
public class PackSkillUpgrade : ScriptableObject
{
    public List<SkillUpgradeSO> packUpgrade;
}
