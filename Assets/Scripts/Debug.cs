using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ClickDebugger : MonoBehaviour
{
    void Update()
    {
        if (!Input.GetMouseButtonDown(0) || EventSystem.current == null) return;

        var pointer = new PointerEventData(EventSystem.current) { position = Input.mousePosition };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        if (results.Count == 0)
        {
            Debug.Log("Click hit NOTHING");
            return;
        }

        string log = "Click hit (top first):\n";
        foreach (var r in results)
            log += $"  {GetPath(r.gameObject.transform)}  [canvas: {r.module.name}, sortOrder: {r.sortingOrder}]\n";
        Debug.Log(log);
    }

    string GetPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null) { t = t.parent; path = t.parent != null ? t.name + "/" + path : path; }
        return path;
    }
}