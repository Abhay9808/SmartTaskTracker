Smart Task Tracker
?? 1. Project Objective
The Smart Task Tracker is a compact, full-stack web application designed to simulate a mini team-level work management system, similar to Jira or Trello. It demonstrates core competencies across the modern development lifecycle, from API design and UI development to CI/CD and cloud deployment.

The system allows users to register, log in, manage tasks (CRUD), track progress, collaborate via comments, and view basic task analytics.

?? 2. Key Features (Functional Modules)
Module

Description

API Endpoints

User Module

Secure user registration, login (JWT), and profile management.

POST /api/user/register, POST /api/user/login

Task Module

Full CRUD operations (Create, Read, Update, Delete) for tasks, including status (To Do, In Progress, Done) and priority.

GET /api/task, POST /api/task, PUT /api/task/{id}

Comment Module

Ability to add collaborative comments linked to specific tasks.

POST /api/task/{id}/comment

Admin Module

Dedicated MVC portal for privileged users to view all users and perform administrative task assignments.

/Admin/Users, /Admin/Tasks

Notification

Placeholder for email notifications on task assignment or status changes (future feature).

N/A

Dashboard

Visualization of task statistics by status, user assignment, and priority.

GET /api/analytics

?? 3. Tech Stack & Architecture
This project is built using a decoupled architecture consisting of a React frontend and an ASP.NET Core backend.

Layer

Technology

Purpose

Frontend

React (JavaScript)

Dynamic UI, Dashboard, and User Task Pages.

Backend

ASP.NET Core Web API + MVC

RESTful services for data and a small MVC application for the Admin Portal.

Database

SQL Server (LocalDB + Azure SQL)

Persistent storage for User, Task, and Comment entities.

Authentication

JWT / ASP.NET Identity

Secure user login and role-based access control (RBAC).

CI/CD

Azure DevOps Pipelines

Automated build, test, and release to SIT/PROD.

Cloud

Azure App Service, Azure SQL, Blob Storage

Hosting and database services for production environments.

Testing

Postman

API development and functional testing.

Management

Jira / GitHub

Agile tracking and version control.

Project Structure
SmartTaskTracker/
?
??? backend/
?   ??? SmartTaskTracker.API/           # Main Web API Project
?   ??? SmartTaskTracker.MVC/           # MVC Admin Portal
?   ??? SmartTaskTracker.Core/          # Domain Entities, DTOs, Interfaces
?   ??? SmartTaskTracker.Infrastructure/ # Repository Implementations, EFCore DBContext
?   ??? SmartTaskTracker.Tests/         # Unit Tests (XUnit)
?
??? frontend/
?   ??? smart-task-tracker-react/       # React App
?
??? docs/                               # Architecture, setup guide, SIT/Prod notes
?
??? azure-pipelines.yml                 # Azure DevOps CI/CD YAML Definition

?? 4. Environments & Deployment
The project maintains strict separation between environments using dedicated cloud resources and CI/CD pipelines.

Environment

Purpose

Azure URL Example

Database

Deployment Trigger

SIT (Testing)

Internal development and system integration testing.

smarttasktracker-sit.azurewebsites.net

Dedicated Azure SQL DB (SIT)

Automatic on merge to dev branch.

PRODUCTION

Stable, public-facing release for end-users.

smarttasktracker-prod.azurewebsites.net

Dedicated Azure SQL DB (PROD)

Manual approval after SIT verification.

CI/CD Pipeline Summary (Azure DevOps)
Build Stage: Triggered on push to main or dev. Restores NuGet, builds solution, runs unit tests, and publishes build artifacts.

Release Stage: Deploys artifacts to the respective Azure App Services using separate appsettings.{Environment}.json files for configuration isolation.

??? 5. Getting Started (Local Setup)
Prerequisites
.NET 8.0 SDK

Node.js and npm (for React frontend)

SQL Server (LocalDB or Express)

Postman (for API testing)

Visual Studio or VS Code

Backend Setup
Clone the repository:

git clone [https://github.com/](https://github.com/)[Your-GitHub-Account]/SmartTaskTracker.git
cd SmartTaskTracker/backend/SmartTaskTracker.Infrastructure

Update Database Connection:
Modify the connection string in appsettings.Development.json within the SmartTaskTracker.API project to point to your local SQL Server instance.

Run Migrations:

dotnet ef database update --project SmartTaskTracker.Infrastructure

Run the API:

cd ../SmartTaskTracker.API
dotnet run

The API will typically run on http://localhost:5000 or a similar port.

Frontend Setup
Install dependencies:

cd ../../frontend/smart-task-tracker-react
npm install

Start the React app:

npm start

The application will open in your browser (usually http://localhost:3000).

?? 6. Project Management
Development is managed using Jira following an Agile methodology.

Jira Project: Smart Task Tracker

Workflow: To Do ? In Progress ? In Review ? Done

Epics: User Management, Task Management, Notifications, Admin Panel.

?? 7. Contributing
We welcome contributions! Please follow the standard branching model:

Fork the repository.

Create your feature branch (git checkout -b feature/AmazingFeature).

Commit your changes.

Push to the branch.

Open a Pull Request targeting the dev branch.