## How does the game handle items?
The game has a built-in enum called `TechType`. It contains nearly all of the objects in the game (excluding terrain, of course), such as items, or even creatures. SMLHelper has a handy class allowing you to easily add new items!

## How can I add my own items?
To add your own items, you need to call `TechTypeHandler.AddTechType()`

### Overloads

There are three overloads for this method

1. `TechTypeHandler.AddTechType(internalName, displayName, tooltip, unlockAtStart = true)`
2. `TechTypeHandler.AddTechType(internalName, displayName, tooltip, [Atlas.Sprite] sprite, unlockAtStart = true)`
3. `TechTypeHandler.AddTechType(internalName, displayName, tooltip, [UnityEngine.Sprite] sprite, unlockAtStart = true)`

### Parameters

* [`string`] `internalName` is the name that will be used internally to reference the item. This is NOT the name that will appear in-game. This string can be used for parsing (`TechType.Parse`), and it is the value that will be returned when is you call `.ToString()`. Also, it can NOT have any spaces or other special characters (like `.`, `,`, ` ` or `-`) in it! Ideally, every starting letter of every word that is in the `internalName` string should be capital, though that is not required.

Example: `WarpCannon`

* [`string`] `displayName` is the name that appears in the PDA. This should be formatted with spaces, capital letters, hyphensc, etc.

Example: `Warp Cannon`

* [`string`] `tooltip` is the string that is displayed whenever you hover over the item in the PDA. This can be formatted with special characters, and should be rather long and descriptive, but not too long.

Example: `The Warp Cannon is a tool that allows you to warp 30 meters using Warper technology`

* [`bool`] `unlockAtStart` is a boolean value that defaults to `true`. It determines whether the item should be unlocked when the game starts, this meaning that it can be crafted right off the bat

Example: `true`

* [`Atlas.Sprite`] `sprite` is an optional parameter which, when set correctly, offers the item an image/sprite when seen in the inventory. An `Atlas.Sprite` can be obtained by calling `SpriteManager.Get(TechType)`

Example: `SpriteManager.Get(TechType.PropulsionCannon)`

From this line below, it's work in progress (I haven't touched anything below except for a few lines)
***

### Usage
Using this knowledge, if we want to add a pistol to the game, we could do this:

```csharp
TechTypePatcher.AddTechType("Pistol", "X12-Pistol", "A close-range weapon that does not work underwater, thus should not be in the game");
```
It is also ideal to store the returning `TechType` as it will be used later on in other methods, such as adding it to the Fabricator, adding its sprite, etc:
```csharp
var techType = TechTypePatcher.AddTechType("Pistol", "X12-Pistol", "A close-range weapon that does not work underwater, thus should not be in the game");
```
The entire method should look like this:
```csharp
public static void Patch()
{
    var techType = TechTypePatcher.AddTechType("Pistol", "X12-Pistol", "A close-range weapon that does not work underwater, thus should not be in the game");
}
```

Congratulations! You have successfully added a new item to the game!