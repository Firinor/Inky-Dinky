using FirAnimations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorBar : MonoBehaviour
{
    public int Count;
    public Image Image;
    public TextMeshProUGUI Text;
    public Button Button;
    public FirRotationAnimation ErrorAnimation;
    public FirPositionAnimation PositionAnimation;
    public FirZoomAnimation ZoomAnimation;
    public static WorkerManager WorkerManager;

    public bool InAnimation;
    
    public void Instantiate()
    {
        Button.onClick.AddListener(TryWork);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void TryWork()
    {
        if (transform.GetSiblingIndex() > 1)
        {
            SoundManager.Instance.PlayBarError();      
            ErrorAnimation.Play();
        }
        else if (transform.GetSiblingIndex() == 1)
        {
            Transform firsChild = transform.parent.GetChild(0);
            bool isFirstEmpty = firsChild.name.Contains("ZoomPlugin");
            //Debug.Log("isFirstEmpty" + isFirstEmpty);
            if (isFirstEmpty)
            {
                DestroyImmediate(firsChild.gameObject);
                TryAdd();
            }
            else
            {
                SoundManager.Instance.PlayBarError();      
                ErrorAnimation.Play();
            }
        }
        else
        {
            TryAdd();
        }
    }

    private void TryAdd()
    {
        bool isAdded = WorkerManager.TryAddColorBar(this);
        if (isAdded)
        {
            SoundManager.Instance.PlayBarPick();   
            Button.onClick.RemoveAllListeners();
        }
        else
        {
            SoundManager.Instance.PlayBarError();   
            ErrorAnimation.Play();
        }
    }

    private void OnDestroy()
    {
        Button.onClick.RemoveAllListeners();
    }
}
