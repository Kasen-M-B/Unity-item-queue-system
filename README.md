## Unity-item-queue-system
### Synopsis
Simple C# system I developed to queue state transitions in my Unity project. While basic this fixed a real problem I had in my video game.
<br>
### Overview
QueueState is the brain of this system. Once a action is called ( Check the QueueStateExample for how to do that ) It searches for all scripts that implement the IHandItem interface. It uses that interface to check if the item is active. if it is then it puts it away. The timer to know when the action is done is ienumerator itself. After the timer is up it calls the original queued action, once that is over the process can repeat.
<br>
### The process
Before I had implemented this, the user could not grab a item before first emptying their hand. I decided that the ability to have their hand emptied automatically, would increase the retention of my game. I had to first find out how to make my actions take place over time. I learned the ienumerator which vastly simplied my code. After I had this I needed a list of all items and if they are active, which is where I learned about interfaces. When I implemented the interface I now had a bool showing if the item was active and the means to disable it, so the rest just fell in place.
<br>
### What I learned
- ieumerators
- interfaces
- findby to find all interfaces
- timing so animations can finish before a new one is played
