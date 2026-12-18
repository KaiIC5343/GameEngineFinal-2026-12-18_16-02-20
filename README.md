Game Engine Final\

What was Done:\
Singleton:\
I created a GameManager using the Singleton design pattern. This game manager will check if another game manager exists in the instance and if so will destroy itself. Otherwise it sets itself as the game manager for the instance. This was done to ensure that only one game manager will exist at a time as only one is required and this will help optimize the project\
Factory:\
I used the factory design pattern for enemy spawning. I created abstract parent classes for the enemy spawner and enemy classes. This allowed me to create derived classes for each of the enemy types for both the enemies and spawners. When the game manager calls to spawn enemies it does not know what is being spawned. This is decoupling the spawning call from the object that knows what is being spawned. This keeps the spawning adaptive.
