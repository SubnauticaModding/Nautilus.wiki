<!--
@ ID: OLDAddIcons
-->

# WARNING
**THE DOCUMENTATION HERE IS OLD AND WILL NO LONGER BE VALID IN THE 2.0 VERSION OF SMLHELPER!**

# How do I add custom icons for my custom item?
Adding custom icons is easy, once you get the hang of it. To follow this tutorial, you need a working install of Unity. The process of adding custom icons is in 2 parts: the first part is making the Asset Bundle, and the second is adapting it to the game.

# Making the Asset Bundle
First of all, you need to make a new Unity Project:

![](https://imgur.com/Y4oJV8V.png)

You can now drag in your custom icon image (should be 128 x 128, or at most, 256 x 256), into your project window. For this tutorials sake, I will use my WarpCannon icon:

![](https://imgur.com/Ruw4HIE.png)

As you can see, the texture looks very messed up. In order to fix this, select it, and change the Texture Type to Sprite (2D and UI). You will see the change once you apply:

![](https://imgur.com/vANZAby.png)

Now, in the inspector, at the bottom, you should see the Asset Bundle option. Click that, and select new, and type in a name for your Asset Bundle. I will use the name "warpcannon":

![](https://imgur.com/zEiujvF.png)

Once you have confirmed your Asset Bundle name, its time to build it! First, make a new folder (Right-click -> Folder) and name it Editor. In it, create a new C# script (Right-click -> C# Script) and name it CreateAssetBundles:

![](https://imgur.com/at4gQeL.png)

Now, double-click it to open it up in any IDE. Paste the following code in it:
```csharp
using UnityEditor;

public class CreateAssetBundles
{
    [MenuItem ("Assets/Build AssetBundles")]
    static void BuildAllAssetBundles ()
    {
        BuildPipeline.BuildAssetBundles("Assets/AssetBundles", BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows);
    }
}
```
Now, at the top, there should be a new button in the Assets category (Assets -> Build AssetBundles). However, **BEFORE** you click this button, make sure you have an AssetBundles folder!

![](https://imgur.com/DWJVwZd.png)

Now, you can build the Asset Bundles. If everything went correctly, you should have four files in your Asset Bundles folder:

![](https://imgur.com/UgB4NuN.png)

Ignore the two AssetBundles files, we want the "warpcannon" and "warpcannon.manifest". Right-click anywhere and then click Show in Explorer, and copy those two files to your mod folder in Subnautica/QMods/<your-mod-folder>:

![](https://imgur.com/yq3deRC.png)

You should rename the extension-less file "warpcannon", to "warpcannon.assets", so that it has an extension. Makes it easier to handle in code:

![](https://imgur.com/rf1t0YZ.png)

Congratulations! We are done with the first part!

# Coding it in
The first order of business is to load in the Asset Bundle:
```csharp
var assetBundle = AssetBundle.LoadFromFile(@"./QMods/<your-mod-name>/warpcannon.assets");
```
where "warpcannon.assets", is, of course, the name of your Asset Bundle.
The next thing to do is to load in the Sprite:
```csharp
var sprite = assetBundle.LoadAsset<Sprite>("Warp_Cannon");
```
Make sure that the name is **EXACTLY** the same as it was in Unity!
Now, we are able to add it to the game:
```csharp
CustomSpriteHandler.customSprites.Add(new CustomSprite(techType, sprite);
```
Congratulations! If everything went correctly, you SHOULD have the sprite show up in game!
