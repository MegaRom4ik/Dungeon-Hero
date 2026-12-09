using UnityEditor;
using UnityEngine;
public sealed class ForestWinchImporter300 : AssetPostprocessor {
    void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Dungeo2D/Resources/ForestWinch300/"))return;var texture=(TextureImporter)assetImporter;texture.textureType=TextureImporterType.Sprite;texture.spriteImportMode=SpriteImportMode.Single;texture.alphaIsTransparency=true;texture.mipmapEnabled=false;texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;texture.textureCompression=TextureImporterCompression.Uncompressed;}
}
