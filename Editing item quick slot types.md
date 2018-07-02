## Disclaimer
The examples depicted below will NOT work alone! You will need to use this in conjunction with [Editing item equipment types](https://github.com/ahk1221/SMLHelper/wiki/Editing-item-equipment-types) and other stuff to make it work. For info on how this can be used, look at [Adding custom upgrade modules (LINK MISSING)](#)

## What are quick slot types?
`QuickSlotType` is an enum that describes how an upgrade behaves in the quick slot bar. This only works with upgrades or items that have an `EquipmentType` equal to `CyclopsModule`, `VehicleModule`, `SeamothModule`, `ExosuitModule` and `ExosuitArm`. The possible values for this enum are listed below.

```csharp
public enum QuickSlotType
{
    None = 0, // ?
    Passive = 1, // The item doesn't have any user interaction on the quick slot bar
    Instant = 2, // ?
    Selectable = 3, // The item can be selected using the corresponding quick slot key, then activated by the use item key (usually one the mouse buttons)
    SelectableChargeable = 4, // ?
    Chargeable = 5, // ?
    Toggleable = 6 // The item is there to activate and deactivate an effect (Currently isn't used by any item still in the game)
}
```

## How can edit an item's quick slot type?
To edit an item's quick slot type, you need to call the `CraftDataHandler.EditQuickSlotType()` method sitting in the `SMLHelper.V2.Handlers` namespace

### Overloads
There is only one overload for this method:

```csharp
CraftDataHandler.EditQuickSlotType([TechType] techType, [QuickSlotType] quickSlotType);
```

### Parameters

* `[TechType] techType` is the item that you want to modify the quick slot type for. This can be both an existing and a custom item.

Example: `TechType.Titanium`

* `[QuickSlotType] quickSlotType` is the quick slot type to set for the item.

Example: `QuickSlotType.Passive`

### Usage
```csharp
CraftDataHandler.EditQuickSlotType(TechType.Titanium, QuickSlotType.Passive);
```

***

Warning: It is dangerous to edit quick slot types for items that already have one (upgrades), because they _might_ break!

Example: Don't edit the equipment type for the Depth Module Mk2, because then it won't have any passive effects and it will not work!

***