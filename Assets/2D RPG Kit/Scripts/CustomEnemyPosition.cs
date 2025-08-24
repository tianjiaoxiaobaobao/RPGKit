using UnityEngine;
using System.Collections.Generic;

public class CustomEnemyPosition : MonoBehaviour
{
    [System.Serializable]
    public class PositionSet
    {
        public Vector3[] positions;
    }

    [Tooltip("Provide positions for 1 to 6 enemies. Each array must have the matching number of positions.")]
    public PositionSet[] positionSets = new PositionSet[6];

    private void Start()
    {
        ApplyCustomPosition();
    }

    private void ApplyCustomPosition()
    {
        if (BattleManager.instance == null || BattleManager.instance.activeBattlers == null)
            return;

        // Get all enemies
        List<BattleCharacter> allEnemies = new List<BattleCharacter>();
        foreach (var battler in BattleManager.instance.activeBattlers)
        {
            if (!battler.character)
                allEnemies.Add(battler);
        }

        // Count total enemies and this enemy's index
        int enemyCount = allEnemies.Count;
        int enemyIndex = allEnemies.IndexOf(GetComponent<BattleCharacter>());

        if (enemyCount <= 0 || enemyCount > positionSets.Length)
            return;

        PositionSet chosenSet = positionSets[enemyCount - 1];

        if (enemyIndex < 0 || enemyIndex >= chosenSet.positions.Length)
            return;

        transform.parent.localPosition = chosenSet.positions[enemyIndex];
    }
}
