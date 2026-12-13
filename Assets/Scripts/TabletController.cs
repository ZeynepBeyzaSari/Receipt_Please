using UnityEngine;

public class TabletController : MonoBehaviour
{
    public GameObject tabletPanel;

    private Collider2D tabletCollider;

    void Start()
    {
        tabletCollider = GetComponent<Collider2D>();
        tabletPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (tabletPanel.activeSelf)
            {
                TabletKapat();
                return;
            }

            Vector2 mousePosition =
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (tabletCollider.OverlapPoint(mousePosition))
            {
                TabletAc();
            }
        }
    }

    public void TabletAc()
    {
        tabletPanel.SetActive(true);
        Debug.Log("Tablet acildi!");
    }

    public void TabletKapat()
    {
        tabletPanel.SetActive(false);
        Debug.Log("Tablet kapatildi!");
    }
}