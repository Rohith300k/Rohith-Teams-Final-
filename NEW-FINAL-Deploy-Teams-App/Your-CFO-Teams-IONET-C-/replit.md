# Teams-io-Net

## Overview

This is a hybrid employee time tracking and KRA (Key Result Area) management system that combines multiple technologies. The project includes both a modern React-based time tracking application and legacy ASP.NET Core Blazor components. The system enables employees to log tasks, track time entries, and generate comprehensive performance reports. It features department-wise todo management with administrative controls, automated messaging integration, and sophisticated reporting capabilities that provide detailed insights into employee productivity and KRA performance.

## User Preferences

Preferred communication style: Simple, everyday language.

## System Architecture

### Frontend Architecture
The application uses a dual frontend approach:

**Modern React Frontend:**
- **Framework**: React 18 with TypeScript for the main time tracking interface
- **Routing**: Wouter for lightweight client-side routing
- **State Management**: TanStack Query for server state management and caching
- **UI Framework**: Radix UI components with shadcn/ui styling system
- **Styling**: Tailwind CSS with custom CSS variables for theming and dark/light mode support
- **Build Tool**: Vite for fast development and optimized production builds

**Legacy Blazor WebAssembly:**
- **Framework**: ASP.NET Core Blazor WebAssembly (.NET 7.0)
- **Components**: Razor components with scoped CSS styling
- **Authentication**: Cookie-based authentication integration
- **Styling**: Bootstrap-based styling with custom gradients

### Backend Architecture
**Runtime & Framework:**
- **Server**: ASP.NET Core (.NET 7.0/8.0) with Express.js-style REST API
- **Authentication**: Cookie-based session management with BCrypt password hashing
- **Session Storage**: Connect-pg-simple for PostgreSQL session persistence

**Database Layer:**
- **ORM**: Drizzle ORM with PostgreSQL dialect for type-safe database operations
- **Schema Design**: Comprehensive relational model supporting teams, users, departments, employees, tasks, todos, and time entries
- **Key Features**: Department-wise todo templates with task linking capabilities, estimated hours precedence logic, and retrospective effects for admin changes

### Data Architecture
**Core Entities:**
- **Teams & Users**: Team-based organization with role-based access (admin, user, team_lead)
- **Departments & Employees**: Department organization with employee profiles and messaging integration
- **Tasks & Todos**: Department-specific todo templates that can be linked to tasks for consistency
- **Time Entries**: Detailed time tracking with AI-powered parsing capabilities

**Display Logic:**
- **Precedence System**: Todo data takes priority over task data (todo.name || task.title pattern)
- **Retrospective Effects**: Admin changes to todos instantly update all linked task displays
- **Estimated Hours Logic**: Centralized helper functions implement todo.estimatedHours ?? task.estimatedHours ?? 0

### External Dependencies

**Database:**
- PostgreSQL for primary data storage with session management
- Drizzle ORM for type-safe database operations and migrations

**Authentication & Security:**
- BCrypt.Net-Next for password hashing
- Cookie-based session management with secure storage

**Development Tools:**
- Vite for frontend build tooling and hot module replacement
- Tailwind CSS for utility-first styling approach
- TypeScript for type safety across the entire application stack

**Messaging Integration:**
- Telegram Bot API integration for employee communication
- AI-powered message parsing for task data extraction
- Automated scheduling for daily task collection workflows

**UI Libraries:**
- Radix UI for accessible, unstyled component primitives
- shadcn/ui for pre-built styled components
- Lucide React for consistent iconography
- Custom CSS variables for comprehensive theming support