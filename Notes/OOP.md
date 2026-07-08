# Object Oriented Programming in C#

## Procedural Progrmming
Procedural programming is the traditional programming technique in which we generally use plain methods, calls and refernces. It does not involve usage of real world objects and changes are usually very heavy to implement.

### Issues in Procedural Programming
- Spaghetti Code
- No control meechanisms
- No seperation by levels of abstraction
- Changes in requirements are hard to implement
- Logic is not easily configurable

## Object Oriented Programming
- **Objects:** It is based on *objects* that contain data and use methods. These objects can be comapred to a real world objects like a person or a car. It contains *data* and *methods*. We can have many *objects* of the same class.

- **Class:** It is the blueprint for the objects of the same type. We can define what the *data* and the *method* of some type will contain by defining classes.

Some of the primary pillars of OOP are:
- Encapsulation
- Polymorphism
- Abstraction
- Inheritance

A **field** is a variable that belongs to an object of a class.


### Abstraction
It means the classes expose only essential data and methods and hide the underlying details. Eg, for a car, a driver need not know how the engine works, how it reacts with different components etc. They only need to know about the Steering wheel, gear, breaks etc.

- Data hiding: Making the members of a class non-public is called data hiding.
- Class members: Class members are anything that a class contains, especially fields and methods.

### Encapsulation
Building data with methods that operate on this data (in single class) is called encapsulation.

### Polymorphism
It is a concept in OOP in which a single method can have multiple forms. There are 2 types of polymorphisms:

- **Compile-Time polymorphism**: In this, multiple functions are defined with multiple paramenters and the compiler switches between them on the basis of parameters supplied. Eg,

        void Greet(){
            Console.WriteLine("Hello");
        }

        void Greet(String name){
            Console.WriteLine($"Hello, {name}");
        }

        void Greet(String name, String Greeting){
            Console.WriteLine($"Hello, {name}!");
        }

        Greet();
        Greet("Anshul");
        Greet("Anshul", "Welcome");


- **Runtime Polymorphism**: The runtime polymorphism occurs when a child/sub-class has method with the same name as in parent class. In that case, the method in subclass is executed first. (More discussion will be done further)

### Access Modifiers
Access modifiers allows a class to give control over the members inside a class. This is crucial because not every data inside a class is meant to be used by the user rather it is used only for implementation purpose.



## Important Concepts

### Anti Pattern
An anti-pattern in software engineering is a common, seemingly logical response to a recurring problem that ultimately produces negative consequences.

1. **Coding & Design Anti-Patterns**
- **God Object (God Class):** An object or class that knows too much or does too much. It centralizes control and data, leading to low cohesion, high coupling, and extreme difficulty in testing.
- **Spaghetti Code:** Code with little to no structure or modularization. Logic is tangled, files are placed randomly, and the flow is nearly impossible for new developers to follow.
- **Hardcoding:** Embedding configuration data, passwords, or IP addresses directly into the source code rather than using environment variables or configuration files.
- **Boat Anchor:** Keeping a piece of code or an entire framework in the repository simply because "we might need it later". This dead code clutters the project and requires unnecessary maintenance.
    
2. **Architectural Anti-Patterns**
- **Golden Hammer**: The tendency to rely heavily on a familiar tool or technology, forcing it to solve every single problem, even when it is highly unsuited for the task.
- **Premature Optimization:** Modifying code for speed before a performance bottleneck is actually identified. It often results in complex, unreadable code that fails to yield significant performance gains.
- **Big Ball of Mud:** A system with no recognizable architecture. Systems grow organically with haphazardly shared global variables, convoluted dependencies, and intertwined layers.

**3. Organizational & Process Anti-Patterns**
- **Knowledge Silos:** Critical system information and logic are kept in the head of a single expert. This creates a massive single point of failure and bottleneck for the team.
- **Hero Complex:** An environment where developers continually rely on heroic, last-minute efforts to save failing deployments or fix production bugs, rather than building resilient, well-tested systems.
- **Analysis Paralysis:** Spending excessive amounts of time analyzing and planning the system architecture without actually writing code or building prototype.

### Naming conventions in OOP Paradigm
- The **name** of a method should always start with a verb followed by a noun. This way, a method is distinguishable from a field.