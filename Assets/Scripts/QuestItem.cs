using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class QuestItem : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI QuestName;
	[SerializeField] private Button Button;

	private Quest _quest;
	public Quest Quest => _quest;

	public void SetQuest(Quest quest)
	{
		_quest = quest;
		QuestName.text = _quest.QuestName;
	}

	public void Select()
	{
		QuestUIManager.Instance.SelectQuest(this);
	}

	public void SelectButton()
	{
		Button.Select();
	}
}