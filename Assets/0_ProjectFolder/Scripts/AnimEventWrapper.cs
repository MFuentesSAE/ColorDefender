using UnityEngine;
using UnityEngine.Events;   

public class AnimEventWrapper : MonoBehaviour
{
    public UnityEvent[] animEventList;

    public void InvokeEvent(int eventIndex)
    {
        int index = Mathf.Clamp(eventIndex, 0, animEventList.Length-1);
        animEventList[index].Invoke();
    }
}
