# Stride

Stride is a smart learning management and time optimization application designed to help self-learners organize study schedules effectively using a dynamic priority algorithm.

---

## Overview

Stride goes beyond static to-do lists by utilizing an adaptive scheduling algorithm that balances available daily time, skill priorities, and task debt.

- **Dynamic Priority Engine**: Automatically generates daily study plans fitting your available time windows.
- **Anti-Procrastination & Priority Escalation**: Tasks that are skipped or left incomplete gradually increase in urgency.
- **Full-Stack Architecture**: Clean separation between core scheduling services, data persistence, and the presentation layer.

---

## Project Structure

```text
Stride/
├── backend/                  # .NET core application
│   ├── Data/                 # SQLite database & data access layer
│   ├── Models/               # Domain models (Profile, Skill, DailyTimeBuckets, etc.)
│   ├── Services/             # Scheduling engine, rule sets, data services
│   ├── UI/                   # Console UI components & views
│   └── LearningTimeOptimizer.sln
├── frontend/                 # Web client interface
│   ├── index.html            # Authentication (Login / Register / Guest access)
│   ├── index.css             # Auth styling & responsiveness
│   ├── index.js              # Tab switcher & client interactions
│   ├── dashboard.html        # Dashboard layout with stats & widgets
│   ├── dashboard.css         # Dashboard grid & card styles
│   └── common.css            # Global shared tokens & styling
├── LTO FlowChart.png         # High-level architecture & workflow diagram
└── README.md
```

---

## Key Features

- **Dynamic Scheduling**: Fits high-value learning tasks into customizable daily time limits.
- **Priority Escalation & Debt System**: Automatically adjusts task priority based on past completions or carry-overs.
- **Modular Architecture**: Built with separation of concerns to support seamless integration with web APIs and desktop/mobile frontends.
- **Data Persistence**: Stores user profiles, skill records, and historical task completions in SQLite.

---

## Roadmap

- [x] Core dynamic scheduling algorithm & debt logic
- [x] Repository restructuring into `backend/` and `frontend/`
- [x] Frontend prototype (Authentication & Dashboard UI wireframes)
- [ ] ASP.NET Core Web API integration
- [ ] Dynamic dashboard charts for skill analytics and progress tracking
- [ ] End-of-day check-in & review web interface
