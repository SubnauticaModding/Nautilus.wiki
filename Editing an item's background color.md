<!--
@ ID: EditBackgroundColor
@ Category: Basic
-->

## How does the game handle background colors?
The game has a built-in enum called `BackgroundType`, which sits in the `CraftData` class. The possible values for this enum are listed below.

```csharp
public enum BackgroundType
{
    Normal,
    Blueprint,
    PlantWater,
    PlantWaterSeed,
    PlantAir,
    PlantAirSeed,
    ExosuitArm
}
```

The `BackgroundType` enum has multiple values which are almost the same, and it can get confusing. 

Fortunately, SMLHelper has simplified things, so you can now use the `BackgroundColor` enum, sitting in the `CraftDataHandler` class. The possible values for this enum are listed below.

```csharp
public enum BackgroundColor
{
    Normal,
    Purple,
    Green
}
```

## How can I change an item's background?
To edit an item's background type, you need to call the `CraftDataHandler.EditBackgroundColor()` method sitting in the `SMLHelper.V2.Handlers` namespace

### Overloads
There are two overloads for this method:

```csharp
CraftDataHandler.EditBackgroundColor([TechType] techType, [CraftDataHandler.BackgroundColor] backgroundColor);
CraftDataHandler.EditBackgroundColor([TechType] techType, [CraftData.BackgroundType] backgroundColor);
```

### Parameters

* `[TechType] techType` is the item that you want to modify the background color for. This can be both an existing and a custom item.

Example: `TechType.Titanium`

* `[CraftDataHandler.BackgroundColor] backgroundColor` is the background color to set for the item.

Example: `CraftDataHandler.BackgroundColor.Green`

* `[CraftData.BackgroundType] backgroundColor` is the background color to set for the item.

Example: `CraftData.BackgroundType.PlantAirSeed`

### Usage
Using this knowledge, if we wanted to make the background color for titanium green, we could do this:

```csharp
CraftDataHandler.EditBackgroundColor(TechType.Titanium, BackgroundColor.Green);
```

Congratulations! Now you can easily spot titanium in your inventory!