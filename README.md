# COMP476-For-Valley
- Name: Charles Partous
- Student ID: 40175854
- Github Repo: https://github.com/wokidoo/COMP476-For-Valley

## AIAgent
Each AIAgent tracks its own next target, cover, and final destination. When in the movement state, the agent rotates towards its next target and moves forward. The agent also
avoids collision with other agents and covers by facing away from them before colliding. The force of the look away is dependent on how close the other agent or cover is. The closer they are, the stronger the AIAgent will turn away. 

Upon reaching a target (usually a cover), the agent enters the 'Cover' state until its movement is triggered again. When an agent goes from the cover state to the movement state, an algorithm is run that looks through all available covers in the scene that are currently unused, would bring the agent closer to the final destination, and are the shortest distance to the agent. Upon finding a cover, the agent will make it its target and move to place itself behind the next cover.

## AISquad
Each AISquad controls 6 AIAgents, allowing them to coordinate entering and leaving the cover and movement state. It also enforces a grouping force that makes each squad member face towards the squads centroid position. This makes it so that AIAgents when moving from cover to cover, travel close to each other. AIAgents that get closer to their target are not subject to this grouping force in order to allow AIAgents to select covers far from one another.

## Enemy
After placing the 12 covers, the game will begin and AISquads will gradually be added to the Valley, each trying to get their agents to reach the end of the valley. While this is happening, an enemy threat is firing projectiles from above at the end of the valley. The enemy targets the nearest AIAgent who are not in a cover state. If a projectile hits an agent, it dies and is removed from the game.

## Conclusion
If an agent is able to reach the end of the valley, the score is incremented and the game ends when all remaining agents have died or reached the end. The player score is then tallied and the player can try again.
