
---

# 🧩 Paragraph String Analyzer (C#)

### 📘 **Overview**

This simple C# program takes a paragraph as input and performs several string operations to analyze and display information about it.

---

### ⚙️ **What the Code Does**

1. **Takes input** from the user — a paragraph.
2. **Shows substrings:**

   * Displays the **first 10 characters**.
   * Displays 10 characters starting from the **second character**.
3. **Finds vowels:**

   * Prints the **first and last index** of each vowel (a, e, i, o, u).
4. **Converts cases:**

   * Prints the paragraph in **lowercase** and **uppercase**.
5. **Splits the text:**

   * Breaks the paragraph into words using spaces and commas and prints each word separately.

---

### 🧠 **Example Output**

```
Enter a paragraph:
Hello World, Welcome to C# Programming!

The first 10 characters are: Hello Worl
The first 10 characters are: ello World
First Index of e in s1 = 1
Last Index of e in s1 = 20
S1 in lower case: hello world, welcome to c# programming!
S1 in UPPER CASE: HELLO WORLD, WELCOME TO C# PROGRAMMING!
Hello
World
Welcome
to
C#
Programming!
```

---

### 💡 **Concepts Used**

* `Substring()`
* `IndexOf()` and `LastIndexOf()`
* `ToLower()` / `ToUpper()`
* `Split()`
* `foreach` loop

---
