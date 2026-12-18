using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Mirim.Toolbox.Core
{
    public static class ToolboxUtils
    {
        private const string k_emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        private static Material m_blitMaterial;

        public static float EaseOutCubic(float p_time) => 1f - Mathf.Pow(1f - p_time, 3f);

        public static void Shuffle<T>(this IList<T> p_list)
        {
            int l_count = p_list.Count;
            int l_last = l_count - 1;
            for (int i = 0; i < l_last; ++i)
            {
                int l_randomIndex = Random.Range(i, l_count);
                (p_list[i], p_list[l_randomIndex]) = (p_list[l_randomIndex], p_list[i]);
            }
        }

        public static int GetPlacementByPoints(IReadOnlyList<int> p_points, int p_playerPoints)
        {
            int l_higher = 0;
            for (int i = 0; i < p_points.Count; i++)
            {
                if (p_points[i] > p_playerPoints) l_higher++;
            }

            return l_higher;
        }

        public static bool IsValidEmail(string p_email) => !string.IsNullOrEmpty(p_email) && Regex.IsMatch(p_email, k_emailPattern);

        public static Vector2 GetNormalizedScreenPosition(Vector3 p_worldPosition)
        {
            Vector2 l_screenPosition = RectTransformUtility.WorldToScreenPoint(Camera.main, p_worldPosition);
            return new Vector2(l_screenPosition.x / Screen.width, l_screenPosition.y / Screen.height);
        }

        public static Vector2 GetNormalizedScreenPosition(RectTransform p_rectTransform)
        {
            Canvas l_canvas = p_rectTransform.GetComponentInParent<Canvas>();
            Vector2 l_screenPosition;

            if (l_canvas != null && l_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                l_screenPosition = p_rectTransform.position;
            }
            else
            {
                Camera l_camera = (l_canvas != null && l_canvas.worldCamera != null) ? l_canvas.worldCamera : Camera.main;
                l_screenPosition = RectTransformUtility.WorldToScreenPoint(l_camera, p_rectTransform.position);
            }

            return new Vector2(l_screenPosition.x / Screen.width, l_screenPosition.y / Screen.height);
        }

        public static Texture2D GetTextureFromSpriteAtlas(Sprite p_sprite)
        {
            if (p_sprite == null) return null;

            int l_originalWidth = Mathf.RoundToInt(p_sprite.rect.width);
            int l_originalHeight = Mathf.RoundToInt(p_sprite.rect.height);

            RenderTexture l_renderTexture = RenderTexture.GetTemporary(l_originalWidth, l_originalHeight, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);

            RenderTexture.active = l_renderTexture;
            GL.Clear(true, true, Color.clear);

            Vector4 l_uv = UnityEngine.Sprites.DataUtility.GetOuterUV(p_sprite);
            Rect l_sourceUVRect = new Rect(l_uv.x, l_uv.y, l_uv.z - l_uv.x, l_uv.w - l_uv.y);

            Vector4 l_padding = UnityEngine.Sprites.DataUtility.GetPadding(p_sprite);
            float l_trimmedWidth = l_originalWidth - l_padding.x - l_padding.z;
            float l_trimmedHeight = l_originalHeight - l_padding.y - l_padding.w;
            float l_correctedPaddingY = l_originalHeight - l_padding.w - l_trimmedHeight;

            Rect l_destinationRect = new Rect(l_padding.x, l_correctedPaddingY, l_trimmedWidth, l_trimmedHeight);

            GL.PushMatrix();
            GL.LoadPixelMatrix(0, l_originalWidth, l_originalHeight, 0);

            Material l_material = GetBlitMaterial();
            if (l_material != null)
                Graphics.DrawTexture(l_destinationRect, p_sprite.texture, l_sourceUVRect, 0, 0, 0, 0, l_material);
            else
                Graphics.DrawTexture(l_destinationRect, p_sprite.texture, l_sourceUVRect, 0, 0, 0, 0);

            GL.PopMatrix();

            Texture2D l_texture = new Texture2D(l_originalWidth, l_originalHeight, TextureFormat.RGBA32, false, linear: false);
            l_texture.name = p_sprite.name + "_Extracted";
            l_texture.ReadPixels(new Rect(0, 0, l_originalWidth, l_originalHeight), 0, 0);
            l_texture.Apply();
            l_texture.wrapMode = TextureWrapMode.Clamp;

            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(l_renderTexture);

            return l_texture;
        }

        private static Material GetBlitMaterial()
        {
            if (m_blitMaterial == null)
            {
                Shader l_shader = Shader.Find("Hidden/BlitCopy");
                if (l_shader != null) m_blitMaterial = new Material(l_shader);
            }

            return m_blitMaterial;
        }
    }
}
