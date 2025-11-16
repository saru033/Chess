using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class PieceBasic : MonoBehaviour
{
    private RectTransform rectTransform;
    private Canvas canvas; // 마우스 이동에 맞추려면 필요

    public bool isDragging = false;
    public int x;
    public int y;

    // 0 -> 폰 , 1 -> 룩, 2-> 나이트, 3 -> 비숍 , 4-> 퀸, 5-> 킹
    public int PieceType;
    public bool ColorType; // true = 백 , false = 흑

    List<Vector2Int> possibleMoves = new List<Vector2Int>();

    public bool PawnFirstMove; // true면 움직인거고  false면 안움직인거임 <<< 폰 뿐만 아니라 킹과 룩도
    public bool EnPassant; //True면 앙파상으로 먹힐 수 있음.
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        PawnFirstMove = false;
        EnPassant = false;
    }

    void Update() {
        if (isDragging)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                Input.mousePosition,
                canvas.worldCamera,
                out localPoint
            );

            rectTransform.anchoredPosition = localPoint;
        }
    }


    public List<Vector2Int> Movement() {
        GameManager gamemanager = GameObject.Find("GameManager").GetComponent<GameManager>();

        if (gamemanager.isWhiteTurn != ColorType)
        {
            return new List<Vector2Int>();
        }

        possibleMoves = new List<Vector2Int>();

        //폰
        if (PieceType == 0)
        {
            if (PawnFirstMove)
            {
                if (ColorType == true)
                { // 백
                    int BlockType = gamemanager.PiecePlace(ColorType, x, y - 1);

                    if (BlockType == 0) ValidAdd(x, y - 1);
                }
                else
                {// 흑
                    int BlockType = gamemanager.PiecePlace(ColorType, x, y + 1);

                    if (BlockType == 0) ValidAdd(x, y + 1);
                }
            }
            else
            {// 처음 움직일 때
                if (ColorType == true)
                {   //백

                    int BlockType = gamemanager.PiecePlace(ColorType, x, y - 1);

                    if (BlockType == 0)
                    {
                        ValidAdd(x, y - 1);
                        BlockType = gamemanager.PiecePlace(ColorType, x, y - 2);

                        if (BlockType == 0) ValidAdd(x, y - 2);

                    }
                }
                else
                {   //흑
                    int BlockType = gamemanager.PiecePlace(ColorType, x, y + 1);

                    if (BlockType == 0)
                    {
                        ValidAdd(x, y + 1);
                        BlockType = gamemanager.PiecePlace(ColorType, x, y + 2);

                        if (BlockType == 0) ValidAdd(x, y + 2);

                    }
                }
            }

            // 공격 할 수 있는 위치 확인
            if (ColorType)
            {
                int BlockType = gamemanager.PiecePlace(ColorType, x - 1, y - 1);
                if (BlockType == 2) ValidAdd(x - 1, y - 1);

                BlockType = gamemanager.PiecePlace(ColorType, x + 1, y - 1);
                if (BlockType == 2) ValidAdd(x + 1, y - 1);
            }
            else
            {
                int BlockType = gamemanager.PiecePlace(ColorType, x - 1, y + 1);
                if (BlockType == 2) ValidAdd(x - 1, y + 1);

                BlockType = gamemanager.PiecePlace(ColorType, x + 1, y + 1);
                if (BlockType == 2) ValidAdd(x + 1, y + 1);
            }

            // 앙파상
            if (ColorType)
            {//백
                int BlockType = gamemanager.PiecePlace(ColorType, x - 1, y);
                if (BlockType == 2 && gamemanager.PiecePlaceForEnPassant(ColorType, x - 1, y)) ValidAdd(x - 1, y - 1);

                BlockType = gamemanager.PiecePlace(ColorType, x + 1, y);
                if (BlockType == 2 && gamemanager.PiecePlaceForEnPassant(ColorType, x + 1, y)) ValidAdd(x + 1, y - 1);
            }
            else
            {//흑 
                int BlockType = gamemanager.PiecePlace(ColorType, x - 1, y);
                if (BlockType == 2 && gamemanager.PiecePlaceForEnPassant(ColorType, x - 1, y)) ValidAdd(x - 1, y + 1);

                BlockType = gamemanager.PiecePlace(ColorType, x + 1, y);
                if (BlockType == 2 && gamemanager.PiecePlaceForEnPassant(ColorType, x + 1, y)) ValidAdd(x + 1, y + 1);
            }
        }

        //룩
        else if (PieceType == 1)
        {

            Vector2Int[] directions = {
            new Vector2Int(0, 1),   // 위
            new Vector2Int(0, -1),  // 아래
            new Vector2Int(1, 0),   // 오른쪽
            new Vector2Int(-1, 0)   // 왼쪽
        };

            foreach (Vector2Int dir in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    int newX = x + dir.x * i;
                    int newY = y + dir.y * i;

                    int BlockType = gamemanager.PiecePlace(ColorType, newX, newY);

                    if (BlockType == 0) ValidAdd(newX, newY);
                    else if (BlockType == 1) break;
                    else
                    {
                        ValidAdd(newX, newY);
                        break;
                    }

                }
            }
        }

        //나이트
        else if (PieceType == 2)
        {
            Vector2Int[] moves = {
                new Vector2Int(1, 2),
                new Vector2Int(2, 1),
                new Vector2Int(-1, 2),
                new Vector2Int(-2, 1),
                new Vector2Int(1, -2),
                new Vector2Int(2, -1),
                new Vector2Int(-1, -2),
                new Vector2Int(-2, -1)
            };
            foreach (Vector2Int move in moves)
            {
                int newX = x + move.x;
                int newY = y + move.y;

                int BlockType = gamemanager.PiecePlace(ColorType, newX, newY);

                if (BlockType != 1) ValidAdd(newX, newY);
            }

        }

        //비숍
        else if (PieceType == 3)
        {
            Vector2Int[] directions = {
            new Vector2Int(1, 1),   // 오른쪽 위
            new Vector2Int(-1, -1),  // 오른쪽 아래
            new Vector2Int(-1, 1),   // 왼쪽 위
            new Vector2Int(1, -1)   // 왼쪽 아래
        };

            foreach (Vector2Int dir in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    int newX = x + dir.x * i;
                    int newY = y + dir.y * i;


                    int BlockType = gamemanager.PiecePlace(ColorType, newX, newY);

                    if (BlockType == 0) ValidAdd(newX, newY);
                    else if (BlockType == 1) break;
                    else
                    {
                        ValidAdd(newX, newY);
                        break;
                    }
                }
            }
        }

        //퀸
        else if (PieceType == 4)
        {
            Vector2Int[] directions = {
                new Vector2Int(0, 1),   // 위
                new Vector2Int(0, -1),  // 아래
                new Vector2Int(1, 0),   // 오른쪽
                new Vector2Int(-1, 0),  // 왼쪽
                new Vector2Int(1, 1),   // 오른쪽 위
                new Vector2Int(-1, -1),  // 오른쪽 아래
                new Vector2Int(-1, 1),   // 왼쪽 위
                new Vector2Int(1, -1)   // 왼쪽 아래
            };

            foreach (Vector2Int dir in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    int newX = x + dir.x * i;
                    int newY = y + dir.y * i;


                    int BlockType = gamemanager.PiecePlace(ColorType, newX, newY);
                    if (BlockType == 0) ValidAdd(newX, newY);
                    else if (BlockType == 1) break;
                    else
                    {
                        ValidAdd(newX, newY);
                        break;
                    }
                }
            }
        }

        //킹
        else if (PieceType == 5)
        {
            Vector2Int[] directions = {
                new Vector2Int(0, 1),   // 위
                new Vector2Int(0, -1),  // 아래
                new Vector2Int(1, 0),   // 오른쪽
                new Vector2Int(-1, 0),  // 왼쪽
                new Vector2Int(1, 1),   // 오른쪽 위
                new Vector2Int(-1, -1),  // 오른쪽 아래
                new Vector2Int(-1, 1),   // 왼쪽 위
                new Vector2Int(1, -1)   // 왼쪽 아래
            };

            foreach (Vector2Int dir in directions)
            {
                int newX = x + dir.x;
                int newY = y + dir.y;

                int BlockType = gamemanager.PiecePlace(ColorType, newX, newY);
                if (BlockType != 1) ValidAdd(newX, newY);
            }

            // 캐슬링
            // 킹이 움직이지 않은 경우에만
            if (!PawnFirstMove)
            {
                // 사이의 칸이 비어있어야 함

                // 왼쪽
                if (!gamemanager.RockMoved(ColorType, true))
                {
                    int BlockType = gamemanager.PiecePlace(ColorType, x - 1, y);
                    if (BlockType != 1)
                    {
                        BlockType = gamemanager.PiecePlace(ColorType, x - 2, y);
                        if (BlockType != 1)
                        {
                            BlockType = gamemanager.PiecePlace(ColorType, x - 3, y);
                            if (BlockType != 1) ValidAdd(x - 2, y);
                        }
                    }
                }


                // 오른쪽
                if (!gamemanager.RockMoved(ColorType, false))
                {
                    int BlockType = gamemanager.PiecePlace(ColorType, x + 1, y);
                    if (BlockType != 1)
                    {
                        BlockType = gamemanager.PiecePlace(ColorType, x + 2, y);
                        if (BlockType != 1) ValidAdd(x + 2, y);
                    }
                }
            }
        }

            return possibleMoves;
    }

    public void ValidAdd(int inputX, int inputY) {

        //좌표 벗어난 경우
        if (inputX < 0 || inputX > 7 || inputY < 0 || inputY > 7)
            return;

        possibleMoves.Add(new Vector2Int(inputX, inputY));
    }
}
