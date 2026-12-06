using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TerrainObjectConverter : EditorWindow
{
    private Terrain terrain;
    private bool[] selectedTypes;

    [MenuItem("Tools/Terrain Object Converter")]
    public static void OpenWindow()
    {
        GetWindow<TerrainObjectConverter>(
            "Terrain Object Converter"
        );
    }

    private void OnGUI()
    {
        GUILayout.Label(
            "Terrain Object Converter",
            EditorStyles.boldLabel
        );

        terrain = (Terrain)EditorGUILayout.ObjectField(
            "Terrain",
            terrain,
            typeof(Terrain),
            true
        );

        if (terrain == null || terrain.terrainData == null)
        {
            EditorGUILayout.HelpBox(
                "Select your Terrain object.",
                MessageType.Info
            );
            return;
        }

        TerrainData data = terrain.terrainData;
        TreePrototype[] prototypes = data.treePrototypes;

        if (selectedTypes == null ||
            selectedTypes.Length != prototypes.Length)
        {
            selectedTypes = new bool[prototypes.Length];
        }

        GUILayout.Space(10);
        GUILayout.Label(
            "Select Objects to Convert",
            EditorStyles.boldLabel
        );

        int[] counts = new int[prototypes.Length];

        foreach (TreeInstance tree in data.treeInstances)
        {
            if (tree.prototypeIndex >= 0 &&
                tree.prototypeIndex < counts.Length)
            {
                counts[tree.prototypeIndex]++;
            }
        }

        for (int i = 0; i < prototypes.Length; i++)
        {
            GameObject prefab = prototypes[i].prefab;

            string name = prefab != null
                ? prefab.name
                : "Missing Prefab";

            selectedTypes[i] = EditorGUILayout.ToggleLeft(
                name + " (" + counts[i] + " placed)",
                selectedTypes[i]
            );
        }

        GUILayout.Space(15);

        if (GUILayout.Button("Convert Selected Objects"))
        {
            ConvertObjects(data, prototypes);
        }
    }

    private void ConvertObjects(
        TerrainData data,
        TreePrototype[] prototypes)
    {
        List<TreeInstance> remaining =
            new List<TreeInstance>();

        List<TreeInstance> toConvert =
            new List<TreeInstance>();

        foreach (TreeInstance tree in data.treeInstances)
        {
            int index = tree.prototypeIndex;

            if (index >= 0 &&
                index < selectedTypes.Length &&
                selectedTypes[index] &&
                prototypes[index].prefab != null)
            {
                toConvert.Add(tree);
            }
            else
            {
                remaining.Add(tree);
            }
        }

        if (toConvert.Count == 0)
        {
            Debug.Log("No objects selected for conversion.");
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Convert Terrain Objects",
            "Convert " + toConvert.Count +
            " painted objects into GameObjects?\n\n" +
            "The converted instances will be removed " +
            "from the Terrain tree system.",
            "Convert",
            "Cancel"
        );

        if (!confirmed)
            return;

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Convert Terrain Objects");

        GameObject parent = new GameObject(
            "Converted Terrain Objects"
        );

        Undo.RegisterCreatedObjectUndo(
            parent,
            "Create Converted Objects Container"
        );

        parent.transform.SetParent(
            terrain.transform,
            true
        );

        foreach (TreeInstance tree in toConvert)
        {
            GameObject prefab =
                prototypes[tree.prototypeIndex].prefab;

            GameObject obj = PrefabUtility.InstantiatePrefab(
                prefab,
                terrain.gameObject.scene
            ) as GameObject;

            if (obj == null)
                continue;

            Undo.RegisterCreatedObjectUndo(
                obj,
                "Convert Terrain Object"
            );

            obj.transform.SetParent(
                parent.transform,
                true
            );

            // Convert normalized terrain coordinates
            // into world coordinates.
            Vector3 localPosition = Vector3.Scale(
                tree.position,
                data.size
            );

            obj.transform.position =
                terrain.transform.TransformPoint(localPosition);

            // Terrain stores tree rotation in radians.
            obj.transform.rotation =
                terrain.transform.rotation *
                Quaternion.Euler(
                    0f,
                    tree.rotation * Mathf.Rad2Deg,
                    0f
                );

            // Preserve the prefab's original scale.
            Vector3 originalScale =
                prefab.transform.localScale;

            obj.transform.localScale = new Vector3(
                originalScale.x * tree.widthScale,
                originalScale.y * tree.heightScale,
                originalScale.z * tree.widthScale
            );
        }

        // Remove converted instances from Terrain.
        Undo.RecordObject(
            data,
            "Remove Converted Terrain Instances"
        );

        data.treeInstances = remaining.ToArray();

        terrain.Flush();

        EditorUtility.SetDirty(data);

        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log(
            "Converted " + toConvert.Count +
            " terrain objects into GameObjects."
        );
    }
}
