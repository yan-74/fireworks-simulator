# Fireworks

## How to build and run code on the terminal:

Clone this repo using either HTTPS or SSH

If you don't have dotnet, download dotnet 8.0 

Also install the Monogame framework / templates using: dotnet new install MonoGame.Templates.CSharp::3.8.4

Either: 

Cd into the repository and open FireworksSimulator.sln in Visual Studio,
set FireworksSimulator as the startup project and run with f5

or

Cd into the repository and build project using dotnet build FireworksSimulator.sln,
then run it by typing dotnet run --project FireworksSimulator

## Launching the application:

- Go to pipelines for the GitLab repo and click on build-release

- On the right, click the download button and artifacts zip file will download

- Unzip the file, then extract the contents of game.tar by going into a terminal and typing: tar -xvf game.tar

- Double click FireworksSimulator.exe to start the application

## Using the Simulator:

- Press the Space key to launch a firework in a random position

- Press the R key to launch a firework in the shape of a square

- Press the C key to launch a firework in the shape of a circle

- Press the H key to launch a firework in the shape of a parallelogram

- Press the L key to launch a firework display

## Activating Shooting Mode:

- Press the Enter Key to enter shooting mode, press Enter again to exit

- Inside Shooting mode, pressing Space will shoot a firework from the middle of the screen

- The trajectory shows the path that the firework will take

- Use the left and right arrow keys to control the horizontal velocity of the firework

- Scroll up with the mouse to increase the vertical velocity of the firework, scroll down to decrease