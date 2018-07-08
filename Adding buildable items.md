<!--
@ ID: AddBuildables
-->

## How does the game handle items?
The game has a built-in enum called `TechType`. It contains nearly all of the objects in the game (excluding terrain, of course), such as items, or even creatures. SMLHelper has a handy class allowing you to easily add new items!

## How can I add my own items?
To add your own items, you need to call `TechTypeHandler.AddTechType()`, a method sitting in the `SMLHelper.V2.Handlers` namespace

### Overloads

There are three overloads for this method

```csharp
TechTypeHandler.AddTechType([string] internalName, [string] displayName, [string] tooltip, [bool] unlockAtStart = true);
TechTypeHandler.AddTechType([string] internalName, [string] displayName, [string] tooltip, [Atlas.Sprite] sprite, [bool] unlockAtStart = true);
TechTypeHandler.AddTechType([string] internalName, [string] displayName, [string] tooltip, [UnityEngine.Sprite] sprite, [bool] unlockAtStart = true);
```

### Parameters

* `[string] internalName` is the name that will be used internally to reference the item. This is NOT the name that will appear in-game. This string can be used for parsing (`TechType.Parse`), and it is the value that will be returned when is you call `.ToString()`. Also, it can NOT have any spaces or other special characters (like `.`, ` `, `,`, or `-`) in it, or else it will not work.

Example: `WarpCannon`

* `[string] displayName` is the name that appears in the PDA. This should be formatted with spaces, capital letters, hyphensc, etc.

Example: `Warp Cannon`

* `[string] tooltip` is the string that is displayed whenever you hover over the item in the PDA. This can be formatted with special characters, and should be rather long and descriptive, but not too long.

Example: `The Warp Cannon is a tool that allows you to warp 30 meters using Warper technology`

* `[bool] unlockAtStart = true` is a boolean value that defaults to `true`. It determines whether the item should be unlocked when the game starts, this meaning that it can be crafted right off the bat

Example: `true`

* `[Atlas.Sprite] sprite` is an optional parameter which, when set correctly, offers the item an image/sprite when seen in the inventory. An `Atlas.Sprite` can be obtained by calling `SpriteManager.Get(TechType)`. This only works for _existing_ items

Example: `SpriteManager.Get(TechType.PropulsionCannon)`

* `[UnityEngine.Sprite] sprite` is an optional parameter which, when set correctly, offers the item an image/sprite when seen in the inventory. An `UnityEngine.Sprite` can be obtained from an `AssetBundle`. More details can be found on the <!--LINK:1:AddSprites::1-->[Adding custom item sprites](./Adding-custom-item-sprites)<!--ENDLINK:1--> page

Example: `AssetBundle.LoadFromFile(@"./QMods/WarpCannon/warpcannon.assets").LoadAsset<Sprite>("WarpCannon")`

### Usage
It is also ideal to store the returning `TechType` as it will be used later on in other methods, such as adding it to the Fabricator, adding its sprite, etc.

Using this knowledge, if we wanted to add a warp cannon, which had the propulsion cannon sprite, we could do this:

```csharp
var item = TechTypeHandler.AddTechType("WarpCannon", "Warp Cannon", "The Warp Cannon is a tool that allows you to warp 30 meters using Warper technology", SpriteManager.Get(TechType.PropulsionCannon));
```

Congratulations! You have successfully added a new item to the game!

(By the way, there is already a Warp Cannon mod made by AHK1221. Check it out [here](https://www.nexusmods.com/subnautica/mods/40))
