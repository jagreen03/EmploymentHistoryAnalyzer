# How to Use

The `EmploymentHistoryAnalyzer` is a console application that can be run directly from the command line after compilation.

## Prerequisites

*   [.NET SDK](https://dotnet.microsoft.com/download) installed.

## Building and Running from Source

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/jagreen03/EmploymentHistoryAnalyzer.git
    cd EmploymentHistoryAnalyzer
    ```

2.  **Restore dependencies**:
    ```bash
    dotnet restore
    ```

3.  **Run the application**:
    ```bash
    dotnet run --project .\EmploymentHistory.ConsoleApp\EmploymentHistory.ConsoleApp.csproj
    ```

## Example Output

When you run the application, it will print a formatted summary of the employment history and unemployment periods to the console. The output will look similar to the following:

