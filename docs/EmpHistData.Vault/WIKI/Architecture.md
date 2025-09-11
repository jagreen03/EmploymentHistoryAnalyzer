# Architecture

The project is structured into two main components:

## `EmploymentHistory.Core`

This is the main class library containing the business logic for analyzing employment history. It defines the core data models and services, such as:

*   `TimelineManager`: Manages the list of jobs and provides methods to add employment periods and get analysis results.
*   `UnemploymentGapDetector`: An interface and concrete implementation (`UnemploymentGapDetector`) for calculating unemployment gaps. This uses a simple dependency injection pattern, making the core logic testable and extensible.
*   Data Models: C# records (`JobEmployment`, `SoftwareApplication`, `ProjectRole`) are used to represent the data, providing immutable, value-based data structures.

## `EmploymentHistory.ConsoleApp`

This is the entry point of the application. Its primary responsibility is to:

*   **Instantiate** the core services (`TimelineManager`, `UnemploymentGapDetector`).
*   **Populate** the timeline with data, which is currently hardcoded in `Program.cs`.
*   **Call** the core logic to perform the analysis.
*   **Present** the results to the user via the console.

## Project Structure

The separation of the core logic from the console application allows the `EmploymentHistory.Core` library to be reused in other applications (e.g., a web service, a desktop app) without modification.
