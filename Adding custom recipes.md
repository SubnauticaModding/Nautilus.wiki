## How does the game handle crafting?
The game does not handle all of the crafting in a single class. In fact, there are multiple classes that work together to support the game's crafting system. For e.g., the `CraftData` class does all of the ingredient-handling (among other things), and the `CraftTree` class handles where they will be displayed, i.e. either in the Fabricator, the Workbench, etc, as well as defining their categories. These are also hard-coded, like `TechType`s, so editing them just by accessing their class is not possible. However, SMLHelper does have 2 classes that do exactly this: `CraftDataHandler` and `CraftTreePatcher`.

## How can I add a new recipe?
First, you will need to define the `TechData`.

`TechData` is a class in the `SMLHelper.V2.Crafting` namespace, which you can use with the `new` keyword

Example:

```csharp
var techData = new TechData()
{

}
```

### Properties and fields
`TechData` has one property and two fields, which we'll discuss in this guide.

* `[int] craftAmount` is the number of items to result from this recipe. It can be anywhere from `Int32.MaxValue` (which is `2147483647`), all the way to `0`, making a recipe with no resulting items (You can use this in conjunction with `LinkedItems` to make multiple recipes for one item)

Example: `craftAmount = 1`

* `[List<Ingredient>] Ingredients` is a `List` of `Ingredient` classes, which are also located in the `SMLHelper.V2.Crafting` namespace. These items will be needed to craft the resulting item. An ingredient class can be initialized with the `new` keyword, and takes in a `TechType` for the item and an `amount` for the amount needed. You can also use custom items.

Example:
 
```csharp
Ingredients = new List<Ingredient>()
{
    new Ingredient(WarpBattery, 1),
    new Ingredient(TechType.AdvancedWiringKit, 1),
    new Ingredient(TechType.Magnetite, 1),
    new Ingredient(TechType.Kyanite, 1)
}
```

where `WarpBattery` is:
`TechTypeHandler.AddTechType("WarpBattery", "Warp Battery", "A battery that powers Warp Cannons.");`

* `[List<TechType>] LinkedItems` is a `List` of `TechType` values. These items will be received alongside the resulting item, when the player crafts it. This is optional, and can be omitted. You can also use custom items

### Usage
In the end, you should have something like this:

```csharp
var techData = new TechData()
{
    craftAmount = 1,
    Ingredients = new List<Ingredient>()
    {
        new Ingredient(WarpBattery, 1),
        new Ingredient(TechType.AdvancedWiringKit, 1),
        new Ingredient(TechType.Magnetite, 1),
        new Ingredient(TechType.Kyanite, 1)
    }
}
```

Then, you need to link the `TechData` to the `TechType` you want to be the resulting item (this must be an item that does not have a recipe already)

```csharp
CraftDataHandler.AddTechData(techType, techData);
```

Then all you need to do is add it to the craft tree!

```csharp
<to be done, method might be renamed>
```

#### Adding multiple recipes to an item
Subnautica doesn't support multiple recipes for a single item, but there is an easy way to work around this. In the following example, I will show you how to add another recipe for Titanium, by turning one Fire Extinguisher into two Titanium. (Titanium already has a recipe from Scrap Metal)

First of all, you need to add a new item, as described in [Adding custom items](https://github.com/ahk1221/SMLHelper/wiki/Adding-custom-items) guide. The `displayName` and `tooltip` parameters are the ones that will show when hovering over the recipe

```csharp
var techType = TechTypeHandler.AddTechType("DeconstructFireExtinguisherDUMMY", "Deconstruct Fire Extinguisher", "Turn one fire extinguisher into two titanium");
```

Then, you can define the `TechData`. The `craftAmount` should be set to `0`, and `LinkedItems` should contain the item(s) you want to result from this recipe.

```csharp
var techData = new TechData()
{
    craftAmount = 0,
    Ingredients = new List<Ingredient>()
    {
        new Ingredient(TechType.FireExtinguisher, 1)
    }
    LinkedItems = new List<TechType>()
    {
        TechType.Titanium,
        TechType.Titanium
    }
}
```

Then, you need to link the `TechData` to the `TechType` you just created

```csharp
CraftDataHandler.AddTechData(techType, techData);
```

Then all you need to do is add it to the craft tree!

```csharp
<to be done, method might be renamed>
```

New
***
Old

Once you have set all of these values, you can finally add them to the `CraftDataPatcher` dictionary:
```csharp
CraftDataPatcher.customTechData.Add(techType, techData);
```
Congratulations, you have defined the ingredients! But you're not done yet! You still have the `CraftTree` patching left to do! Luckily, that is very easy to do. But it can be hard to new-comers. The first thing you will have to do is open dnSpy, go to Assembly-CSharp -> CraftTree.cs and look where you want to add your new item. First, you'll need to choose in what crafter you'll add it (Fabricator, Workbench, or any other). Then, you will need to choose where, in that crafter, you'll add it. This can be in Electronics, AdvancedMaterials, wherever. For the purposes of this tutorial, I will add it to BasicMaterials:

![](https://imgur.com/wPboAVL.png)
Alright, now we know where we'll add it. Now we need to formulate the **path**. From the above photo, we can see the path is `Resources/BasicMaterials`. At the end, we also need to add our TechType `name` (remember that? last tutorial), so at the end the path is `Resources/BasicMaterials/WarpCannon` (if your TechType name was WarpCannon). <br />
Great, now we have out path too! Now we can easily add it to the Dictionary of `customCraftNodes`:
```csharp
CraftTreePatcher.customNodes.Add(new CustomCraftNode(techType, CraftScheme.Fabricator, "Resources/BasicMaterials/WarpCannon"));
```
Congratulations! If everything went right, you should have it appear on your Fabricator!