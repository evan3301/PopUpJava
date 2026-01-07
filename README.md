<h1> How this works: </h1>
Build the game environment in Unity (you can import assets that we were given to use them)
To attach code to objects in unity, you have to create the file in rider, and then select it add it as a component to the object.

<h1>For example:</h1>
Assets/Features/Demo/DemoBootstrapper.cs is attached to the "Run Code" button. -> code from text box to Assets/Codebase/Core/Execution/SimpleCompiler.cs -> Sends either error message if code is wrong, or sends Instructions to Assets/Codebase/Features/GameObjectsRuntime/RuntimeObjectController.cs (which is attached to the cat object in Unity) -> Cat moves



<h1>Needs to be completed by 10th:</h1>
For creating "Levels", I am thinking a good basic level would be getting the cat to jump across a river and reach a certain place (a house, a bed, foodbowl, etc...). 
So we would attach a c# file to the the "Terrain" object to send success indicator when cat object reaches the correct position. The indicator could go to another C# file which shows a completion screen with options to replay or go to next level or something.

<h3>The demo i built is called 10_Demo, at Assets/Codebase/Scenes</h3>
