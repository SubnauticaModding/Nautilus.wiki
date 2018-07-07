<!--
@ ID: OLDAddCraftAbles
-->

# WARNING
**THE DOCUMENTATION HERE IS OLD AND WILL NO LONGER BE VALID IN THE 2.0 VERSION OF SMLHELPER!**

# How does the game handle crafting?
The game does not handle all the crafting in a single file. In fact, there are multiple files that work together to support the game's crafting system. For e.g., the `CraftData` class mostly all of the ingredient-handling, (among other things), and the `CraftTree` class handles where they will be displayed, i.e. either in the Fabricator, the Workbench, etc, as well as defining their categories. These are also hard-coded, like `TechType`s, so editing them just by accessing their class is not possible. However, SMLHelper does have 2 classes that do exactly this: `CraftDataPatcher` and `CraftTreePatcher`.

# How does one add a new craftable?
First, you will need to define the ingredients. Subnautica uses a private class for that, known as `TechData`. Since it's private, we can't create a new instance of that class easily. But, Oasis has a helper class for that known as `TechDataHelper`. Create a new instance of that class and edit all of the fields to your liking! <br />

The most important fields are `_craftAmount`, `_ingredients` and `_techType`. <br />
`_craftAmount` is the amount of items that will be crafted. For e.g., the value for Titanium is 4 (as 1 Metal Salvage gives you 4 Titanium) <br />
`_ingredients` is a `List` of `IngredientHelper`s (also another helper class) that define its ingredients. <br />
`_techType` is the `TechType` that `TechData` instance is linked to. <br />

At the end you should have something like this:
```csharp
var techData = new TechDataHelper();
techData._craftAmount = 1;
techData._ingredients = new List<IngredientHelper>(); // probably not neccessary but I'm paranoid
techData._ingredients.Add(new IngredientHelper(TechType.Titanium, 5);
techData._techType = techType; // where techType is the TechType you added in the last tut. 
```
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
