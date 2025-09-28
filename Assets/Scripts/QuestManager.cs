using System;
using NaughtyAttributes;
using UnityEngine;
	public class QuestManager : MonoBehaviour
	{
		[SerializeField] private QuestCollection Quests;

		private void Start()
		{
			QuestUIManager.Instance.SetQuests(Quests);
		}

		[Button]
		private void CopyQuestsToClipboard()
		{
			string json = JsonUtility.ToJson(Quests);
			GUIUtility.systemCopyBuffer = json;
		}

		[Button]
		private void PasteQuestsFromClipboard()
		{
			string json = GUIUtility.systemCopyBuffer;
			JsonUtility.FromJsonOverwrite(json, Quests);
#if UNITY_EDITOR
			UnityEditor.EditorUtility.SetDirty(this);
			UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
		}
		
	}