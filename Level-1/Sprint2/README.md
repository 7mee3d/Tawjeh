# Sprint 2 — Delegates, Lambdas & Events

## Overview
This sprint focuses on learning Delegates, Lambda Expressions, and Events in C#, and applying them to extend the Job Application Tracker.

## Topics Covered
- `Func<T, TResult>`
- `Action<T>`
- `Predicate<T>`
- `Comparison<T>`
- Lambda Expressions
- Events and `EventHandler<TEventArgs>`
- Named Method and Lambda Event Handlers

## Delegate Types — Quick Reference

| Delegate | Purpose | Example Use |
|---|---|---|
| `Func<T, TResult>` | Accepts input and returns a value. | Calculate a result. |
| `Action<T>` | Accepts input and returns nothing (`void`). | Display a notification. |
| `Predicate<T>` | Accepts an object and returns `bool`. | Search for matching jobs. |
| `Comparison<T>` | Compares two objects and returns an integer. | Sort jobs by salary or title. |

### Summary
- **Func:** Use when a method needs to return a value.
- **Action:** Use when a method performs an operation without returning a value.
- **Predicate:** Use when checking whether an object satisfies a condition.
- **Comparison:** Use when comparing two objects for sorting.

## Implementation
- Generic DataStore Search and Sort.
- Job Searching and Sorting.
- Company Approval System.
- Application Workflow.
- Duplicate Application Protection.
- Event-Driven Notifications:
  - CompanyApproved
  - ApplicationSubmitted
  - ApplicationStatusChanged

## Sprint Rules
- No LINQ.
- No Databases.
- Continue using the Sprint 1 repository.
- Preserve existing Sprint 1 functionality.

## Technologies
- C#
- .NET 10
- Object-Oriented Programming
- Collections
- Delegates, Lambdas, and Events


## Sprint Goal
Apply Delegates, Lambda Expressions, and Events to build a more flexible and event-driven Job Application Tracker.
