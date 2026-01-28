# .NET Interview Practice

Daily C# and .NET practice focused on remote backend roles.
Problems solved with explanations and clean code.

# Day 1 – Two Sum

### Problem
Given an array of integers and a target value, return the indices
of the two numbers that add up to the target.

### Approach
- Started with a brute-force O(n²) solution for correctness
- Optimized to O(n) using a Dictionary to store previously seen values
- This allows constant-time lookups for the required complement

### Complexity
- Time: O(n)
- Space: O(n)

### Key Concepts
- Dictionary / HashMap
- Time vs space tradeoff
- Index tracking