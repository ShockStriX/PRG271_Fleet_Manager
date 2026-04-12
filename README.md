# RoadLink Fleet Manager ReadMe
**P-DBD371 Project**

Created by:

* Carel Gustavus Erasmus (577542)
* Prinola Pillay (578564)

Lecturer:

Bekithemba Mpofu

Date: 12 April 2026

## System Overview
The **RoadLink**  system aims to provide a comprehensive feature set to allow a business to display/add/remove vehicles in their fleet; the jobs the vehicles are assigned to; the routes on which they are travelling.
The **RoadLink** system optimises the ERP modules, distribution and logistics, by implementing smart features such as background monitoring and automated service alerts. **High-level** planning is improved by providing and advanced summary report to better enable effective and efficient decision-making. 
**RoadLink** supports external data files for easy back up and restoring. 

At it's core, **RoadLink** provides a well-refined user experience that is easy to learn and understand. Custom exception handling ensures that the user is never left in the dark if and when an error occurs, enhancing communication and ease-of-use.

## How To Run The Application

1. Start the **RoadLink** (Fleet Manager.exe) application. 
2. Enter the demo credentials:
* Username: "admin"
* Password: "fleet123"
3. Choose an option from the Main Menu (Options 1 - 9)
    1. **View All Vehicles** - Displays all vehicles currently registered in the fleet. 
    2. **Add Vehicle** - Adds a vehicle to the fleet database. 
    3. **Remove Vehicle** - Removes a chosen vehicle from the fleet database. 
    4. **Update Vehicle Mileage** - Manual entry of vehicle mileage after completing a route. 
    5. **View Jobs** - Displays all active Jobs that vehicles are assigned to. 
    6. **Add Job** - Creates a new Job to be assigned. 
    7. **Remove Job** - Removes an existing Job. 
    8. **View Routes** - Displays existing Routes that can be assigned to a Job. 
    9. **Fleet Summary Report** - Generates a summary report of all vehicles, routes and jobs, as well as other critical information. 
    10. **Exit** - Logs out of the demo.  

## Key Design Decisions 
#### Subclasses consolidation:
Three child-subclasses (Bakkie, Van & Workhorse) were consilodated into one single class file for practical organisation and for being easier to maintain. These three subclasses serve the same purpose and are always used together, so splitting them served no real-world benefit. Each class remains fully independent with its own constructor and ***GenerateReport()*** override. 
### Object-Oriented Programming Principles
**Encapsulation** is applied throughout every class in the system. All fields are declared as private, and access is controlled through public properties. This means no outside class can directly modify a vehicle's data without going through the defined property, keeping the internal state protected.

**Abstraction** is implemented through the abstract Vehicle class and the two interfaces, **IManageable<T>** and **IReportable**. The Vehicle class is abstract, meaning you cannot create a generic vehicle, you must create a specific type like a Bakkie or Van. The ***GenerateReport()*** method is declared abstract in Vehicle, defining what every vehicle must be able to do without specifying how. The interfaces define behavioural contracts: **IManageable<T>** says any manager must support Add, Remove, and DisplayAll, and IReportable says any implementing class must be able to produce a report. 

**Inheritance** is used in the vehicle hierarchy. Bakkie, Van, and Workhorse all inherit from the Vehicle base class, meaning they automatically receive all its fields, properties, and the ***calculateAgeOfCar()*** method without rewriting them. 

**Polymorphism** is demonstrated at runtime through ***GenerateReport()***. Each subclass overrides this method with its own implementation. Workhorse for example adds a high mileage warning that the others don't. In ***VehicleManager.DisplayAll()***, the code iterates over a List<Vehicle> and calls ***v.GenerateReport()*** on each one. At runtime, C# determines which version of ***GenerateReport()*** to call based on the actual object type, not the declared type. This means the same line of code produces different output depending on whether the vehicle is a Bakkie, Van, or Workhorse.

## Explanation of Multithreading & Events
#### Multihreading: 
RoadLink uses a background thread via MonitoringService to continuously monitor the fleet without interrupting the user. This thread runs independently of the main menu loop, waking every 5 minutes to check vehicle mileage and fire alerts when thresholds are exceeded. The ***IsBackground = true*** flag ensures the thread shuts down automatically when the application exits. 
#### Events: 
Events are used throughout the system to decouple components. VehicleManager and JobManager fire events when entities are added or removed, FileManager fires events when each data file finishes loading, and MonitoringService fires events for maintenance alerts and monitoring cycles. Subscribers in Menu listen for these events and print alert notifications to the console.

## Bonus Features
**File I/O** is implemented by reading data from csv formatted txt files to create the Vehicle, Jobs and Routes Objects dynamically. 
**LINQ** is used in **Menu.cs** inside the ***FleetSummary()*** method. It groups vehicles by type, calculates the average mileage across the fleet, counts vehicles exceeding 200 000km, and finds the oldest vehicle by using LINQ queries such as **GroupBy**, **Average**, **Count**, and **OrderByDescending**
**Async/Await** is used in the file loading methods in ***FileManager.cs***. All the methods are asynchronous by using **async**, **Task** and **await** so the application does not become unresponsive while reading files. 
