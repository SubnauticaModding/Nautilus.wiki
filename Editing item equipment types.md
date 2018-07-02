## What are equipment types?
`EquipmentType` is an enum that handles special items. The possible values for this enum are listed below.

```csharp
public enum EquipmentType
{
    None = 0, // Normal item
    Hand = 1, // The item can be equipped in the Hand slot
    Head = 2, // The item can be equipped in the Head slot
    Body = 3, // The item can be equipped in the Body slot
    Gloves = 4, // The item can be equipped in the Gloves slot
    Foots = 5, // The item can be equipped in the Feet slot
    Tank = 6, // The item can be equipped in the Oxygen Tank slot
    Chip = 7, // The item can be equipped in the Chip slots
    CyclopsModule = 8, // The item can be equipped in the Cyclops as an upgrade module
    VehicleModule = 9, // The item can be equipped both in the Seamoth and in the Prawn Suit as an upgrade module
    NuclearReactor = 10, // The item can be used in a Nuclear Reactor
    BatteryCharger = 11, // When batteries are thrown in it, they get charged (for buildables)
    PowerCellCharger = 12, // When power cells are thrown in it, they get charged (for buildables)
    SeamothModule = 13, // The item can be equipped in the Seamoth as an upgrade module
    ExosuitModule = 14, // The item can be equipped in the Prawn Suit as an upgrade module
    ExosuitArm = 15, // The item can be equipped in the Prawn Suit as an arm
    DecoySlot = 16 // Possibly for the decoy tube thing in the cyclops (need actual name)
}
```

## How can edit an item's equipment type?
To edit an item's equipment type, you need to call the `CraftDataHandler.EditEquipmentType()` method sitting in the `SMLHelper.V2.Handlers` namespace

### Overloads
There is only one overload for this method:

```csharp
CraftDataHandler.EditEquipmentType([TechType] techType, [EquipmentType] equipmentType);
```

### Parameters

* `[TechType] techType` is the item that you want to modify the equipment type for. This can be both an existing and a custom item.

Example: `TechType.Titanium`

* `[EquipmentType] equipmentType` is the equipment type to set for the item.

Example: `EquipmentType.Head`

### Usage
Using this knowledge, if we wanted to wear titanium on our head, we could do this:

```csharp
CraftDataHandler.EditEquipmentType(TechType.Titanium, EquipmentType.Head);
```

***

Warning: It is dangerous to edit equipment types for items that already have one, because they _might_ break!

Example: Don't edit the equipment type for the Radiation Helmet, because then you won't be able to wear it!

***

Congratulations! You have successfully made a titanium helmet! :P