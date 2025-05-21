using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    public class AdvancedSelector : EditorWindow
    {
        GameObject parentObject;
    string includeKeywords;
    string excludeKeywords;
    bool onlyActive = true;
    bool recursiveSearch = true;
    int maxDepth = 1;

    [MenuItem("Tools/Advanced Selector")]
    public static void ShowWindow()
    {
        GetWindow<AdvancedSelector>("Advanced Selector");
    }

    void OnGUI()
    {
        GUILayout.Label("选择条件", EditorStyles.boldLabel);

        parentObject = (GameObject)EditorGUILayout.ObjectField("父对象", parentObject, typeof(GameObject), true);
        includeKeywords = EditorGUILayout.TextField("包含关键词", includeKeywords);
        excludeKeywords = EditorGUILayout.TextField("排除关键词", excludeKeywords);
        onlyActive = EditorGUILayout.Toggle("只选中激活对象", onlyActive);
        recursiveSearch = EditorGUILayout.Toggle("递归搜索子物体", recursiveSearch);
        maxDepth = EditorGUILayout.IntField("最大搜索层级", maxDepth);

        if (GUILayout.Button("选中符合条件的物体"))
        {
            SelectMatchingObjects();
        }
    }

    void SelectMatchingObjects()
    {
        List<GameObject> result = new List<GameObject>();
        string[] includes = includeKeywords.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
        string[] excludes = excludeKeywords.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);

        if (parentObject)
        {
            SearchChildren(parentObject.transform, includes, excludes, onlyActive, result, 0);
        }
        else
        {
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                SearchChildren(root.transform, includes, excludes, onlyActive, result, 0);
            }
        }

        Selection.objects = result.ConvertAll(go => (Object)go).ToArray();

        // if (Selection.activeObject != null)
        //     EditorGUIUtility.PingObject(Selection.activeObject);

        Debug.Log($"选中 {result.Count} 个物体。");
    }

    void SearchChildren(Transform t, string[] includes, string[] excludes, bool _onlyActive, List<GameObject> result, int depth)
    {
        if (depth > maxDepth) return;

        GameObject go = t.gameObject;
        string _name = go.name.ToLower();

        bool isActive = go.activeInHierarchy;
        if (_onlyActive && !isActive) return;

        bool matchesInclude = includes.Length == 0 || System.Array.Exists(includes, k => _name.Contains(k.Trim().ToLower()));
        bool matchesExclude = System.Array.Exists(excludes, k => _name.Contains(k.Trim().ToLower()));

        if (matchesInclude && !matchesExclude)
        {
            result.Add(go);
        }

        if (recursiveSearch)
        {
            foreach (Transform child in t)
            {
                SearchChildren(child, includes, excludes, _onlyActive, result, depth + 1);
            }
        }
    }
    }
}