using UnityEngine;

public class FriendsMenuUI : MonoBehaviour
{
    public GameObject friendsPanel;

    public void OpenFriends()
    {
        friendsPanel.SetActive(true);
    }

    public void CloseFriends()
    {
        friendsPanel.SetActive(false);
    }
}
