using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager instance;
    [Header("Cursor Management")]
    public SpriteRenderer cursorSpriteRenderer;
    public Sprite idleCursor, clickedCursor;

    Vector2 mousePos;
    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        DisableVirtualCursor();
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.gameState == GameManager.GAME_STATE.OVER)
            return;
        FollowCursorPos();
    }
    void FollowCursorPos()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = mousePos;
    }
    public void EnableVirtualCursor()
    {
        cursorSpriteRenderer.gameObject.SetActive(true);
        Cursor.visible = false;
    }
    public void DisableVirtualCursor()
    {
        cursorSpriteRenderer.gameObject.SetActive(false);
        Cursor.visible = true;
    }
    public void Idle()
    {
        cursorSpriteRenderer.sprite = idleCursor;
    }
    public void Pressed()
    {
        cursorSpriteRenderer.sprite = clickedCursor;
    }
}
