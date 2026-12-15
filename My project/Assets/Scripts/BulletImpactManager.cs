using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletImpactManager : MonoBehaviour
{
    public static BulletImpactManager Instance;

    [Header("Impact Settings")]
    public float markSize = 0.16f;
    public float markThickness = 0.025f;
    public float lifeTime = 12f;
    public Color markColor = new Color(0.05f, 0.05f, 0.05f, 1f);

    private Material markMaterial;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        markMaterial = new Material(shader);
        markMaterial.color = markColor;
        if (markMaterial.HasProperty("_BaseColor"))
            markMaterial.SetColor("_BaseColor", markColor);
    }

    public void SpawnImpact(Vector3 point, Vector3 normal)
    {
        GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mark.name = "BulletHole";

        Collider col = mark.GetComponent<Collider>();
        if (col != null) Destroy(col);

        mark.transform.position = point + normal * (markThickness * 0.5f);
        mark.transform.rotation = Quaternion.LookRotation(normal);
        mark.transform.localScale = new Vector3(markSize, markSize, markThickness);

        Renderer r = mark.GetComponent<Renderer>();
        if (r != null) r.material = markMaterial;

        Destroy(mark, lifeTime);
    }
}