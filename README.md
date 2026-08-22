## Unity-item-queue-system
### Synopsis
Simple C# system I developed to queue state transitions in my Unity project. While basic this fixed a real problem I had in my video game.
<br>
### Overview
`QueueState` is the brain of this system. Once a action is called ( Check the `QueueStateExample` for a example ), It searches for all scripts that implement the `IHandItem` interface. It uses that interface to check if the item is active. if a item is active, it puts it away. The amount of time to know when the action is done is contained within the ienumerator itself. After the time is up it calls the original queued action, and once the new item is equiped, a new queue can be added.
<br>
### The process
Before I had implemented this, the player could not grab a item without first emptying their hand. I decided that the ability to have their hand emptied automatically would better user experience. I first needed to make my actions take place over time. I then learned about the ienumerator which vastly simplifed my code. After I had this I needed a list of all items and if they are active, which is where I learned about interfaces. When I implemented the interface I now had access to a bool showing if the item was active and the means to disable it, so the rest just fell in place.
<br>
### What I learned
- ieumerators
- interfaces
- find all instances of a interface
- timing so animations can finish before a new one is played
