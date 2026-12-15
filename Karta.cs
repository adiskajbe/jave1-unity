using UnityEngine;
using UnityEngine.EventSystems;

public class Karta : MonoBehaviour
{
    public int Id { get; private set; }

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private Sprite imazhiPerpara;
    private Sprite imazhiPrapa;

    public bool EshteEHapur { get; private set; }
    public bool EshteEGjetur { get; private set; }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    public void Konfiguro(int id, Sprite perpara, Sprite prapa)
    {
        Id = id;
        imazhiPerpara = perpara;
        imazhiPrapa = prapa;
        EshteEGjetur = false;
        Fshih();

        if (boxCollider != null && spriteRenderer != null && spriteRenderer.sprite != null)
        {
            boxCollider.size = spriteRenderer.sprite.bounds.size;
        }
    }

    public void Shfaq()
    {
        EshteEHapur = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = imazhiPerpara;
        }
    }

    public void Fshih()
    {
        EshteEHapur = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = imazhiPrapa;
        }
    }

    public void ShenoSiTeGjetur()
    {
        EshteEGjetur = true;
        EshteEHapur = true;
    }

    void OnMouseDown()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (MenaxheriLojes.Instance != null)
        {
            MenaxheriLojes.Instance.KartaUKlikua(this);
        }
    }
}