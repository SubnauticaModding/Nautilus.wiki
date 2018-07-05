<!--
@ ID: OLDAddTabs
-->

# WARNING
**THE DOCUMENTATION HERE IS OLD AND WILL NO LONGER BE VALID IN THE 2.0 VERSION OF SMLHELPER!**

You can use the normal tabs in the crafters for your custom craft-ables, but sometimes, you need to add in your own tabs... Luckily, SMLHelper allows you to do just that in just 2 lines of code!

# How do I add my own tab to a crafter?
There are four main paramters of the `CustomCraftTab` class you need to think about:<br />

**path**
The path defines where your new tab will be. For e.g., if you want to add a Tab `Test` underneath the Resources tab in the Fabricator, the path would be: `Resources/Test`.

**name**
This is the name of the tab, which will appear when you hover over it using the mouse.

**scheme**
This defines in which Crafter the tab will be in (Fabricator, Workbench, SeamothUpgrades (which is Vehicle Upgrades Fabricator), etc).

**sprite**
This is the sprite that will be shown on the tab. You can refer to the `Adding custom icons` page to get to know how to manipulate sprites using Unity. Just don't add it to the `CustomSpriteHandler` at the end, since the `CustomCraftTab` takes care of that for us!

At the end, this is what'll you have:
```csharp
CraftTreePatcher.customTabs.Add(new CustomCraftTab("Resources/Test", "Test Tab!", CraftScheme.Fabricator, sprite);
```

In order to use it for your own items, all you have to do is just use that path:
```csharp
CraftTreePatcher.customNodes.Add(new CustomCraftNode(techType, CraftScheme.Fabricator, "Resources/Test/WarpCannon"));
```
Congratulations! You added in a new tab for SN!
