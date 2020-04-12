> This page assumes you have at least glanced through the [Adding items](https://github.com/SMLHelper/SMLHelper/wiki/Adding-items) page.  
> If you've looking through all that and asked yourself "_How am I going to remember all that every time I want to add an item?_" then this section is for you.

As of version **2.0.4**, a new set of classes was added to the `SMLHelper.V2.Assets` namespace.  
These classes were created to greatly simplify the process of adding items into the game for all common use cases.  
Depending on the complexity of your item, you may need to include your own custom prefab handling.

**There are three classes you will want to know about**
* **Class:** [Spawnable](https://github.com/SMLHelper/SMLHelper/blob/2.x/SMLHelper/Assets/Spawnable.cs)  
  * Used for any item that can be spawned in the game and could be added to the player's inventory.
  * _Requires you to handle your own spawning._
* **Class:** [Buildable](https://github.com/SMLHelper/SMLHelper/blob/2.x/SMLHelper/Assets/Buildable.cs)
  * Used for items created using the Habitat Builder
* **Class:** [Craftable](https://github.com/SMLHelper/SMLHelper/blob/2.x/SMLHelper/Assets/Craftable.cs)
  * Used for items created using a fabricator
  * See also [Equipable](https://github.com/SubnauticaModding/SMLHelper/blob/master/SMLHelper/Assets/Equipable.cs) for equipment items

All these are `abstract` classes which all inherit from the [ModPrefab](https://github.com/SMLHelper/SMLHelper/blob/2.x/SMLHelper/Assets/ModPrefab.cs) class.  
What is special about them is that they offer additional `abstract` and `virtual` properties that will help guide you through all the requirements needed to get your item into the game without missing anything important.

All you do is inherit one of these classes and override as needed.  
The class you create will represent the modded prefab for the item in the game.

The Visual Studio/Intellisense documentation will guide you through what each of these `abstract` and `virtual` are for.

Once you are ready, just call the `Patch()` method on an instance of your class to get the ball rolling.  
These classes were design to handle all the core patching needed to get a modded item up and running.

Note that if you are creating an item an is intended to interact with other, existing items in the game, such as creating your own equipment, upgrade modules, batteries, and so on, then you will to include the necessary patches to make sure your item behaves as intended.