using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour
{
    public int x;
    public int y;
    private Board _board;

    private Coroutine moveCoroutine;
    public float fallSpeed = 30f;

    public void Setup(int x, int y, Board board)
    {
        this.x = x;
        this.y = y;
        _board = board;
    }

    private void OnMouseDown()
    {
        if (moveCoroutine == null && _board != null)
        {
            _board.CellClicked(x, y);
        }
    }

    public void MoveToPosition(Vector3 newPos)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(AnimateMove(newPos));
    }
    // optimizasyon için update yerine coroutine kullanýldý
    IEnumerator AnimateMove(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, fallSpeed * Time.deltaTime);

            yield return null;
        }

        transform.position = target;

        moveCoroutine = null;
    }
}