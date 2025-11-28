# Exercise 1: Timing Application

100 runs each test

---------------------------------------
Number of Fireworks: 50

Average Debug Time(ms): 25.92ms
Average Release Time(ms): 7.32ms
---------------------------------------
Number of Fireworks: 100

Average Debug Time(ms): 48.78ms
Average Release Time(ms): 12.87ms
---------------------------------------
Number of Fireworks: 500

Average Debug Time(ms): 282.34ms
Average Release Time(ms): 80.34ms

## 2. How are the times different between debug and release?

Release times are much shorter than Debug times, since Release gets rid of a lot of tools Debug has that we don't want to ship to clients. It also performs better optimization, so both of these things lead to faster times.

## 3. Explain the trend you see with the time and change in the number of fireworks.

The higher the amount of fireworks, the longer it takes for each firework to be done. This increase is linear, 100 fireworks take twice as long to be complete compared to 50 fireworks, since the simulation has to process double the amount of objects. 

## 4. Describe how you would benchmark other types of fireworks

For the shape fireworks, I would choose one shape and only create fireworks of that shape, since we want the parameters to be consistent for each loop in order to have controlled results. As for the regular firework, I would probably have to edit the lifespan in ExplosionPattern, since right now it is random, which might affect the timing of the simulation. I would have to change it to return a constant value. 