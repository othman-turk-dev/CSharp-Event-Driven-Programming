# C# Event-Driven Programming

A collection of small C# projects demonstrating Event-Driven Programming using Delegates, Events, and the Publisher/Subscriber pattern.

The purpose of this repository is to practice building loosely coupled applications and understand how events are used in real-world software development.

---

## 📚 Projects

### 🌡️ Thermostat Event

Simulates a thermostat that raises an event whenever the temperature changes.

Features:
- Custom EventArgs
- EventHandler<T>
- Multiple subscribers
- Console notification
- File logging
- Publisher / Subscriber pattern

---

### 📰 News Publisher

A simple news broadcasting system where subscribers receive newly published articles.

Features:
- Publish news articles
- Subscribe / Unsubscribe
- Multiple subscribers
- Observer Pattern
- Event-driven communication

---

### 📦 Order Processing

A real-world event-driven example that simulates order creation.

When an order is created, multiple independent services respond automatically.

Services:
- Email Service
- SMS Service
- Shipping Service

This demonstrates how enterprise applications trigger multiple business operations without tightly coupling components.

---

## 🛠 Concepts Covered

- Delegates
- Events
- EventHandler<T>
- Custom EventArgs
- Publisher / Subscriber Pattern
- Observer Pattern
- Event-Driven Programming
- Loose Coupling
- Single Responsibility Principle (SRP)
- Open/Closed Principle (OCP)

---

## 🛠 Technologies Used

- C#
- .NET Console Applications
- Object-Oriented Programming (OOP)

---

## 🎯 Purpose

This repository was created to strengthen my understanding of event-driven programming in C# through practical examples, ranging from simple event notifications to real-world business scenarios.

The projects demonstrate how loosely coupled components communicate using delegates, events, and the Publisher/Subscriber pattern while following clean object-oriented design principles.
