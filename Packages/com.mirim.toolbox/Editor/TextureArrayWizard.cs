using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.IO;

namespace Mirim.Toolbox.Editor
{
    public class TextureArrayWizard : ScriptableWizard
    {
        public Texture2D[] textures;
        public string fileName = "NewTextureArray";
        public bool saveToFirstTextureFolder = true;

        [MenuItem("Tools/Create Texture2D Array")]
        static void CreateWizard()
        {
            DisplayWizard<TextureArrayWizard>("Create Texture2D Array", "Create & Save");
        }

        void OnWizardCreate()
        {
            if (textures == null || textures.Length == 0 || textures[0] == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign at least one valid texture to the list.", "OK");
                return;
            }

            string savePath = "";

            if (saveToFirstTextureFolder)
            {
                string firstAssetPath = AssetDatabase.GetAssetPath(textures[0]);
                string targetDirectory = Path.GetDirectoryName(firstAssetPath).Replace('\\', '/');

                savePath = $"{targetDirectory}/{fileName}.asset";
                savePath = AssetDatabase.GenerateUniqueAssetPath(savePath);
            }
            else
            {
                savePath = EditorUtility.SaveFilePanelInProject(
                    "Save Texture2D Array",
                    fileName,
                    "asset",
                    "Select destination folder for the asset"
                );

                if (string.IsNullOrEmpty(savePath))
                    return;
            }

            Texture2D refTexture = textures[0];
            Texture2DArray textureArray = new Texture2DArray(
                refTexture.width,
                refTexture.height,
                textures.Length,
                refTexture.format,
                refTexture.mipmapCount > 1
            );

            for (int i = 0; i < textures.Length; i++)
            {
                if (textures[i] == null) continue;

                for (int mip = 0; mip < textures[i].mipmapCount; mip++)
                {
                    Graphics.CopyTexture(textures[i], 0, mip, textureArray, i, mip);
                }
            }

            AssetDatabase.CreateAsset(textureArray, savePath);
            AssetDatabase.SaveAssets();

            EditorGUIUtility.PingObject(textureArray);
            Selection.activeObject = textureArray;
        }
    }
}
