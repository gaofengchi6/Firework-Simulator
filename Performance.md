# Firework Project Performance
## Benchmark Time Comparision Table (each number of fireworks is ran 5 times and average are taken)
| Number of Fireworks | Debug Time (ms) | Release Times(ms) |
| :-------		| :------:	| -------:	|
| 10 (Circle)   | 11.90	| 13.01		|
| 50 (star)		| 11.24	| 11.74		|
| 100 (Mixed)   | 52.94	| 38.77		|
| 200 (Spiral)  | 74.00	| 53.53		|

(The first 5 run of 10 Circle fireworks takes much longer than the other 4. This should be compiler starting up)
## Time Differences Between Debug and Release

- Release is generally faster for larger simulations
- Time increases wiht firework count as expected
- For different fireworks, test each with different numbers of fireworks several times.
- The more firework we test, the longer it takes
- In the Performance Profiler in visual studio
	- Vector `Addition` operation takes a lot of CPU usage (10.36%)
	- `Particle.Update()` takes even more (26.43%)
	- `ShapeLibrary.ShapesFactory.CreateCicle()` useage (6.34%) (It's called too many times for creating particles)
## Improvement Plan
1. Optimize Vector Operation.
2. Reduce Circle Firework particle usage.
1. Reduce Particle class circle creation (using existing ones to move to instead of creating new ones)


## Improvements Made
1. Apply [[MethodImpl(MethodImplOptions.AggressiveInlining)]](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.methodimploptions?view=net-10.0) to Particle methods that are frequently called.
	- On Gravity application
	- Custom Gravity well force application to particles
	- Velocity application
2. Remove object allocation
	- Before the improvement, many particles, for each frame
		- Create a new Vector for gravity
		- Create a new Circle each update
		- Reassign new Vector
		- Create temporary vectors for forces
	- Improvement in `Particles.cs`
		- Circle is created once in the constructor instead of constantly being recreated
		- Gravity becomes reused
		- Acceleration is rest
		- Avoid resetting Acceleration with n`new Vector(0, 0)`

3. Reduce Points for Circle creation (Meaning Reduce calculation for both `Particles` and `CircleFirework`), 
		


## Result After improvement
| Number of Fireworks | Debug Time (ms) | Release Times(ms) |
| :-------		| :------:	| -------:	|
| 10 (Circle)   | 9.05	| 8.56		|
| 50 (star)		| 11.15	| 6.83		|
| 100 (Mixed)   | 49.44	| 34.55		|
| 200 (Spiral)  | 70.57	| 47.08		|

- Noticable performance improvements are made, mainly because of :
	- Less particle use (less circle (verticies)) 
	- Less circle recreation
	- Better Vector calculation for Acceleration, Gravity, other forces application.(less allocation)