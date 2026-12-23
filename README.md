# C50-GSatTue-OOP05 - Smart Delivery Management System

Assignment 05 build, extending the Assignment 04 project. Nothing from Assignment 04 was removed.

Run: `dotnet run --project C50-GSatTue-OOP05`

## Part 01 - Theoretical Questions
All answers are written as comments in `C50-GSatTue-OOP05/Program.cs` inside `#region Part 01 - Theoretical Questions` (Q1 a-c, Q2 a-e, Q3 a-d, Q4 a-d, Q5 a-d), the same way they were written in Assignment 04.

## Part 02 - Requirement map

| # | Requirement | Where |
|---|---|---|
| 1 | `Shipment CopyShipment()` | `Shipment.cs` - returns an independent copy; Main shows `shipment2 = shipment1` gives `Same Object : True` and `CopyShipment()` gives `Same Object : False` |
| 2 | `Shipment ShallowCopy()` with `MemberwiseClone()` | `Shipment.cs`; Main shows the copy is a different object (`Same Shipment Object : False`) but shares the address (`Same DeliveryAddress Object : True`), and changing the copied address changes the original |
| 3 | `Shipment DeepCopy()` | `Shipment.cs` - new Shipment object plus a new `DeliveryAddress`; changing the copied address leaves the original unchanged, `Same DeliveryAddress Object : False` |
| 4 | Static field `TotalShipmentsCreated` | `Shipment.cs` - incremented in the Shipment constructor, shared by all shipments |
| 5 | Static constructor | `Shipment.cs` - initializes the counter and prints `Shipment System Initialized` once, before the first shipment is created |
| 6 | `static int GetTotalShipmentsCreated()` | `Shipment.cs`; called as `Shipment.GetTotalShipmentsCreated()` in Main without creating an object |
| 7 | Static class `DeliveryUtilities` | `DeliveryUtilities.cs` - `PrintSeparator()` and `PrintSystemTitle()`, used in Main instead of repeating the separator and title code |
| 8 | Static class `ShipmentExtensions` | `ShipmentExtensions.cs` - `GetSummary(this Shipment)` gives `SH001 | Standard | 3 KG | In Transit`; `IsDelivered(this Shipment)` is true only for `Delivered` |
| 9 | Partial `Shipment` class | `Shipment.cs` (main members, constructor, `EstimatedCost`, `PrintShipment`) and `Shipment.Tracking.cs` (`TrackingStatus`, `GetTrackingStatus()`, `UpdateTrackingStatus()`) |
| 10 | Partial method | declared in `Shipment.Tracking.cs`, implemented in `Shipment.Notifications.cs`, called from `UpdateTrackingStatus()`; prints `Tracking status changed to: Out For Delivery` |
| 11 | Assignment 04 still works | Main's last section runs the delivery center, the indexers, tracking statuses, insurance, `ITrackable`/`IInsurable` arrays and `DeliveryHelper` exactly as before |

## One deliberate change from Assignment 04

`DeliveryAddress` is now a `class` instead of a `struct`. Requirements 2 and 3 need the original and the copy to either share or not share the same `DeliveryAddress` object (`Same DeliveryAddress Object : True / False`), and reference identity only exists for reference types. All its members, validation and `GetFullAddress()` are unchanged, so the rest of the project behaves as before.

`DeepCopy()` clones the shipment with `MemberwiseClone()` and then replaces the `DeliveryAddress` with a new object, which is what makes the deep copy independent of the original.

The tracking status of each shipment is now a short value (`In Transit`, `Out For Delivery`, `Delivered`), set in its constructor and held in the partial class, because requirements 8 and 10 and the assignment's Expected Output use those values (`SH001 | Standard | 3 KG | In Transit`, `Tracking status changed to: Out For Delivery`). `DeliveryCenter.PrintTrackingStatuses()` prints the same status through the `ITrackable` interface as before.

## Console output

`expected-output.txt` in this folder is the real output of `dotnet run`, for comparison with the Expected Output in the assignment PDF.
