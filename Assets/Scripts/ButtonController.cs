using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonState
    {
        Idle,
        Held,
    }

    public float holdThreshold = 0.4f;
    public float doubleClickDelay = 0.25f;

    private ButtonState state;
    private int clickCount;
    private CancellationTokenSource tokenSource;

    public void OnPointerDown(PointerEventData data)
    {
        state = ButtonState.Idle;
        tokenSource = new CancellationTokenSource();
        WaitForHold(tokenSource.Token);
    }

    public void OnPointerUp(PointerEventData data)
    {
        tokenSource.Cancel();
        if (state == ButtonState.Held)
        {
            Debug.Log("Release Button");
            return;
        }

        clickCount++;

        //Avoid calling several times within the delay
        if (clickCount == 1)
        {
            tokenSource = new CancellationTokenSource();
            WaitForDoubleClick(tokenSource.Token);
        }
    }

    async void WaitForHold(CancellationToken token)
    {
        //Convert to seconds
        await Task.Delay((int)(holdThreshold * 1000));
        if (token.IsCancellationRequested)
        {
            return;
        }
        state = ButtonState.Held;
        Debug.Log("Button Held");
    }

    async void WaitForDoubleClick(CancellationToken token)
    {
        await Task.Delay((int)(doubleClickDelay * 1000));
        if (token.IsCancellationRequested)
        {
            return;
        }
        //Double click check
        if (clickCount >= 2)
        {
            Debug.Log("Doble click");
        }
        else
        {
            Debug.Log("One click");
        }
        clickCount = 0;
    }

    private void OnDestroy()
    {
        tokenSource.Cancel();
    }
}