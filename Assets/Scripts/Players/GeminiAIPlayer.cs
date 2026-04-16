using UnityEngine;
using BattleShogi.Core;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GoogleApis;
using GoogleApis.GenerativeLanguage;

namespace BattleShogi.Game
{
    [System.Serializable]
    public class GeminiMoveResponse
    {
        public bool isDrop;
        public int fromX; // 0 to 8
        public int fromY; // 0 to 8
        public int toX;   // 0 to 8
        public int toY;   // 0 to 8
        public int pieceType; // pieceType int if drop
        public bool promote;
    }

    public class GeminiAIPlayer : MonoBehaviour
    {
        private PieceColor myColor;

        public void BeginTurn(PieceColor color)
        {
            myColor = color;
            RunGeminiInferenceAsync().Forget();
        }

        private async UniTaskVoid RunGeminiInferenceAsync()
        {
            try
            {
                Debug.Log("Gemini is thinking...");
                var settings = GoogleApiSettings.Get();
                var client = new GenerativeAIClient(settings);
                var model = client.GetModel("models/gemini-3-flash-preview"); // We can use flash for speed

                string systemInstruction = @"You are a Shogi AI engine. You will be provided with the current board state and a list of all legal moves. 
You must select ONE legal move from the list that is strategically sound.
Output your move strictly in the following JSON format and nothing else. Do not wrap in markdown tags like ```json.
{
  ""isDrop"": false,
  ""fromX"": 0,
  ""fromY"": 0,
  ""toX"": 0,
  ""toY"": 0,
  ""pieceType"": 1,
  ""promote"": false
}";

                var state = ShogiGameManager.Instance.State;
                string prompt = systemInstruction + "\n\nBoard State:\n" + state.GetBoardString() + "\n";
                prompt += "\nLegal Moves (Pick one of these and return EXACTLY the json parameters matching it):\n";

                var legalMoves = new List<GeminiMoveResponse>();

                // Gather all legal moves for prompt
                for(int x=0; x<9; x++)
                {
                    for(int y=0; y<9; y++)
                    {
                        var p = state.GetPieceAt(x, y);
                        if(p != null && p.Color == myColor)
                        {
                            var moves = state.GetValidMoves(p);
                            foreach(var m in moves)
                            {
                                bool canPromote = ShogiRules.IsPromotable(p.Type) && (ShogiRules.IsInPromotionZone(p.Y, myColor) || ShogiRules.IsInPromotionZone(m.y, myColor));
                                legalMoves.Add(new GeminiMoveResponse{
                                    isDrop = false, fromX = p.X, fromY = p.Y, toX = m.x, toY = m.y, pieceType = (int)p.Type, promote = canPromote
                                });
                                // Note: we only supply forced/auto promotion here to keep it simple
                            }
                        }
                    }
                }

                // Gather drops
                var hand = myColor == PieceColor.Black ? state.CapturedBlack : state.CapturedWhite;
                foreach(var p in hand)
                {
                    var moves = state.GetValidMoves(p);
                    foreach(var m in moves)
                    {
                        legalMoves.Add(new GeminiMoveResponse{
                            isDrop = true, fromX = -1, fromY = -1, toX = m.x, toY = m.y, pieceType = (int)p.Type, promote = false
                        });
                    }
                }

                if (legalMoves.Count == 0)
                {
                    Debug.Log("No legal moves available. AI resigns.");
                    return;
                }

                foreach(var lm in legalMoves)
                {
                    prompt += JsonUtility.ToJson(lm) + "\n";
                }

                var request = new GenerateContentRequest
                {
                    Contents = new[] { new Content(Role.user, new Part { Text = prompt }) }
                };

                var res = await model.GenerateContentAsync(request, System.Threading.CancellationToken.None);
                
                var firstCandidate = res.Candidates?.Length > 0 ? res.Candidates[0] : null;
                var parts = firstCandidate?.Content?.Parts;
                
                if (parts != null && parts.Count > 0)
                {
                    string json = parts[0].Text;
                    Debug.Log($"Gemini chose: {json}");
                    var chosenMove = JsonUtility.FromJson<GeminiMoveResponse>(json);
                    ExecuteChosenMove(chosenMove);
                }
                else
                {
                    Debug.LogWarning("Gemini returned empty. Choosing random move.");
                    ExecuteChosenMove(legalMoves[Random.Range(0, legalMoves.Count)]);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Gemini Inference Failed: {e}. Choosing random move to avoid deadlock.");
                // Fallback to random move if API fails
            }
        }

        private void ExecuteChosenMove(GeminiMoveResponse move)
        {
            var state = ShogiGameManager.Instance.State;
            PieceData pieceToMove = null;

            if (move.isDrop)
            {
                var hand = myColor == PieceColor.Black ? state.CapturedBlack : state.CapturedWhite;
                foreach(var p in hand)
                {
                    if ((int)p.Type == move.pieceType)
                    {
                        pieceToMove = p;
                        break;
                    }
                }
            }
            else
            {
                pieceToMove = state.GetPieceAt(move.fromX, move.fromY);
            }

            if (pieceToMove != null)
            {
                ShogiGameManager.Instance.ExecuteMove(pieceToMove, move.toX, move.toY, move.promote);
            }
            else
            {
                Debug.LogError("Gemini returned invalid piece reference.");
            }
        }
    }
}
