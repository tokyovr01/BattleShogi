using UnityEngine;
using System.Collections.Generic;

namespace BattleShogi.Game
{
    public class ShogiBoardView : MonoBehaviour
    {
        [SerializeField] private GameObject highlightPrefab;
        private List<GameObject> activeHighlights = new List<GameObject>();

        public void ShowHighlights(List<Vector2Int> moves)
        {
            ClearHighlights();
            foreach (var move in moves)
            {
                if (highlightPrefab == null) break;
                // Board coordinate is centered around 4,4 as 0,0 locally
                Vector3 pos = new Vector3(move.x - 4f, 0.01f, move.y - 4f);
                var go = Instantiate(highlightPrefab, pos, Quaternion.Euler(90, 0, 0), transform);
                activeHighlights.Add(go);
            }
        }

        public void ClearHighlights()
        {
            foreach (var hl in activeHighlights)
            {
                Destroy(hl);
            }
            activeHighlights.Clear();
        }

        public Vector2Int GetBoardPosFromWorld(Vector3 worldPos)
        {
            int x = Mathf.RoundToInt(worldPos.x + 4f);
            int y = Mathf.RoundToInt(worldPos.z + 4f);
            return new Vector2Int(x, y);
        }
    }
}
