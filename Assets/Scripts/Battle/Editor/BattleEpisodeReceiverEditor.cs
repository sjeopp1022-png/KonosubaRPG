using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BattleEpisodeReceiver))]
public sealed class BattleEpisodeReceiverEditor : Editor
{
    private int introIndex;
    private SerializedObject linkedStory;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (serializedObject.FindProperty("battle").objectReferenceValue == null)
            EditorGUILayout.HelpBox("BattleManager를 연결하세요.", MessageType.Error);

        var configured = ((BattleEpisodeReceiver)target).EpisodePanels;
        if (configured == null || configured.Count == 0)
        {
            EditorGUILayout.HelpBox("Episode Panels에 에피소드를 추가하세요.", MessageType.Info);
            return;
        }

        var activeEpisodes = configured.Where(episode => episode != null && !episode.disabled).ToArray();
        foreach (var group in activeEpisodes.GroupBy(episode => episode.episodeId, StringComparer.Ordinal))
        {
            if (group.Count() > 1)
                EditorGUILayout.HelpBox($"'{group.Key}'의 활성 항목이 중복됩니다.", MessageType.Error);

            foreach (EpisodePanelData episode in group)
            {
                string issue = episode.GetSetupIssue();
                if (issue != null)
                    EditorGUILayout.HelpBox($"{episode.episodeId} · {issue}", MessageType.Error);
            }
        }

        SerializedProperty previewId = serializedObject.FindProperty("previewEpisodeId");
        if (serializedObject.FindProperty("enableEditorPreview").boolValue &&
            activeEpisodes.Count(episode => episode.episodeId == previewId.stringValue) != 1)
        {
            EditorGUILayout.HelpBox("Preview Episode Id에는 활성 항목 한 개의 ID를 입력하세요.", MessageType.Warning);
        }

        DrawLinkedIntro(configured.Where(episode => episode != null && episode.story != null).ToArray());
    }

    private void DrawLinkedIntro(EpisodePanelData[] episodes)
    {
        if (episodes.Length == 0)
            return;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("연결된 전투 전 대사", EditorStyles.boldLabel);
        introIndex = EditorGUILayout.Popup("에피소드", Mathf.Clamp(introIndex, 0, episodes.Length - 1),
            episodes.Select(episode => episode.disabled ? episode.episodeId + " (비활성)" : episode.episodeId).ToArray());

        StorySystem story = episodes[introIndex].story;
        if (linkedStory == null || linkedStory.targetObject != story)
            linkedStory = new SerializedObject(story);

        linkedStory.Update();
        EditorGUILayout.PropertyField(linkedStory.FindProperty("storyDialogueBox"), true);
        EditorGUILayout.PropertyField(linkedStory.FindProperty("storyLines"), true);
        linkedStory.ApplyModifiedProperties();
    }
}
