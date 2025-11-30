# Exercise 1: Timing Application

100 runs each test

---------------------------------------
Number of Fireworks: 10

BENCHMARK: 
Average Debug Time(ms): 3.18ms
Average Release Time(ms): 2.83ms

Parallelizing FireworksEnvironment.Update:
Average Debug Time(ms): 1.17ms
Average Release Time(ms): 1.29ms

Adding Finished Property:
Average Debug Time(ms): 2.86ms
Average Release Time(ms): 1.75ms

---------------------------------------
Number of Fireworks: 50

BENCHMARK: 
Average Debug Time(ms): 17.4ms
Average Release Time(ms): 3.88ms

Parallelizing FireworksEnvironment.Update:
Average Debug Time(ms): 4.86ms
Average Release Time(ms): 3.2ms

Adding Finished Property:
Average Debug Time(ms): 6.83ms
Average Release Time(ms): 2.49ms

---------------------------------------
Number of Fireworks: 100

BENCHMARK: 
Average Debug Time(ms): 36.78ms
Average Release Time(ms): 9.12ms

Parallelizing FireworksEnvironment.Update:
Average Debug Time(ms): 9.45ms
Average Release Time(ms): 4.96ms

Adding Finished Property:
Average Debug Time(ms): 13.08ms
Average Release Time(ms): 4.81ms

---------------------------------------
Number of Fireworks: 500

BENCHMARK: 
Average Debug Time(ms): 196.09ms
Average Release Time(ms): 68.73ms

Parallelizing FireworksEnvironment.Update:
Average Debug Time(ms): 76.81ms
Average Release Time(ms): 53.21ms

Adding Finished Property:
Average Debug Time(ms): 73.5ms
Average Release Time(ms): 43.13ms

---------------------------------------


## 2. How are the times different between debug and release?

Release times are much shorter than Debug times, since Release gets rid of a lot of tools Debug has that we don't want to ship to clients. It also performs better optimization, so both of these things lead to faster times.

## 3. Explain the trend you see with the time and change in the number of fireworks.

The higher the amount of fireworks, the longer it takes for each firework to be done. This increase is linear, 100 fireworks take twice as long to be complete compared to 50 fireworks, since the simulation has to process double the amount of objects. 

## 4. Describe how you would benchmark other types of fireworks

For the shape fireworks, I would choose one shape and only create fireworks of that shape, since we want the parameters to be consistent for each loop in order to have controlled results. As for the regular firework, I would probably have to edit the lifespan in ExplosionPattern, since right now it is random, which might affect the timing of the simulation. I would have to change it to return a constant value. 


# Exercise 2: Places to Improve

## Performance Profiler Results:

According to the Performance Profiler, in both the Top Functions and Hot Path sections, the Update functions are taking the most CPU usage, with the Firework.Update() function taking 90% and Particle.Update specifically taking 78.4%. This makes sense, since those functions do quite a lot. 

Inside Particle.Update, I update Position, Velocity, and Acceleration with Vector Addition, which returns a new Vector every time, which is quite costly.
Also inside Particle.Update, I update Circle by using ShapesFactory to create a new circle every time, which definitely impacts performance. 
I also have multiple nested if statements in Firework.Update, as well as some foreach loops that I can parallelize.
Inside FireworksEnvironment.Update, I can also parallelize the foreach loop that loops through every firework and updates it.


# Improvements Results:

I first parallelized the foreach loop inside FireworksEnvironment.Update, since it seemed like an easy place to optimize, and the operation is independent. By changing one line of code, the Debug times were cut by more than two thirds, a massive improvement.
