
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FenceReplacer : EditorWindow
{
    private GameObject oldFence;
    private GameObject newFence;

    [MenuItem("Tools/Fence Replacer")]
    public static void ShowWindow()
    {
        GetWindow<FenceReplacer>("Fence Replacer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Replace Fence Prefabs", EditorStyles.boldLabel);

        oldFence = (GameObject)EditorGUILayout.ObjectField(
            "Old Fence (Scene Object)",
            oldFence,
            typeof(GameObject),
            true
        );

        newFence = (GameObject)EditorGUILayout.ObjectField(
            "New Fence (Prefab Asset)",
            newFence,
            typeof(GameObject),
            false
        );

        EditorGUILayout.Space();

        if (GUILayout.Button("Replace All Fences"))
        {
            ReplaceFences();
        }
    }

    private void ReplaceFences()
    {
        if (oldFence == null || newFence == null)
        {
            Debug.LogError("Assign both the old fence and new fence!");
            return;
        }

        if (!oldFence.scene.IsValid())
        {
            Debug.LogError("Old Fence must be a scene object.");
            return;
        }

        if (!PrefabUtility.IsPartOfPrefabAsset(newFence))
        {
            Debug.LogError("New Fence must be a prefab asset.");
            return;
        }

        Scene scene = oldFence.scene;

        GameObject oldSource =
            PrefabUtility.GetCorrespondingObjectFromSource(oldFence);

        if (oldSource == null)
        {
            Debug.LogError("Old Fence is not a prefab instance.");
            return;
        }

        // Collect matching prefab instances.
        var fences = new System.Collections.Generic.List<GameObject>();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObject obj = t.gameObject;

                if (!PrefabUtility.IsAnyPrefabInstanceRoot(obj))
                    continue;

                GameObject source =
                    PrefabUtility.GetCorrespondingObjectFromSource(obj);

                if (source == oldSource)
                    fences.Add(obj);
            }
        }

        if (fences.Count == 0)
        {
            Debug.LogWarning("No matching fence instances found.");
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Replace Fences",
            $"Replace {fences.Count} fence instances?",
            "Replace",
            "Cancel"
        );

        if (!confirmed)
            return;

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Replace Fence Prefabs");

        int replaced = 0;

        foreach (GameObject oldObj in fences)
        {
            Transform oldTransform = oldObj.transform;

            Transform parent = oldTransform.parent;
            int siblingIndex = oldTransform.GetSiblingIndex();

            Vector3 position = oldTransform.localPosition;
            Quaternion rotation = oldTransform.localRotation;
            Vector3 scale = oldTransform.localScale;

            bool active = oldObj.activeSelf;
            string objectName = oldObj.name;

            GameObject replacement =
                (GameObject)PrefabUtility.InstantiatePrefab(newFence, scene);

            Undo.RegisterCreatedObjectUndo(replacement, "Create Fence");

            Transform newTransform = replacement.transform;

            newTransform.SetParent(parent, false);

            newTransform.localPosition = position;
            newTransform.localRotation = rotation;
            newTransform.localScale = scale;

            newTransform.SetSiblingIndex(siblingIndex);

            replacement.name = objectName;
            replacement.SetActive(active);

            Undo.DestroyObjectImmediate(oldObj);

            replaced++;
        }

        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log($"Successfully replaced {replaced} fences!");
    }
}
