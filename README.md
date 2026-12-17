## Unity-item-queue-system
### Synopsis
Simple C# system I developed to queue state transitions in my Unity project. While basic this fixed a real problem I had in my video game.
<br>
### Overview
`QueueState` is the brain of this system. Once a action is called ( Check the `QueueStateExample` for a example ), It searches for all scripts that implement the `IHandItem` interface. It uses that interface to check if the item is active. if a item is active, it puts it away. The IEnumerator will yield until the putt away method is over. After the time is up it calls the original queued action, and once the new item is equiped, a new queue can be added.
<br>
### File structure 
- IHandItem: Interface you include on all scripts on objects that can be put in a hand
- QueueState: Main queuing script to search for items, put them away, and pull out new ones
- QueueStateExample: Example of how to use this system
<br>
### The process
Before I had implemented this, the player could not grab a item without first emptying their hand. I decided that the ability to have their hand emptied automatically would better user experience. I first needed to make my actions take place over time, so I researched the ienumerator. After I had this I needed a list of all items and if they are active, which is where I learned more about interfaces. When I implemented the interface I now had access to a bool showing if the item was active and the means to disable it, so the rest just fell in place.
<br>
### What I learned
- ieumerators
- interfaces
- find all instances of a interface
- animation timing
