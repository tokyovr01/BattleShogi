using UnityEngine;
using UnityEditor;
using Cysharp.Threading.Tasks;
using GoogleApis;
using GoogleApis.GenerativeLanguage;
using System;

public class GeminiChatTestWindow : EditorWindow
{
    private string prompt = "こんにちは！Geminiのテストです。";
    private string responseText = "";
    private bool isGenerating = false;
    private Vector2 scrollPos;

    private GenerativeAIClient client;
    private GenerativeModel model;

    [MenuItem("Window/Gemini Chat Test")]
    public static void ShowWindow()
    {
        GetWindow<GeminiChatTestWindow>("Gemini Chat Test");
    }

    private void OnEnable()
    {
        try
        {
            // .envファイルのGOOGLE_API_KEYを読み込んで初期化します
            var settings = GoogleApiSettings.Get();
            client = new GenerativeAIClient(settings);
            model = client.GetModel("models/gemini-3-flash-preview"); 
        }
        catch (Exception e)
        {
            responseText = $"エラー: 初期化に失敗しました。{e.Message}\n.envファイルに GOOGLE_API_KEY が正しく設定されているか確認してください。";
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Gemini チャットテスト", EditorStyles.boldLabel);

        EditorGUILayout.LabelField("メッセージを入力:");
        prompt = EditorGUILayout.TextArea(prompt, GUILayout.Height(60));

        GUI.enabled = !isGenerating && model != null;
        if (GUILayout.Button("送信", GUILayout.Height(30)))
        {
            SendChatAsync(prompt).Forget();
        }
        GUI.enabled = true;

        EditorGUILayout.Space();
        GUILayout.Label("Geminiからの返答:", EditorStyles.boldLabel);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        EditorGUILayout.SelectableLabel(responseText, EditorStyles.wordWrappedLabel, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
    }

    private async UniTaskVoid SendChatAsync(string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        isGenerating = true;
        responseText = "生成中...";
        Repaint();

        try
        {
            // プロンプトをリクエストデータとして作成
            var request = new GenerateContentRequest
            {
                Contents = new[]
                {
                    new Content(Role.user, new Part { Text = text })
                }
            };

            // APIの呼び出し
            var res = await model.GenerateContentAsync(request, System.Threading.CancellationToken.None);

            // レスポンスからテキストを抽出して表示
            var firstCandidate = res.Candidates?.Length > 0 ? res.Candidates[0] : null;
            var parts = firstCandidate?.Content?.Parts;
            
            if (parts != null && parts.Count > 0)
            {
                responseText = parts[0].Text;
            }
            else
            {
                responseText = "返答テキストが存在しませんでした。";
            }
        }
        catch (Exception e)
        {
            responseText = $"通信エラー: {e.Message}";
        }
        finally
        {
            isGenerating = false;
            Repaint();
        }
    }
}
