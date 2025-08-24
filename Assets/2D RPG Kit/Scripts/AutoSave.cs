using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

//Adds a BoxCollider2D component automatically to the game object
[RequireComponent(typeof(BoxCollider2D))]
public class AutoSave : MonoBehaviour
{
    public bool deactivateAfterSave;

    [FormerlySerializedAs("collider")]
    public BoxCollider2D saveCollider;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Force SAVING in slot 0
        Save.instance.currentSaveId = 0;
        Save.instance.SaveGame();

        if (deactivateAfterSave)
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 0, 120, .3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(new Vector3(saveCollider.offset.x, saveCollider.offset.y, -.7f), saveCollider.size);
    }
}