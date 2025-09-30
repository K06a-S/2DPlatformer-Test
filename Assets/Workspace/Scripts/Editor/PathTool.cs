using UnityEngine;
using UnityEditor.EditorTools;
using UnityEditor;

[EditorTool("Path Tool", typeof(PathPoints))]
public class PathTool : EditorTool
{
    private SerializedProperty _pointsList;

    private static GUIContent _iconContent;
    private static GUIContent _toggleContent;
    private static GUIStyle _labelStyle;
    private static bool _doSurfaceSnap = true;

    public override GUIContent toolbarIcon => _iconContent;

    void OnEnable()
    {
        _pointsList = new SerializedObject(target).FindProperty("_points");

        _iconContent ??= new GUIContent("Path Tool");
        _toggleContent ??= new GUIContent("", "Snap to Surface");

        if (_labelStyle == null)
        {
            _labelStyle = new GUIStyle();
            _labelStyle.normal.textColor = Color.white;
            _labelStyle.normal.background = new Texture2D(1, 1);
            _labelStyle.padding = new RectOffset(4, 4, 2, 2);
            _labelStyle.alignment = TextAnchor.MiddleCenter;
        }
    }

    private void OnDisable()
    {
        _pointsList.serializedObject.Dispose();
        _pointsList = null;
    }

    public override void OnToolGUI(EditorWindow window)
    {
        var path = target as PathPoints;
        if (path == null) return;

        _pointsList.serializedObject.UpdateIfRequiredOrScript();
        //Undo.RecordObject(path, "Path points edit");

        Handles.BeginGUI();
        GUILayout.BeginArea(new Rect(10, 10, 20, 20));
        {
            bool newToggleValue = GUILayout.Toggle(_doSurfaceSnap, new GUIContent("", "Snap to Surface"));

            if (newToggleValue != _doSurfaceSnap)
            {
                _doSurfaceSnap = newToggleValue;
            }
        }
        GUILayout.EndArea();
        Handles.EndGUI();

        int pointsCount = path.Count;
        if (pointsCount == 0) return;

        // Median Center
        if (pointsCount > 1)
        {
            var p0 = path[0];
            Vector2 min = p0;
            Vector2 max = p0;

            for (var i = 1; i < pointsCount; i++)
            {
                var p = path[i];
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }

            Vector2 medianCenter = (min + max) / 2;

            EditorGUI.BeginChangeCheck();
            Vector2 newPosition = Handles.DoPositionHandle(medianCenter, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Vector2 shift = newPosition - medianCenter;

                for (var i = 0; i < pointsCount; i++)
                {
                    var p = path[i];
                    p += shift;
                    TrySurfaceSnap(ref p);
                    _pointsList.GetArrayElementAtIndex(i).vector2Value = p;
                }
            }
        }

        Handles.color = new Color(1f, 0.5f, 0f);

        for (var i = 0; i < pointsCount; i++)
        {
            var p = path[i];

            var radius = HandleUtility.GetHandleSize(p) * 0.2f;
            Handles.DrawSolidDisc(p, Vector3.forward, radius);

            int nextIndex = i + 1;
            if (nextIndex >= pointsCount) nextIndex = 0;
            Handles.DrawLine(p, path[nextIndex]);

            EditorGUI.BeginChangeCheck();
            Vector2 newPosition = Handles.DoPositionHandle(p, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                TrySurfaceSnap(ref newPosition);
                _pointsList.GetArrayElementAtIndex(i).vector2Value = newPosition;
            }

            GUI.backgroundColor = new Color(0, 0, 0, 0.5f);
            var labelPosition = new Vector3(p.x, p.y + radius * 2, 0f);
            Handles.Label(labelPosition, i.ToString(), _labelStyle);
        }

        _pointsList.serializedObject.ApplyModifiedProperties();
    }

    private bool TrySurfaceSnap(ref Vector2 p)
    {
        if (_doSurfaceSnap)
        {
            var hit = Physics2D.Raycast(p + Vector2.up, Vector2.down);
            if (hit)
            {
                p = hit.point;
                return true;
            }
        }
        return false;
    }
}
