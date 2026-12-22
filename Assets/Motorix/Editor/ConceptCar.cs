using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Motorix.Editor
{
    internal static class ConceptCar
    {
        internal const string PrefabPath = "Assets/Motorix/Generated/Motorix R-01.prefab";

        private static readonly Vector4[] Body = {
            // Longitudinal position, half width, shoulder height, center height.
            new(-2.16f, .78f, .56f, .58f), new(-2.08f, .91f, .63f, .65f),
            new(-1.81f, 1.00f, .72f, .72f), new(-1.67f, 1.01f, .76f, .73f),
            new(-1.51f, 1.02f, .79f, .76f), new(-1.33f, 1.03f, .80f, .77f),
            new(-1.15f, 1.01f, .79f, .78f), new(-.94f, .96f, .75f, .78f),
            new(-.65f, .92f, .71f, .76f), new(-.18f, .90f, .69f, .74f),
            new(.42f, .91f, .69f, .72f), new(.88f, .96f, .72f, .71f),
            new(1.05f, 1.00f, .76f, .70f), new(1.20f, 1.01f, .80f, .70f),
            new(1.37f, 1.02f, .81f, .68f), new(1.55f, 1.01f, .78f, .66f),
            new(1.73f, .99f, .72f, .59f), new(1.92f, .93f, .62f, .52f),
            new(2.12f, .82f, .47f, .45f), new(2.20f, .71f, .42f, .44f)
        };

        private static readonly Vector4[] Canopy = {
            new(-1.50f, .52f, .73f, .76f), new(-1.25f, .64f, .76f, .88f),
            new(-.84f, .71f, .78f, 1.08f), new(-.50f, .72f, .79f, 1.23f),
            new(-.14f, .70f, .79f, 1.29f), new(.23f, .67f, .77f, 1.28f),
            new(.45f, .65f, .75f, 1.23f), new(.66f, .63f, .73f, 1.10f),
            new(.95f, .57f, .70f, .86f), new(1.13f, .53f, .68f, .70f)
        };

        internal static GameObject GetOrCreate()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existing != null)
                return existing;

            var car = new GameObject("Motorix R-01");
            try
            {
                Material paint = MaterialAsset("Racing Teal", new Color32(25, 128, 132, 255), .47f, .78f);
                Material glass = MaterialAsset("Smoked Glass", new Color32(21, 36, 51, 255), .24f, .90f);
                Material black = MaterialAsset("Carbon Trim", new Color32(20, 22, 27, 255), .15f, .48f);
                Material rubber = MaterialAsset("Rubber", new Color32(24, 26, 30, 255), 0f, .22f);
                Material silver = MaterialAsset("Machined Alloy", new Color32(155, 174, 181, 255), .66f, .67f);
                Material lamps = MaterialAsset("Running Lights", new Color32(221, 248, 255, 255), 0f, .5f, true);
                Material brake = MaterialAsset("Tail Lights", new Color32(255, 54, 39, 255), 0f, .5f, true);

                MeshPart(car.transform, "Sculpted body", Body, paint, false);
                MeshPart(car.transform, "Smoked canopy", Canopy, glass, true);
                Part(car.transform, "Front splitter", PrimitiveType.Cube, new Vector3(0, .20f, 2.06f),
                    new Vector3(1.70f, .07f, .32f), black);
                Part(car.transform, "Front intake", PrimitiveType.Cube, new Vector3(0, .30f, 2.175f),
                    new Vector3(1.08f, .13f, .09f), black);
                Part(car.transform, "Rear diffuser", PrimitiveType.Cube, new Vector3(0, .23f, -2.08f),
                    new Vector3(1.68f, .13f, .25f), black);
                Part(car.transform, "Rear light bar", PrimitiveType.Cube, new Vector3(0, .49f, -2.156f),
                    new Vector3(1.37f, .035f, .036f), brake);

                foreach (int side in new[] { -1, 1 })
                {
                    Part(car.transform, "Side skirt", PrimitiveType.Cube, new Vector3(side * .89f, .21f, 0),
                        new Vector3(.18f, .12f, 1.89f), black);
                    Part(car.transform, "Side intake", PrimitiveType.Cube, new Vector3(side * .931f, .51f, -.66f),
                        new Vector3(.09f, .17f, .41f), black, Quaternion.Euler(-14, -8 * side, 0));
                    Part(car.transform, "Mirror", PrimitiveType.Sphere, new Vector3(side * .86f, .87f, .45f),
                        new Vector3(.35f, .12f, .23f), paint);
                    Part(car.transform, "Headlamp housing", PrimitiveType.Cube,
                        new Vector3(side * .62f, .512f, 2.04f), new Vector3(.54f, .090f, .23f), black,
                        Quaternion.Euler(9, 23 * side, -8 * side));
                    Part(car.transform, "LED headlamp", PrimitiveType.Cube,
                        new Vector3(side * .62f, .533f, 2.14f), new Vector3(.51f, .036f, .06f), lamps,
                        Quaternion.Euler(9, 23 * side, -8 * side));

                    foreach (float axle in new[] { -1.36f, 1.36f })
                        Wheel(car.transform, side, axle, rubber, black, silver);
                }

                return PrefabUtility.SaveAsPrefabAsset(car, PrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(car);
            }
        }

        private static Material MaterialAsset(string name, Color color, float metallic, float smoothness,
            bool emissive = false)
        {
            string path = $"Assets/Motorix/Generated/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * .72f);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void MeshPart(Transform parent, string name, Vector4[] sections, Material material, bool cabin)
        {
            string path = $"Assets/Motorix/Generated/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = Loft(name, sections, cabin);
                AssetDatabase.CreateAsset(mesh, path);
            }
            var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(parent, false);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static Mesh Loft(string name, Vector4[] sections, bool cabin)
        {
            const int ring = 11;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            foreach (Vector4 section in sections)
            {
                float z = section.x;
                float width = section.y;
                float edge = section.z;
                float crown = section.w;
                float axleDistance = Mathf.Abs(Mathf.Abs(z) - 1.36f);
                float wheelCut = .36f + Mathf.Sqrt(Mathf.Max(0f, .405f * .405f - axleDistance * axleDistance));
                float lower = cabin ? edge - .05f : axleDistance < .40f ? wheelCut : .19f;
                float shoulder = Mathf.Max(edge, lower + .022f);
                vertices.AddRange(new[] {
                    new Vector3(-width * .71f, lower, z), new Vector3(-width * .94f, lower, z),
                    new Vector3(-width, Mathf.Lerp(lower, shoulder, .58f), z), new Vector3(-width * .98f, shoulder, z),
                    new Vector3(-width * (cabin ? .66f : .74f), Mathf.Lerp(shoulder, crown, .91f), z),
                    new Vector3(0, crown, z),
                    new Vector3(width * (cabin ? .66f : .74f), Mathf.Lerp(shoulder, crown, .91f), z),
                    new Vector3(width * .98f, shoulder, z), new Vector3(width, Mathf.Lerp(lower, shoulder, .58f), z),
                    new Vector3(width * .94f, lower, z), new Vector3(width * .71f, lower, z)
                });
            }
            for (int slice = 0; slice < sections.Length - 1; slice++)
            for (int i = 0; i < ring; i++)
            {
                int a = slice * ring + i;
                int b = slice * ring + (i + 1) % ring;
                triangles.AddRange(new[] { a, a + ring, b, b, a + ring, b + ring });
            }
            int last = (sections.Length - 1) * ring;
            for (int i = 1; i < ring - 1; i++)
                triangles.AddRange(new[] { 0, i, i + 1, last, last + i + 1, last + i });
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void Wheel(Transform parent, int side, float axle, Material rubber, Material black, Material silver)
        {
            var wheel = new GameObject("Wheel").transform;
            wheel.SetParent(parent, false);
            wheel.localPosition = new Vector3(side * .88f, .36f, axle);
            Quaternion crosswise = Quaternion.Euler(0, 0, 90);
            Part(wheel, "Tire", PrimitiveType.Cylinder, Vector3.zero, new Vector3(.72f, .152f, .72f),
                rubber, crosswise);
            Part(wheel, "Alloy lip", PrimitiveType.Cylinder, new Vector3(side * .148f, 0, 0),
                new Vector3(.55f, .011f, .55f), silver, crosswise);
            Part(wheel, "Rim barrel", PrimitiveType.Cylinder, new Vector3(side * .160f, 0, 0),
                new Vector3(.50f, .006f, .50f), black, crosswise);
            for (int i = 0; i < 10; i++)
            {
                Quaternion rotation = Quaternion.Euler(i * 36f, 0, 0);
                var radial = rotation * new Vector3(side * .169f, .143f, 0);
                Part(wheel, "Alloy spoke", PrimitiveType.Cube, radial, new Vector3(.024f, .21f, .030f),
                    silver, rotation);
            }
            Part(wheel, "Center cap", PrimitiveType.Cylinder, new Vector3(side * .174f, 0, 0),
                new Vector3(.14f, .017f, .14f), black, crosswise);
        }

        private static void Part(Transform parent, string name, PrimitiveType shape, Vector3 position, Vector3 scale,
            Material material, Quaternion? rotation = null)
        {
            var part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.transform.localRotation = rotation ?? Quaternion.identity;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
