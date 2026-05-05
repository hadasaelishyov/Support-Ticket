# Ticket Support System

Full-stack support ticket management system built with Angular and ASP.NET Core Web API.

## Features

- Public ticket creation
- Ticket tracking by unique GUID
- Admin ticket management screen
- Status filtering and free-text search
- Status update
- Resolution text update
- Image upload
- Data persistence using JSON file
- Email service integration with Gmail SMTP

## Architecture

### Backend

The backend is divided into clear layers:

- Models - internal domain entities
- DTOs - request and response contracts
- Repositories - JSON file data access
- Services - business logic
- Apis - Minimal API endpoints

### Frontend

The Angular client is divided into:

- Pages - screens/components
- Services - API communication
- Models - client-side interfaces

## Data Storage

Tickets are stored in a JSON file on the server side.
Uploaded images are stored under `wwwroot/uploads`, while the JSON file stores only the image metadata and relative path.

## Email Handling

The system includes a Gmail SMTP email service.
Email sending is handled as a secondary operation, so ticket creation and updates do not fail if email sending fails.

## Main Routes

### Backend

- POST `/api/tickets`
- GET `/api/tickets/{id}`
- GET `/api/tickets`
- PUT `/api/tickets/{id}/status`
- PUT `/api/tickets/{id}/resolution`

### Frontend

- `/`
- `/create-ticket`
- `/track-ticket`
- `/tickets/:id`
- `/admin/tickets`