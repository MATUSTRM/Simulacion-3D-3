
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HiloVisual : MonoBehaviour
{
    [Header("Puntos")]
    public Transform puntoA;
    public Transform puntoB;

    [Header("Hilo")]
    public float grosor = 0.025f;
    public int lados = 6;

    private Mesh mesh;

    void Start()
    {
        mesh = new Mesh();
        mesh.name = "Hilo Mesh";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void LateUpdate()
    {
        if (puntoA == null || puntoB == null)
            return;

        GenerarHilo();
    }

    void GenerarHilo()
    {
        Vector3 inicio = transform.InverseTransformPoint(puntoA.position);
        Vector3 final = transform.InverseTransformPoint(puntoB.position);

        Vector3 direccion = final - inicio;
        float longitud = direccion.magnitude;

        if (longitud < 0.001f)
            return;

        Vector3 forward = direccion.normalized;

        Vector3 right = Vector3.Cross(forward, Vector3.up);

        if (right.sqrMagnitude < 0.001f)
            right = Vector3.Cross(forward, Vector3.right);

        right.Normalize();

        Vector3 up = Vector3.Cross(forward, right).normalized;

        Vector3[] vertices = new Vector3[lados * 2];
        int[] triangles = new int[lados * 6];

        for (int i = 0; i < lados; i++)
        {
            float angulo = (float)i / lados * Mathf.PI * 2f;

            Vector3 offset = (
                right * Mathf.Cos(angulo) +
                up * Mathf.Sin(angulo)
            ) * grosor;

            vertices[i] = inicio + offset;
            vertices[i + lados] = final + offset;
        }

        int index = 0;

        for (int i = 0; i < lados; i++)
        {
            int siguiente = (i + 1) % lados;

            triangles[index++] = i;
            triangles[index++] = siguiente;
            triangles[index++] = i + lados;

            triangles[index++] = siguiente;
            triangles[index++] = siguiente + lados;
            triangles[index++] = i + lados;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
