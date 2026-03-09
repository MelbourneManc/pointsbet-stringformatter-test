# PointsBet Backend Online Code Test

This repository contains a refactored implementation of the provided `StringFormatter.cs` example.

## Changes Made

- Corrected method naming typo (`ToCommaSeparatedList`)
- Simplified the string building logic
- Removed unnecessary branching
- Replaced `string.Format` usage with `StringBuilder.Append`
- Added handling for null or empty input values
- Preserved the original method name for compatibility

The refactor focuses on improving readability, safety, and maintainability while keeping the overall behaviour of the original implementation.

## Notes

The refactor intentionally keeps the structure similar to the original implementation while improving safety, readability, and efficiency.

The goal was to improve the code without over-engineering the solution.
