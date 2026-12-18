Game Engine Final

What was Done:\
Singleton:\
I created a GameManager using the Singleton design pattern. This game manager will check if another game manager exists in the instance and if so will destroy itself. Otherwise it sets itself as the game manager for the instance. This was done to ensure that only one game manager will exist at a time as only one is required and this will help optimize the project\
Factory:\
I used the factory design pattern for enemy spawning. I created abstract parent classes for the enemy spawner and enemy classes. This allowed me to create derived classes for each of the enemy types for both the enemies and spawners. When the game manager calls to spawn enemies it does not know what is being spawned. This is decoupling the spawning call from the object that knows what is being spawned. This keeps the spawning adaptive.\
Observer:\
I attempted to implement observer pattern with a health UI where the observer pattern would listen for a player health update from the player controller before running the function to update the ui but this was not completed in time. This was to prevent the UI from running it's update function when it was not necessary\
Dirty Flag.\
I implemented dirty flag on the score ui so that the score ui would not run the update command if the score had not actually changed.\
The base player movement was taken from https://www.kodeco.com/21535339-unity-tutorial-how-to-make-a-game-like-space-invaders/page/4\
The base for the implementations was based on past code that I had made while practicing for the exam./
