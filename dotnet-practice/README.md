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

## Day 2 – Anagram

### Problem 
Determine whether two strings are anagrams of each other.
Two strings are anagrams if they contain the same characters
with the same frequencies.

### Approach
- First check if both strings have the same length
- Count character frequencies from the first string using a Dictionary
- Decrement counts while iterating through the second string
- If a character is missing or a count becomes negative, return false

### Complexity
- Time: O(n)
- Space: O(n)

### Key Concepts
- Character frequency counting
- Dictionary-based validation
- Early exit for invalid cases

---

## Technologies
- C#
- .NET
- Console Applications

---