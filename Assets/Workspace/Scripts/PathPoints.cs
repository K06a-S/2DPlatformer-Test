using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PathPoints : MonoBehaviour, IReadOnlyList<Vector2>
{
    [SerializeField] private List<Vector2> _points = new();

    public bool HasEnoughPoints => _points != null && _points.Count > 1;
    public Vector2 this[int index] => _points[index];
    public int Count => _points.Count;


    [ContextMenu("SnapToSurface")]
    public void SnapToSurface()
    {
        Vector2 up = Vector2.up;
        for (int i = 0; i < _points.Count; i++)
        {
            var hit = Physics2D.Raycast(_points[i] + up, Vector2.down);
            if (hit)
            {
                _points[i] = hit.point;
            }
        }
    }

    public IEnumerator<Vector2> GetEnumerator()
    {
        return _points.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return _points.GetEnumerator();
    }
}
