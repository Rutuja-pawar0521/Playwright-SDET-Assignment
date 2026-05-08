# SDET Take Home Assignment

## Tech Stack
- C#
- .NET 8
- Playwright for .NET
- NUnit
- FluentAssertions

## Framework Design
The framework follows the Page Object Model (POM) design pattern for better maintainability and scalability.

## Project Structure

Pages/
Tests/
Utilities/
TestStrategy/

## Setup Instructions

1. Clone repository

2. Install dependencies

dotnet restore

3. Install Playwright browsers

playwright install

4. Execute tests

dotnet test

## Test Scenarios Automated

- Valid Login
- Invalid Login
- Empty Username
- Empty Password
- Empty Credentials
