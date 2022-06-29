<sup>Namespace: SMLHelper.V2.Utility</sup>  

A collection of image loading utility functions that can create Unity objects from image files at runtime.  

```cs
public static class ImageUtils
```

### Methods

|[LoadTextureFromFile(string filePathToImage, TextureFormat)](#loadtexturefromfilestring-filepathtoimage-textureformat)|
|:---------------------------------------------------------------------------------------------------------------------|
|[LoadSpriteFromFile(string filePathToImage, TextureFormat)](#loadspritefromfilestring-filepathtoimage-textureformat)  |
|[LoadSpriteFromTexture(Texture2D texture2D)](#loadspritefromtexturetexture2d-texture2d)                               |

### Examples
The following example looks for an image file within the `{GAME_PATH}/QMods/{MOD_PATH}/Assets` path and sets it as the Titanium icon.
```cs
using System.IO;
using System.Reflection;
using SMLHelper.V2.Handlers;
using SMLHelper.V2.Utility;
using UnityEngine;
#if SUBNAUTICA
using Sprite = Atlas.Sprite;
#endif

// You can also just use the ImageUtils.LoadSpriteFromFile() method
// to directly convert an image file to a sprite, but it's not shown in
// this example.

[QModCore]
public static class MyMainClass
{
	private static Assembly _assembly = Assembly.GetExecutingAssembly();
	private static string _assetFolderPath = Path.Combine(Path.GetDirectoryName(_assembly.Location), "Assets");
	
	[QModPatch]
	public static void MyPatch()
	{
		var iconPath = Path.Combine(_assetFolderPath, "new-titanium-icon.png");
		if (File.Exists(iconPath))
		{
			Texture2D texture = ImageUtils.LoadTextureFromfile(iconPath);
			Sprite icon = ImageUtils.LoadSpriteFromTexture(texture);
			SpriteHandler.RegisterSprite(TechType.Titanium, icon);
		}
	}
}
```  


## LoadTextureFromFile(string filePathToImage, TextureFormat)
Creates a new texture from an image file.  

```cs
public static Texture2D LoadTextureFromFile(string filePathToImage, TextureFormat format = TextureFormat.BC7);
```  
### Parameters
   - `string` filePathToImage  
      The path to the image file.  
   - [TextureFormat](https://docs.unity3d.com/ScriptReference/TextureFormat.html) format  
     The texture format. Defaulted to [TextureFormat.BC7](https://docs.unity3d.com/ScriptReference/TextureFormat.BC7.html)  
	 We advise against modifying this parameter unless you know what you're doing.

### Returns
[Texture2D](https://docs.unity3d.com/ScriptReference/Texture2D.html) if the image was found; otherwise, `null`.
     

## LoadSpriteFromFile(string filePathToImage, TextureFormat)
Creates a new sprite from an image file.  

```cs
public static Sprite LoadSpriteFromFile(string filePathToImage, TextureFormat format = TextureFormat.BC7);
```
### Parameters
   - `string` filePathToImage  
      The path to the image file.  
   - [TextureFormat](https://docs.unity3d.com/ScriptReference/TextureFormat.html) format  
     The texture format. Defaulted to [TextureFormat.BC7](https://docs.unity3d.com/ScriptReference/TextureFormat.BC7.html).  
	 We advise against modifying this parameter unless you know what you're doing.
	 
### Returns
If the image was found:
  * Subnautica: `Atlas.Sprite`
  * Below Zero: [Sprite](https://docs.unity3d.com/ScriptReference/Sprite.html)  

otherwise, `null`.
     

## LoadSpriteFromTexture(Texture2D texture2D)
Creates a new sprite from a texture object.  

```cs
public static Sprite LoadSpriteFromTexture(Texture2D texture2D);
```
### Parameters
   - [Texture2D](https://docs.unity3d.com/ScriptReference/Texture2D.html) texture2D  
      The 2D texture to convert into a sprite.  
	 
### Returns
If the image was found:
  * Subnautica: `Atlas.Sprite`
  * Below Zero: [Sprite](https://docs.unity3d.com/ScriptReference/Sprite.html)  

otherwise, `null`.