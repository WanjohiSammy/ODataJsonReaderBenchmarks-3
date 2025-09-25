# OData JSON Reader (Optimized) Benchmarks

This project contains benchmarks for testing OData JSON reader performance, specifically focusing on string allocation optimizations.

## Prerequisites

1. **Clone the OData.NET repository**: You need to have the `odata.net` repository cloned locally to reference the OData library projects.

2. **Add OData Library Project References**: This project references the following OData library projects that must be added to your solution:
   - `Microsoft.OData.Core.csproj`
   - `Microsoft.OData.Edm.csproj` 
   - `Microsoft.Spatial.csproj`

## Setup Instructions

### 1. Clone the OData.NET Repository

```bash
git clone https://github.com/OData/odata.net.git
```

### 2. Add Project References

The current project file (`ODataJsonReaderBenchmarks.csproj`) already includes project references to the OData libraries. Update the paths in the project file to match your local directory structure:

```xml
<ItemGroup>
  <ProjectReference Include="..\..\..\..\..\..\Work\odata.net\src\Microsoft.OData.Core\Microsoft.OData.Core.csproj" />
  <ProjectReference Include="..\..\..\..\..\..\Work\odata.net\src\Microsoft.OData.Edm\Microsoft.OData.Edm.csproj" />
  <ProjectReference Include="..\..\..\..\..\..\Work\odata.net\src\Microsoft.Spatial\Microsoft.Spatial.csproj" />
</ItemGroup>
```

**Important**: Adjust these paths to match where you cloned the `odata.net` repository on your machine.

## Benchmarking Instructions

This benchmark is designed to compare performance between two different branches of the OData.NET library to measure the impact of string allocation optimizations.

### Benchmark Before (Baseline)

1. Navigate to your local `odata.net` repository:
   ```bash
   cd path/to/odata.net
   ```

2. Checkout the main branch:
   ```bash
   git checkout main
   ```

3. Build the OData libraries:
   ```bash
   dotnet build src/Microsoft.OData.Core/Microsoft.OData.Core.csproj
   dotnet build src/Microsoft.OData.Edm/Microsoft.OData.Edm.csproj
   dotnet build src/Microsoft.Spatial/Microsoft.Spatial.csproj
   ```

4. Run the benchmark.

### Benchmark After (Optimized)

1. Navigate to your local `odata.net` repository:
   ```bash
   cd path/to/odata.net
   ```

2. Checkout the optimization branch:
   ```bash
   git checkout fix/eliminate-avoidable-string-allocations-jsonreader
   ```

3. Build the OData libraries:
   ```bash
   dotnet build src/Microsoft.OData.Core/Microsoft.OData.Core.csproj
   dotnet build src/Microsoft.OData.Edm/Microsoft.OData.Edm.csproj
   dotnet build src/Microsoft.Spatial/Microsoft.Spatial.csproj
   ```

4. Run the benchmark.

5. Compare the results with the baseline.

## Understanding the Results

The benchmark measures:
- **Memory allocations**: Look for reduced memory usage in the "After" benchmark
- **CPU usage**: Performance improvements should show faster execution times
- **String allocations**: The optimization specifically targets reducing unnecessary string allocations during JSON reading

Key metrics to compare:
- `Gen0/Gen1/Gen2` collections - should be lower in the optimized version
- `Allocated` memory - should be reduced
- `Mean` execution time - should be faster or similar