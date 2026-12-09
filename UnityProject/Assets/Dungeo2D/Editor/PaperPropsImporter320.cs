using UnityEditor;
using UnityEngine;
public sealed class PaperPropsImporter320 : AssetPostprocessor {
    void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Dungeo2D/Resources/PaperProps320/"))return;var texture=(TextureImporter)assetImporter;texture.textureType=TextureImporterType.Sprite;texture.spriteImportMode=SpriteImportMode.Single;texture.alphaIsTransparency=true;texture.mipmapEnabled=false;texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;texture.textureCompression=TextureImporterCompression.Uncompressed;}
}
