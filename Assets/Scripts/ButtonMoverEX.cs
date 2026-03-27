using UnityEngine;

public class ButtonMoverEX : MonoBehaviour
{
    [SerializeField] private Canvas _parentCanvas;
    [SerializeField] private float _paddingClamp = 150f;
    private RectTransform _rectTransform;
    private float _widthLimit;
    private float _heightLimit;
    
    void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        _widthLimit = (_parentCanvas.GetComponent<RectTransform>().rect.width / 2) - _paddingClamp;
        _heightLimit = (_parentCanvas.GetComponent<RectTransform>().rect.height / 2) - _paddingClamp;

        Debug.Log($"rect width: {_widthLimit}   rect height: {_heightLimit}");
    }

    public void MoveButtonRandom()
    {
        float randomX = Random.Range(-_widthLimit, _widthLimit);
        float randomY = Random.Range(-_heightLimit, _heightLimit);

        _rectTransform.localPosition = new Vector3(randomX, randomY, 0);
    }
}
