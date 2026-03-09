using TMPro;
using UnityEngine;

public class ChattingInfoPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _userCountText;

    private void Start()
    {
        ChatManager.OnUserCountUpdated += OnUserCountUpdated;
    }

    private void OnUserCountUpdated(int userCount)
    {
        _userCountText.text = userCount.ToString();
    }
}
