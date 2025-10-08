This is a small project I made in order to understand neural networks.
I created an AI that is capable of learning a small race track by only getting the distance values to the walls in all directions as input.
The AI does not know what the track looks like.

The self-learning works by giving the AI a score based on how far it got on the track. The AIs with the highest scores get repopulated with mutations into the next generation until the learning is stopped.
Only AIs that performed better than their previous best generation are saved.

To define the training settings, change the values of the Scriptable Object in the Resources folder.
To start the training, go into Play Mode, select the "AICreator" GameObject, right-click on the Create AI Player component, and choose the option "Start AI Spawning."

In the "brainCreator" GameObject, you can set the base brain that will be used as the starting AI for all created AIs to evolve from.
