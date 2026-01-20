# Language Message Resource
This project demonstrates how to extend an existing C# application to support an additional language without modifying any existing projects, classes, or interfaces.

## Problem Description
The system already supports messages in English and French. The objective of this exercise is to add support for a new language while preserving the existing architecture and behavior of the application.

## Approach

- The existing codebase follows a strategy-based design for language handling, where each language is implemented as a separate class that conforms to a common interface.
- To add a new language, a new class was created implementing the existing message interface. This class encapsulates the language-specific message data and is automatically integrated into the application through the existing message container.

## Design Decisions

- The existing design was respected by extending it through a new implementation rather than modifying current code.
- The new language (German) was added by implementing the existing message interface.
- This approach adheres to the Open/Closed Principle, allowing new languages to be added with minimal impact on the system.
