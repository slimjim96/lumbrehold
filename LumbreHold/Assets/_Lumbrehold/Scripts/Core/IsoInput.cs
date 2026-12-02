using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace LUMBREHOLD
{
    public enum HeroClass { Warrior, Mage }
    public enum HeroLineage { MaleHuman, FemaleHuman, SylvanFoxkin }

    public enum IsoKey
    {
        W, A, S, D,
        Space, Q, E, R, F, K, Tab,
        Alpha1, Alpha2, Escape
    }

    /// <summary>
    /// Thin input wrapper so the greybox prototype compiles and runs cleanly
    /// under either Unity's New Input System (Unity 6 default) or Legacy Input.
    /// </summary>
    public static class IsoInput
    {
        public static Vector2 GetMoveAxis()
        {
            float x = 0f;
            float y = 0f;
            if (GetKey(IsoKey.A)) x -= 1f;
            if (GetKey(IsoKey.D)) x += 1f;
            if (GetKey(IsoKey.S)) y -= 1f;
            if (GetKey(IsoKey.W)) y += 1f;
            Vector2 v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        public static Vector3 GetMousePosition()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Mouse.current != null ? (Vector3)Mouse.current.position.ReadValue() : Vector3.zero;
#else
            return Input.mousePosition;
#endif
        }

        public static bool GetMouseButtonDown(int button)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Mouse.current == null) return false;
            return button == 0
                ? Mouse.current.leftButton.wasPressedThisFrame
                : Mouse.current.rightButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(button);
#endif
        }

        public static bool GetMouseButton(int button)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Mouse.current == null) return false;
            return button == 0
                ? Mouse.current.leftButton.isPressed
                : Mouse.current.rightButton.isPressed;
#else
            return Input.GetMouseButton(button);
#endif
        }

        public static bool GetKeyDown(IsoKey key)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Keyboard.current == null) return false;
            return MapNewKey(key)?.wasPressedThisFrame ?? false;
#else
            return Input.GetKeyDown(MapLegacyKey(key));
#endif
        }

        public static bool GetKey(IsoKey key)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Keyboard.current == null) return false;
            return MapNewKey(key)?.isPressed ?? false;
#else
            return Input.GetKey(MapLegacyKey(key));
#endif
        }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        private static UnityEngine.InputSystem.Controls.KeyControl MapNewKey(IsoKey key)
        {
            var kb = Keyboard.current;
            switch (key)
            {
                case IsoKey.W: return kb.wKey;
                case IsoKey.A: return kb.aKey;
                case IsoKey.S: return kb.sKey;
                case IsoKey.D: return kb.dKey;
                case IsoKey.Space: return kb.spaceKey;
                case IsoKey.Q: return kb.qKey;
                case IsoKey.E: return kb.eKey;
                case IsoKey.R: return kb.rKey;
                case IsoKey.F: return kb.fKey;
                case IsoKey.K: return kb.kKey;
                case IsoKey.Tab: return kb.tabKey;
                case IsoKey.Alpha1: return kb.digit1Key;
                case IsoKey.Alpha2: return kb.digit2Key;
                case IsoKey.Escape: return kb.escapeKey;
                default: return null;
            }
        }
#else
        private static KeyCode MapLegacyKey(IsoKey key)
        {
            switch (key)
            {
                case IsoKey.W: return KeyCode.W;
                case IsoKey.A: return KeyCode.A;
                case IsoKey.S: return KeyCode.S;
                case IsoKey.D: return KeyCode.D;
                case IsoKey.Space: return KeyCode.Space;
                case IsoKey.Q: return KeyCode.Q;
                case IsoKey.E: return KeyCode.E;
                case IsoKey.R: return KeyCode.R;
                case IsoKey.F: return KeyCode.F;
                case IsoKey.K: return KeyCode.K;
                case IsoKey.Tab: return KeyCode.Tab;
                case IsoKey.Alpha1: return KeyCode.Alpha1;
                case IsoKey.Alpha2: return KeyCode.Alpha2;
                case IsoKey.Escape: return KeyCode.Escape;
                default: return KeyCode.None;
            }
        }
#endif
    }

    public static class GreyboxVisuals
    {
        public static Material MakeMaterial(Color color, bool emissive = false, float emissionBoost = 1.5f)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);

            if (emissive && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emissionBoost);
            }
            return mat;
        }

        public static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color color, Transform parent = null, bool emissive = false, bool hasCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
                go.transform.localPosition = pos;
            }
            else
            {
                go.transform.position = pos;
            }
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color, emissive);
            if (!hasCollider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }
    }
}
