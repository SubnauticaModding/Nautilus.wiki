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

* `[int] craftAmount` is the number of items to result from this recipe. It can be anywhere from `Int32.MaxValue` (which is `2147483647`), all the way to `0`, making a recipe with no resulting items (You can use this in conjunction with `LinkedItems` to make multiple recipes for one item. For that, look [here](https://github.com/ahk1221/SMLHelper/wiki/Adding-custom-recipes#adding-multiple-recipes-to-an-item))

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

* `[List<TechType>] LinkedItems` is a `List` of `TechType` values. These items will be received alongside the resulting item, when the player crafts it. This is optional, and can be omitted. You can also use custom items (You can use this in conjunction with `craftAmount` to make multiple recipes for one item. For that, look [here](https://github.com/ahk1221/SMLHelper/wiki/Adding-custom-recipes#adding-multiple-recipes-to-an-item))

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

Then all you need to do is add it to the craft tree. There are multiple ways of doing this, but this is the easiest one:

```csharp
CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, techType, "Personal", "Tools");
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
CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, techType, "Resources", "AdvancedMaterials");
```

Congratulations! If everything went right, you should have it appear in your fabricator of choice!

(By the way, there is already a Deconstruct Fire Extinguishers mod made by AlexejheroYTB. Check it out [here](https://www.nexusmods.com/subnautica/mods/103))