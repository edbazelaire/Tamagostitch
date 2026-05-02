# Kitchen UI Tasks for Unity AI

This document lists scene/UI actions that should be done in the Unity Editor. The code now auto-resolves most references by GameObject name, so keep the names below exact.

## Active Controller

- Scene: `Assets/Scenes/KitchenScene.unity`
- Active script: `Assets/Scripts/Minigames/KitchenController.cs`
- Keep `KitchenController` attached to the existing `KitchenController` GameObject.
- Do not add or use the deleted legacy `CookingMiniGame` script.

## Required Scene Objects

`KitchenController` searches these objects at runtime:

- `Bol`: must have `SpriteRenderer` and `Button`.
- `Ingredients`: parent object containing one direct child per ingredient.
- `UIOverlay`: must have `Canvas` and `RectTransform`.
- `UIOverlay/RecipeBookButton`: opens/closes the recipe book.
- `UIOverlay/ReadyButton`: starts the stirring phase.
- `UIOverlay/GiveButton`: confirms the cooked food and returns to `MainScene`.
- `UIOverlay/InstructionLabel`: kept in the scene for wiring compatibility, but hidden at runtime.
- `UIOverlay/BookPanel`: recipe book root panel.

## Ingredient Children

Under `Ingredients`, each child must have:

- `SpriteRenderer`
- `Button`
- Existing world position/scale for layout

Required child names:

- `oeuf`
- `farine`
- `beurre`
- `sucre`
- `lait`
- `chocolat`
- `fraise`
- `miel`
- `vanille`
- `Creme`
- `oignon`
- `carotte`
- `Tomate`
- `ail`
- `champignon`
- `citron`
- `fromage`
- `Piment`
- `savon`
- `caca`
- `poisson_pourri`

## Recipe Book

Expected hierarchy:

- `UIOverlay/BookPanel`
- `UIOverlay/BookPanel/BookCloseButton`
- `UIOverlay/BookPanel/LeftPage/RecipeName`
- `UIOverlay/BookPanel/LeftPage/CakeImage`
- `UIOverlay/BookPanel/RightPage/StepsContent`
- `UIOverlay/BookPanel/PrevPageButton`
- `UIOverlay/BookPanel/NextPageButton`

Actions:

- Set `BookPanel` to cover the screen behind the book pages.
- Add/keep an `Image` on `BookPanel` with black color and alpha around `0.55`. The code also enforces this at runtime.
- Add/keep a `Button` on `BookPanel`. The code wires it to close the book when the dark backdrop is clicked.
- Make sure page buttons and close button are visually above the backdrop so they remain clickable.

## Decoration Scroller

The code builds `DecoPanel` dynamically during the decoration phase:

- `DecoPanel`
- `DecoPanel/Viewport`
- `DecoPanel/Viewport/Content`

Runtime settings enforced by code:

- `Viewport.Image.color.a = 1`
- `Viewport.Mask.showMaskGraphic = false`
- `Content.GridLayoutGroup.constraint = Flexible`
- `Content.ContentSizeFitter.verticalFit = PreferredSize`

If the Unity AI replaces this with a handmade scroller, keep the same settings and object names.

## Main Scene Food Handoff

When `GiveButton` is clicked, `KitchenController` calls:

- `TamagotchiManager.ApplyCookedFood(KitchenCookResult result)`

The result is stored as pending data:

- `TamagotchiManager.HasPendingCookedFood`
- `TamagotchiManager.TryConsumePendingCookedFood(out KitchenCookResult result)`
- `TamagotchiManager.OnCookedFoodResolved`

Implemented in `UIManager` + `FluffPetting`:

- `MainScene` consumes pending cooked food and animates delivery toward Fluff.
- Good food plays happy/eating feedback.
- Bad food plays angry feedback and blocks petting until the next successful cooked meal.
- `SpicySmoke`, `Puke`, and `SoapBubbles` each trigger distinct visual feedback.

## Text Cleanup

- Do not add visible tutorial/commentary text in Kitchen.
- Keep recipe names and ingredient amounts inside the recipe book.
- Keep buttons readable if needed, but avoid messages like "choose a recipe" or "tadaa".
