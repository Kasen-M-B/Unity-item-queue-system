# 🎮 Unity-item-queue-system

![C#](https://img.shields.io/badge/C%23-239120.svg?style=flat&logo=csharp&logoColor=white)
![Unity](https://img.shields.io/badge/Unity-000000.svg?style=flat&logo=unity&logoColor=white)

Simple C# system I developed to queue state transitions in my Unity project. While basic this fixed a real problem I had in my video game.

## 🔭 Overview
### Synopsis
`QueueState` is the brain of this system. Once a action is called (Check the `QueueStateExample` for a example), It searches for all scripts that implement the `IHandItem` interface. It uses that interface to check if the item is active. if a item is active, it puts it away. The IEnumerator will yield until the put away method is over. After the time is up for all classes it calls the original queued action, and once the new item is equipped, a new queue can be added (Only one at a time).

### Skills used
- ieumerators (for coroutines)
- interfaces
- find all instances of a interface
- animation timing

### Files 
`IHandItem`: Interface you include on all classes of items that can be put in a hand.\
`QueueState`: Main queuing class to search for items, put them away, and pull out new ones.\
`QueueStateExample`: Example of how to use this system.

## 🤔 The why
Before I had implemented this, the player could not grab a item without first emptying their hand. I decided that the ability to have their hand emptied automatically would better user experience. I first needed to make my actions take place over time, so I researched the ienumerator for coroutines. After I had this I needed a list of all items and if they are active, which is where I learned more about interfaces. When I implemented the interface I now had access to a bool showing if the item was active and the means to disable it, so the rest just fell in place.
