using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutElement))]
[ExecuteInEditMode]
public class MessageLimit : MonoBehaviour
{
    [Header("최대 가로 길이 설정")]
    public float maxWidth = 450f; // 원하는 최대 가로 길이로 수정 가능

    private LayoutElement layoutElement;
    private TextMeshProUGUI textComponent;

    void Update()
    {
        if (layoutElement == null) layoutElement = GetComponent<LayoutElement>();
        if (textComponent == null) textComponent = GetComponent<TextMeshProUGUI>();

        // 텍스트가 한 줄일 때의 길이를 계산해서, 최대 길이를 넘으면 Layout Element를 통해 강제로 크기를 고정합니다.
        if (textComponent.preferredWidth > maxWidth)
        {
            layoutElement.preferredWidth = maxWidth;
        }
        else
        {
            layoutElement.preferredWidth = -1; // 제한 해제 (짧은 글씨는 딱 맞게)
        }
    }
}