using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class QuestUIManager : MonoBehaviour
{
	public static QuestUIManager Instance;

	[SerializeField] private TextMeshProUGUI QuestName;
	[SerializeField] private TextMeshProUGUI QuestDescription;
	[SerializeField] private TextMeshProUGUI QuestObjectives;

	[SerializeField] private Transform QuestItemsParent;
	[SerializeField] private QuestItem QuestItemPrefab;
	[SerializeField] private List<QuestItem> QuestItems;
	private QuestItem _questItem;

	private void Awake()
	{
		Instance = this;
	}

	public void SetQuests(QuestCollection collection)
	{
		int toAdd = collection.Quests.Length - QuestItems.Count;

		if (toAdd > 0)
		{
			for (var i = 0; i < toAdd; i++)
			{
				QuestItems.Add(Instantiate(QuestItemPrefab, QuestItemsParent));
			}
		}
		
		for (var i = 0; i < QuestItems.Count; i++)
		{
			if (i >= collection.Quests.Length)
			{
				QuestItems[i].gameObject.SetActive(false);
			}
			else
			{
				QuestItems[i].gameObject.SetActive(true);

				QuestItems[i].SetQuest(collection.Quests[i]);
			}
		}
		SelectQuest(QuestItems[0]);
		QuestItems[0].SelectButton();
	}

	public void SelectQuest(QuestItem questItem)
	{
		_questItem = questItem;
		
		QuestName.text = _questItem.Quest.QuestName;
		QuestDescription.text = _questItem.Quest.QuestDescription;
		QuestObjectives.text = string.Join("\n", _questItem.Quest.QuestObjectives);
	}
}