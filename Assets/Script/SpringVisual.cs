
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SpringVisual : MonoBehaviour
{
    [Header("Puntos")]
    public Transform puntoA;
    public Transform puntoB;

    [Header("Resorte")]
    [Range(2, 30)]
    public int vueltas = 12;

    public float radio = 0.15f;
    public float grosor = 0.025f;
    public int segmentos = 8;

    private Mesh mesh;

    void Start()
    {
        mesh = new Mesh();
        mesh.name = "Spring Mesh";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    void LateUpdate()
    {
        if (puntoA == null || puntoB == null)
            return;

        GenerarResorte();
    }

    void GenerarResorte()
    {
        Vector3 inicio = transform.InverseTransformPoint(puntoA.position);
        Vector3 final = transform.InverseTransformPoint(puntoB.position);

        Vector3 direccion = final - inicio;
        float longitud = direccion.magnitude;

        if (longitud < 0.01f)
            return;

        Vector3 forward = direccion.normalized;
        Vector3 right = Vector3.Cross(forward, Vector3.up);

        if (right.sqrMagnitude < 0.001f)
            right = Vector3.Cross(forward, Vector3.right);

        right.Normalize();
        Vector3 up = Vector3.Cross(forward, right).normalized;

        int cantidad = vueltas * segmentos;

        Vector3[] vertices = new Vector3[cantidad * 2];
        int[] triangles = new int[(cantidad - 1) * 6];

        for (int i = 0; i < cantidad; i++)
        {
            float t = (float)i / (cantidad - 1);

            float angulo = t * vueltas * Mathf.PI * 2f;

            Vector3 centro = Vector3.Lerp(inicio, final, t);

            Vector3 offset = (
                right * Mathf.Cos(angulo) +
                up * Mathf.Sin(angulo)
            ) * radio;

            Vector3 posicion = centro + offset;

            Vector3 siguiente = forward;

            Vector3 tangente = (
                forward +
                (-right * Mathf.Sin(angulo) +
                up * Mathf.Cos(angulo)) *
                (radio * vueltas * Mathf.PI * 2f / longitud)
            ).normalized;

            Vector3 normal = Vector3.Cross(tangente, offset.normalized).normalized;

            vertices[i * 2] = posicion + normal * grosor;
            vertices[i * 2 + 1] = posicion - normal * grosor;
        }

        int index = 0;

        for (int i = 0; i < cantidad - 1; i++)
        {
            int a = i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;

            triangles[index++] = a;
            triangles[index++] = c;
            triangles[index++] = b;

            triangles[index++] = b;
            triangles[index++] = c;
            triangles[index++] = d;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
