# Script Overview

The script is divided into 2 main events, 2 async methods, a click count and an enum for control the holding state

## Events

### OnPointerDown
Notifies whenever the mouse pressed the button, this event only has to notify the WaitForHold method as we just want to know if is going to be classified on the click/double click section or just on the hold section

### OnPointerUp
Notifies whenever the mouse releases the button. If the WaitForHold method was running for long enough, its state will be Held which classifies the event as a held button. If not, it increments the click count and triggers the WaitForDoubleClick async method.

## Async Methods

### WaitForHold
Waits for the duration of holdThreshold. If the user releases before the time is up, the cancellation token stops the method from doing anything. If the full time passes, it sets its state to Held, which OnPointerUp will use to classify the interaction as a hold.

### WaitForDoubleClick
Waits for the duration of doubleClickDelay to see if a second click arrives. At the end of the wait it checks clickCount: if it's 2 or more it logs a double click, if it's still 1 it logs a single click and in both cases the clickCount resets to 0 for the next interaction.

**Note:** the hold threshold is set on 0.4 seconds and the double click on 0.25 but you can change them through the inspector