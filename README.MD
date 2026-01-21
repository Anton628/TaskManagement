\# Task Management System



This repository contains a \*\*Task Management application\*\* composed of three parts:



1\. \*\*Backend API\*\* — ASP.NET Core Web API  

2\. \*\*Frontend UI\*\* — React + TypeScript (Vite)  

3\. \*\*Database\*\* — SQL Server 2022 (Docker)



The repository already includes a \*\*root-level `docker-compose.yml`\*\* that can be used to build and run the full application stack (\*\*DB + Backend + Frontend\*\*) together.



---



\## Table of Contents



\- Architecture Overview

\- Projects

&nbsp; - Backend API

&nbsp; - Frontend UI

\- Main Features

\- Technology Stack

\- Unit Testing

\- How to Run

&nbsp; - Run Everything with Docker Compose (Recommended)

&nbsp; - Run Locally (Without Docker)

\- Troubleshooting



---



\## Architecture Overview



The system follows a simple client–server architecture:



\- The \*\*Frontend UI\*\* communicates with the \*\*Backend API\*\* via HTTP REST endpoints (`/api/\*`)

\- The \*\*Backend API\*\* enforces business rules, performs validation, and handles persistence

\- The \*\*Database\*\* stores tasks and related state



## Projects



\### Backend API



\#### Main Goals



\- Provide a clean and maintainable REST API for tasks

\- Enforce \*\*status transition rules\*\*

\- Perform \*\*server-side\*\* search, filtering, ordering, and pagination

\- Return pagination metadata so the client does not compute it



\#### Main Functionalities



\- Create, update, and delete tasks

\- Update task status using business rules

\- Search by text (title/description)

\- Filter by multiple statuses

\- Apply multiple orderings (priority matters, ASC/DESC per field)

\- Provide paginated search results with metadata (`totalPages`, `hasNext`, etc.)



\#### Status Business Rules



Allowed transitions:



\- `NotStarted → InProgress | Cancelled`

\- `InProgress → Completed | Cancelled`

\- `Completed → (no transitions)`

\- `Cancelled → (no transitions)`



Invalid transitions should return a clear validation error.



---



\### Frontend UI



\#### Main Goals



\- Provide a clean, responsive UI for task management

\- Keep all data operations \*\*backend-driven\*\*

\- Offer predictable UX for large datasets (search/filter/order/pagination)

\- Maintain consistent styling (single CSS file, no inline styles)



\#### Main Functionalities



\- Create and edit tasks

\- Change status (only valid transitions are selectable)

\- Debounced search input (triggers server-side search)

\- Multi-select status filtering (server-side)

\- Multi-ordering with priority (server-side)

\- Backend-driven pagination using returned metadata

\- Centralized styling in `App.css`



---



\## Main Features



\- \*\*CRUD\*\*: create, edit (title/description), delete

\- \*\*Status management\*\* with strict transition rules

\- \*\*Server-side search\*\* by title/description

\- \*\*Multi-status filtering\*\* (select multiple statuses)

\- \*\*Multi-ordering\*\*:

&nbsp; - choose multiple ordering fields

&nbsp; - per-field direction (Asc/Desc)

&nbsp; - priority is the order you select them

\- \*\*Pagination\*\*:

&nbsp; - backend returns: `items`, `total`, `page`, `pageSize`, `totalPages`, `hasPrevious`, `hasNext`

&nbsp; - UI uses those values directly



---



\## Technology Stack



\### Backend



\- .NET 8+ / ASP.NET Core Web API

\- SQL Server 2022

\- Docker / Docker Compose

\- Unit testing: xUnit (and optional FluentAssertions)



\### Frontend



\- React 18

\- TypeScript

\- Vite

\- Axios

\- React Context for state management

\- CSS: single global `App.css`



---



\## Unit Testing



\### Backend Tests



Run backend tests from the backend project root:



```bash

dotnet test



\## How to Run



This repository already includes a \*\*root-level `docker-compose.yml`\*\* that can build and run the full stack (\*\*DB + Backend + Frontend\*\*).



---



\### Run Everything with Docker Compose



From the \*\*repository root\*\*:



```bash

docker compose build

docker compose up -d





