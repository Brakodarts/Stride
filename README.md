# Stride ⏱️

Stride is an intelligent learning management and time optimization application designed for self-directed learners. It replaces static to-do lists with an adaptive scheduling engine that balances daily availability, skill priorities, and task debt.

---

## 🏗️ Architecture & Workflow

The entire user lifecycle, UI flow, and REST API interaction are mapped below:

![Stride Architecture Flowchart](LTO%20FlowChart.png)

---

## ⚡ Key Features & Engineering Highlights

- **Dynamic Priority Engine**: Automatically schedules daily learning tasks within strict daily time windows (`DailyTimeBuckets`).
- **Anti-Procrastination Debt System**: Skipped or incomplete tasks escalate in urgency using custom algorithmic weighting (`SchedulingEngine`).
- **Clean Architecture (.NET & Web)**: Strict separation of concerns with domain models, interfaces (`IDataService`), data access layer, and presentation layers.
- **Persistent Storage**: Lightweight SQLite database handling profile data, skill trees, and completion logs.

---

## 📁 Project Structure

```text
Stride/
├── backend/                  # .NET Core backend architecture
│   ├── Data/                 # SQLite database context & migrations
│   ├── Models/               # Domain entities (Profile, Skill, DailyTimeBuckets)
│   ├── Services/             # Scheduling engine, rule sets, business logic
│   ├── UI/                   # Console test interface & views
│   └── LearningTimeOptimizer.sln
├── frontend/                 # Web client interface
│   ├── index.html            # Authentication (Login / Register / Guest)
│   ├── dashboard.html        # Dashboard layout with stats & widgets
│   ├── common.css            # Global design tokens & reset
│   └── index.js              # Client-side interactions & state
├── LTO FlowChart.png         # High-level architecture diagram
└── README.md
