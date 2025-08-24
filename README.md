# Singleton Design Pattern in C#
This project demonstrate the **Singleton Design Pattern** using a simple `UploadService` class in C#.

## Project Overview
The Singleton Pattern ensures that a class has only one instance throughout the application and provides a global point of access to it.  

In this project:
- `UploadService` is implemented as a thread-safe singleton.
- The `Main` method runs multiple threads to prove that all threads share the same instance.

## Key Concepts
- **Private Constructor**: Prevents creating new objects of the class directly.
- **Static Instance**: Stores the single object reference.
- **Double-Checked Locking**: Ensures thread safety and avoids creating multiple instances in multithreaded environments.

## Example Output
When running the program, both threads return the same object hash code, showing that only one instance exists:

## Technologies Used
- C#  
- .NET Framework
