using UnityEditor;
using UnityEngine;
public sealed class GateImporter350 : AssetPostprocessor {
    void OnPreprocessTexture(){if(!assetPath.StartsWith("Assets/Dungeo2D/Resources/Gate350/")||!assetPath.EndsWith(".png"))return;var texture=(TextureImporter)assetImporter;texture.textureType=TextureImporterType.Sprite;texture.spriteImportMode=SpriteImportMode.Single;texture.alphaIsTransparency=true;texture.mipmapEnabled=false;texture.filterMode=FilterMode.Point;texture.wrapMode=TextureWrapMode.Clamp;texture.textureCompression=TextureImporterCompression.Uncompressed;}
}
