<!--
@ ID: QuickStartGuide
-->
# SMLHelper 2.0 Quick Start Guide
***
If you just want to start exploring the code, try things out, and read the actual tutorials later, this is the page for you.
***
| Class | Access | Namespace | Summary |
| - | - | - | - |
|  |  |  |  |
| **TechTypeHandler** | static | SMLHelper.V2.Handlers | Adds/Edits items and configures all sorts of in-game settings for them |
| **SpriteHandler** | static | SMLHelper.V2.Handlers | Manages in-game sprites from both new and existing assets |
| **PrefabHandler** | static | SMLHelper.V2.Handlers | Registers your ModPrefab for your new items to the game world |
| **OptionsPanelHandler** | static | SMLHelper.V2.Handlers | Registers your ModOptions for handling mod configs in game's pause menu |
| **LanguageHandler** | static | SMLHelper.V2.Handlers | Registers new keyed text entries |
| **KnownTechHandler** | static | SMLHelper.V2.Handlers | Configures how and when craftable items are unlocked |
| **CraftTreeHandler** | static | SMLHelper.V2.Handlers | Edit crafting trees or create new ones |
| **CraftDataHandler** | static | SMLHelper.V2.Handlers | Sets recipes and other properties that involved with new item instances |
| **BioReactorHandler** | static |  SMLHelper.V2.Handlers | Sets energy outputs of items in the Bioreactor |
|  |  |  |
| **TechData** | new |  SMLHelper.V2.Crafting | Represents an in-game crafting recipe  |
| **ModCraftTreeNode** | instance |  SMLHelper.V2.Crafting | Starts a new custom craft tree when created from CraftTreeHandler |
|  |  |  |
| **ModPrefab** | inherit |  SMLHelper.V2.Assets | Inherit this and pass it to the PrefabHandler to add your own Unity Prefabs  |
|  |  |  |
| **ModOptions** | inherit |  SMLHelper.V2.Options | Inherit this and pass it to the OptionsPanelHandler to add your in-game options  |
|  |  |  |
| **ReflectionHelper** | static |  SMLHelper.V2.Utility | Provides extension methods for simple Reflection calls |
| **ImageUtils** | static |  SMLHelper.V2.Utility | Loads external images into Unity formats |
| **SaveUtils** | static |  SMLHelper.V2.Utility | Provides save game directory paths |
| **PatchUtils** | static |  SMLHelper.V2.Utility | Manual patching of any List and Dictionary you point it to |