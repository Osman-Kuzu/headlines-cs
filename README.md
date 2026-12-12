# headlines-cs
headlines-cs prints the first N lines of each local text file supplied on the command line.
## What it does
The program requires a positive integer count and at least one file. For each readable file it prints `== <file>` using the file argument exactly as passed, followed immediately by up to count lines. There is no blank line between files. If a file cannot be read, it writes an error to stderr, continues with the remaining files, and exits 1 after processing them. Wrong argument counts and counts that are zero, negative, or non-numeric write usage to stderr and exit 2. Successful runs exit 0. The program reads local files only and makes no network requests.
## Quick start
```
dotnet build headlines-cs.csproj -c Release
```
```
dotnet run --project headlines-cs.csproj -c Release -- <count> <file...>
```
```
== sample-a.txt
alpha line
bravo line
== sample-b.txt
delta line
echo line
```
The example prints two lines from each fixture, with each file header directly following the previous file's last printed line.
## Tests
```
dotnet run --project tests/tests.csproj -c Release
```
.NET 8 base class library only, with no NuGet packages.
## Roadmap
Further work is tracked in [ROADMAP.md](ROADMAP.md), including optional UTF-8 encoding selection.
