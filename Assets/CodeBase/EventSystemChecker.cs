using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class EventSystemChecker : MonoBehaviour
{
    void Start()
    {
        var systems = FindObjectsOfType<EventSystem>(true); // true = искать и неактивные
        Debug.Log("Найдено EventSystem: " + systems.Length);
        foreach (var sys in systems)
        {
            string sceneName = sys.gameObject.scene.name;
            string path = GetPath(sys.transform);
            Debug.Log($"EventSystem: {sys.gameObject.name}, Scene: {sceneName}, Path: {path}", sys.gameObject);
        }
    }

    private string GetPath(Transform obj)
    {
        string path = obj.name;
        while (obj.parent != null)
        {
            obj = obj.parent;
            path = obj.name + "/" + path;
        }
        return path;
    }
}
