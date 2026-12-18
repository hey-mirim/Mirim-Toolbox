using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Mirim.Toolbox.Editor
{
    public class TextureExporterWindow : EditorWindow
    {
        private Texture2D textureToExport;
        private string fileName = "ExportedImage";

        [MenuItem("Tools/Texture to PNG Exporter")]
        public static void ShowWindow()
        {
            GetWindow<TextureExporterWindow>("Texture Exporter");
        }

        private void OnGUI()
        {
            GUILayout.Label("Converter Texture2D para PNG", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            textureToExport = (Texture2D)EditorGUILayout.ObjectField("Textura:", textureToExport, typeof(Texture2D), false);

            fileName = EditorGUILayout.TextField("Nome do Arquivo:", fileName);

            EditorGUILayout.Space();

            if (GUILayout.Button("Converter e Salvar", GUILayout.Height(30)))
            {
                if (textureToExport == null)
                {
                    EditorUtility.DisplayDialog("Erro", "Por favor, selecione uma textura antes de exportar!", "OK");
                    return;
                }

                ExportToPNG(textureToExport, fileName);
            }
        }

        private void ExportToPNG(Texture2D texture, string name)
        {
            if (!name.ToLower().EndsWith(".png"))
            {
                name += ".png";
            }

            string selectedPath = EditorUtility.SaveFilePanel("Salvar Textura como PNG", Application.dataPath, name, "png");

            if (string.IsNullOrEmpty(selectedPath))
            {
                return;
            }

            try
            {
                string assetPath = AssetDatabase.GetAssetPath(texture);
                TextureImporter textureImporter = AssetImporter.GetAtPath(assetPath) as TextureImporter;

                bool wasReadable = true;
                if (textureImporter != null && !textureImporter.isReadable)
                {
                    wasReadable = false;
                    textureImporter.isReadable = true;
                    textureImporter.SaveAndReimport();
                }

                byte[] pngBytes = ImageConversion.EncodeToPNG(texture);
                File.WriteAllBytes(selectedPath, pngBytes);

                if (textureImporter != null && !wasReadable)
                {
                    textureImporter.isReadable = false;
                    textureImporter.SaveAndReimport();
                }

                AssetDatabase.Refresh();

                EditorUtility.DisplayDialog("Sucesso!", $"Textura salva com sucesso em:\n{selectedPath}", "OK");
            }
            catch (System.Exception e)
            {
                EditorUtility.DisplayDialog("Erro na Exportação", $"Ocorreu um erro ao salvar: {e.Message}", "OK");
            }
        }
    }
}
