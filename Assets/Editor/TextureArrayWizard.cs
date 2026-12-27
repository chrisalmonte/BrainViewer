using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class TextureArrayWizard : ScriptableWizard
{
    public Texture2D[] textures;

    [MenuItem("Assets/Create/Texture Array")]
    static void CreateWizard()
    {
        ScriptableWizard.DisplayWizard<TextureArrayWizard>("Create Texture Array", "Create");
    }

     void OnWizardCreate()
    {
        
        if (textures.Length == 0)
            return;

        
        if (textures.Length > 1)
        {
            for (int i = 1; i < textures.Length; i++)
            {
                if (textures[i].width != textures[0].width) return;
                if (textures[i].height != textures[0].height) return;
                if (textures[i].format != textures[0].format) return;
            }
        }

        

        Texture2DArray createdArray = 
            new Texture2DArray(textures[0].width, textures[0].height, textures.Length, textures[0].format, textures[0].mipmapCount > 1);

        createdArray.anisoLevel = textures[0].anisoLevel;
        createdArray.filterMode = textures[0].filterMode;
        createdArray.wrapMode = textures[0].wrapMode;

        for (int i = 0; i < textures.Length; i++)
        {
            for (int m = 0; m < textures[0].mipmapCount; m++)
            {
                Graphics.CopyTexture(textures[i], 0, m, createdArray, i, m);
            }
        }

        string path = EditorUtility.SaveFilePanelInProject("Save Texture Array", "Texture2DArray", "asset", "Save Texture Array");
        if (path.Length == 0)
            return;

        AssetDatabase.CreateAsset(createdArray, path);
    }

}
