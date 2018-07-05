<!--
@ ID: OLDAddItems
-->

# WARNING
**THE DOCUMENTATION HERE IS OLD AND WILL NO LONGER BE VALID IN THE 2.0 VERSION OF SMLHELPER!**

# How does the game handle items?
The game has a built-in Enum: `TechType`. It contains nearly all of the objects in the game (excluding terrain, of course), such as items, or even creatures. The only problem is: you can't edit that Enum. You can, by using dnSpy, but then you would have no way of distributing the new DLL (as it is against the ToS). Luckily, SMLHelper has a handy-dandy class allowing you to easily add new items!

# How do I add my own items?
One thing to note is: nearly ALL of your setup code should be in your QMods patch method. 
So, how do I add my own items? Its easy. All you have to do, is call `TechTypePatcher.AddTechType()`, passing in the correct parameters. We'll discuss these parameters here.

`TechTypePatcher.AddTechType()` takes 3 parameters: `name`, `languageName`, and `languageTooltip`.
Let's take them one-by-one.

### name
`name` is the **internal** name of the TechType! This is **NOT** the name that will appear in-game, in the PDA! This is the same name that can be used for parsing TechTypes (`Enum.Parse`), as well as the string that is returned when ToString is called (`Enum.ToString`). Also, it should **NOT** have any spaces or other special characters (like `.`, `,` or `-`) in it! Ideally, every starting letter of every word that is in the `name` string should be capital, though that is not required.
An example for a `name` parameter is `"WarpCannon"`.

### languageName
`languageName` is, as the name suggests, the name or string that appears in the PDA, or anywhere else, for that matter. This should be formatted with spaces, capital letters, or hyphens, etc.
An example for a `languageName` is `"Warp Cannon"`.

### languageTooltip
`languageTooltip` is the string that is displayed when you hover over the item in the PDA. This should also be formatter, and should be rather long and descriptive, but not too long. 
An example for a `languageTooltip` is `"The Warp Cannon is a tool that allows you to warp 30 meters using Warper technology"`.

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
