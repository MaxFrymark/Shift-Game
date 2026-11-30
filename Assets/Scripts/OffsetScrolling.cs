using UnityEngine;

public class OffsetScrolling : MonoBehaviour
{
    private Renderer rend;
    private Material material;
    [SerializeField] private float scrollSpeed = 8f;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        material = rend.material;
    }

    void Update()
    {
        float y = Mathf.Repeat(Time.time * scrollSpeed, 1f);
        material.mainTextureOffset = new Vector2(0f, y);
    }

    void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }
}
