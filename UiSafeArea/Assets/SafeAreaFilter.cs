using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    [System.Serializable]
    public class SafeAreaEvent : UnityEvent<Rect> { }
    
    public SafeAreaEvent onSafeAreaChanged;
    
    private RectTransform _rectTransform;
    private Rect _lastSafeArea = new Rect(0, 0, 0, 0);
    private ScreenOrientation _lastOrientation = ScreenOrientation.AutoRotation;
    private Vector2Int _lastResolution = Vector2Int.zero;
    
    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }
    
    void Start()
    {
        ApplySafeArea();
    }
    
    void Update()
    {
        if (_lastSafeArea != Screen.safeArea 
            || _lastOrientation != Screen.orientation
            || _lastResolution.x != Screen.width 
            || _lastResolution.y != Screen.height)
        {
            ApplySafeArea();
        }
    }
    
    private void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;
        
        Debug.Log($"SafeArea: x={safeArea.x}, y={safeArea.y}, width={safeArea.width}, height={safeArea.height} " +
                  $"Screen: {Screen.width}x{Screen.height} Orientation: {Screen.orientation}");
        
        _lastSafeArea = safeArea;
        _lastOrientation = Screen.orientation;
        _lastResolution = new Vector2Int(Screen.width, Screen.height);
        
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        
        _rectTransform.anchorMin = anchorMin;
        _rectTransform.anchorMax = anchorMax;
        
        _rectTransform.offsetMin = Vector2.zero;
        _rectTransform.offsetMax = Vector2.zero;
        
        onSafeAreaChanged?.Invoke(safeArea);
    }
    
    public void Refresh()
    {
        ApplySafeArea();
    }
}