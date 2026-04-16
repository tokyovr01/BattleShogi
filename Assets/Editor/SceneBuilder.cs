using UnityEngine;
using UnityEditor;
using BattleShogi.Core;
using BattleShogi.Game;
using TMPro;

public static class SceneBuilder
{
    [MenuItem("Tools/Build Shogi Scene")]
    public static void Build()
    {
        // 1. Create Board View Object
        var boardGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        boardGo.name = "BoardView";
        boardGo.transform.position = new Vector3(0, -0.5f, 0);
        boardGo.transform.localScale = new Vector3(9, 1, 9);
        var boardMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BoardMat.mat");
        if (boardMat != null) boardGo.GetComponent<Renderer>().sharedMaterial = boardMat;

        var boardView = boardGo.AddComponent<ShogiBoardView>();

        // 2. Create Highlight Prefab
        var hlGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        hlGo.name = "HighlightPrefab";
        var hlMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/HighlightMat.mat");
        if (hlMat != null) hlGo.GetComponent<Renderer>().sharedMaterial = hlMat;
        // make it transparent
        // var col = hlGo.AddComponent<BoxCollider>(); // No collider needed for highlight
        Object.DestroyImmediate(hlGo.GetComponent<Collider>());
        
        var serializedBoard = new SerializedObject(boardView);
        serializedBoard.FindProperty("highlightPrefab").objectReferenceValue = hlGo;
        serializedBoard.ApplyModifiedProperties();

        // Save Highlight Prefab
        var hlPrefab = PrefabUtility.SaveAsPrefabAsset(hlGo, "Assets/Resources/HighlightPrefab.prefab");
        Object.DestroyImmediate(hlGo); // Destroy instance
        
        // re-assign the saved prefab reference to the board
        serializedBoard.Update();
        serializedBoard.FindProperty("highlightPrefab").objectReferenceValue = hlPrefab;
        serializedBoard.ApplyModifiedProperties();

        // 3. Create Piece Prefab
        var pieceGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pieceGo.name = "ShogiPiece_Prefab";
        pieceGo.transform.localScale = new Vector3(0.8f, 0.2f, 0.9f);
        var pieceMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/PieceMat.mat");
        if (pieceMat != null) pieceGo.GetComponent<Renderer>().sharedMaterial = pieceMat;
        
        var pieceView = pieceGo.AddComponent<ShogiPieceView>();

        // Add TextMeshPro
        var tmproGo = new GameObject("Text");
        tmproGo.transform.SetParent(pieceGo.transform);
        tmproGo.transform.localPosition = new Vector3(0, 0.51f, 0);
        tmproGo.transform.localRotation = Quaternion.Euler(90, 0, 0);
        tmproGo.transform.localScale = new Vector3(1f/0.8f, 1f/0.2f, 1f/0.9f) * 0.15f; // Counter scale and size
        var text = tmproGo.AddComponent<TextMeshPro>();
        text.text = "歩";
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.black;
        text.fontSize = 24;

        // Add piece highlight quad
        var plGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        plGo.name = "SelectionHighlight";
        plGo.transform.SetParent(pieceGo.transform);
        plGo.transform.localPosition = new Vector3(0, -0.51f, 0);
        plGo.transform.localRotation = Quaternion.Euler(90, 0, 0);
        plGo.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
        if (hlMat != null) plGo.GetComponent<Renderer>().sharedMaterial = hlMat;
        Object.DestroyImmediate(plGo.GetComponent<Collider>());
        plGo.SetActive(false);

        var serializedPiece = new SerializedObject(pieceView);
        serializedPiece.FindProperty("kanjiText").objectReferenceValue = text;
        serializedPiece.FindProperty("highlightQuad").objectReferenceValue = plGo.transform;
        serializedPiece.ApplyModifiedProperties();

        var pPrefab = PrefabUtility.SaveAsPrefabAsset(pieceGo, "Assets/Resources/ShogiPiecePrefab.prefab");
        Object.DestroyImmediate(pieceGo);

        // 4. Create GameManager
        var gmGo = new GameObject("ShogiGameManager");
        var gm = gmGo.AddComponent<ShogiGameManager>();
        
        var serializedGM = new SerializedObject(gm);
        serializedGM.FindProperty("boardView").objectReferenceValue = boardView;
        serializedGM.FindProperty("piecePrefab").objectReferenceValue = pPrefab;
        serializedGM.ApplyModifiedProperties();

        // 5. Setup Camera
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 10, -5);
            cam.transform.rotation = Quaternion.Euler(60, 0, 0);
        }

        // Add a directional light if missing
        if (Object.FindAnyObjectByType<Light>() == null)
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        
        Debug.Log("Scene built successfully.");
    }
}
