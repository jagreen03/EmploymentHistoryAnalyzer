# CSharpAnalyzer Class

**Purpose:** Performs detailed C# code analysis and generates a summary based on metrics and design principles.

**Responsibilities:**
- (Pre-Roslyn) Text-based pattern matching for classes, interfaces, etc.
- **(Post-Roslyn)** Utilizing Roslyn API to parse syntax and semantic models.
- Calculating cyclomatic complexity.
- Identifying SOLID principle "hints."
- Generating the final analysis summary.

**Dependencies:** Roslyn API components (e.g., `Microsoft.CodeAnalysis`), potentially `FileAggregator`.
