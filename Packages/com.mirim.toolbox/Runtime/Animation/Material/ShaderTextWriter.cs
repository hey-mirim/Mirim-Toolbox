using System.Collections.Generic;
using UnityEngine;

namespace Mirim.Toolbox.Animation
{
    public class ShaderTextWriter : MonoBehaviour
    {
        static List<char> indexChar = new List<char>
        {
            'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z',
            'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
            '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', '?', ' '
        };

        private static Vector2 GetCharCoords(char c)
        {
            if (indexChar.Contains(c))
            {
                int index = indexChar.IndexOf(c);
                float col = index % 8;
                float row = Mathf.Floor(index / 8);
                return new Vector2(col, row);
            }
            return new Vector2(7, 7);
        }

        public static Texture2D GetText(string p_text)
        {
            if (string.IsNullOrEmpty(p_text)) return null;

            int length = p_text.Length;

            Texture2D dataTexture = new Texture2D(length, 1, TextureFormat.RGBAFloat, false);
            dataTexture.filterMode = FilterMode.Point;
            dataTexture.wrapMode = TextureWrapMode.Clamp;

            for (int i = 0; i < length; i++)
            {
                Vector2 coords = GetCharCoords(p_text[i]);

                float r = coords.x / 255f;
                float g = coords.y / 255f;
                float b = p_text.Length / 255f;

                dataTexture.SetPixel(i, 0, new Color(r, g, b, 1));
            }

            dataTexture.Apply();
            return dataTexture;
        }
    }
}
