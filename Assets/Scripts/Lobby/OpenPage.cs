using UnityEngine;

public class OpenURL : MonoBehaviour
{
    public string url = "https://youtu.be/dQw4w9WgXcQ?si=xj5OODoHqpudOglR";

    public void Open()
    {
        Application.OpenURL(url);
    }
}