
# Event Management System

A web-based Event Management System developed using C#, ASP.NET MVC 5 and SQL Server. The application provides a platform for managing events, attendees and bookings, with role-based access for administrators and standard users.

The application is deployed on Microsoft Azure and supports both desktop and mobile devices.

## Live Application

https://event-management-system-001.azurewebsites.net

## Technologies Used

- C#
- ASP.NET MVC 5
- .NET Framework 4.8
- Entity Framework 6
- SQL Server / Azure SQL Database
- Microsoft ASP.NET Identity
- HTML5
- CSS3
- JavaScript
- Bootstrap
- MailKit
- Microsoft Azure

## Features

### User Management and Authentication
- User registration and login.
- Role-based access control (Admin and StandardUser).
- Secure password management.
- Forgot password and password reset functionality.
- Persistent login using Remember Me.

### Event Management
- Create, view, edit and delete events.
- Manage event information through an administrator dashboard.

### Attendee Management
- Create and manage attendee records.
- View attendee information.

### Booking Management
- Allow registered users to book events.
- View booking information.
- Admin approval and rejection of bookings.
- Booking status tracking.

### Email Notifications
- Registration email notifications.
- Booking confirmation and rejection emails.
- Contact form email notifications.
- Password reset emails.

### Contact Management
- Contact form for user enquiries.
- Save submitted messages.
- Administrator access to contact messages.

### Responsive Design
- Responsive interface for desktop and mobile devices.

## Database

The application uses SQL Server for data storage and Entity Framework 6 for database operations.

The production database is hosted on Microsoft Azure SQL Database.

## Cloud Deployment

The application is deployed using Microsoft Azure App Service, with Azure SQL Database providing the production database.

## Running the Project Locally

1. Clone this repository:

   `git clone YOUR_GITHUB_REPOSITORY_URL`

2. Open the solution file in Visual Studio.
3. Restore the NuGet packages.
4. Configure the local SQL Server connection string in Web.config.
5. Configure the required SMTP settings and the `EVENTMANAGEMENT_SMTP_PASSWORD` environment variable.
6. Apply the Entity Framework migrations using the Package Manager Console:

   `Update-Database`

7. Build and run the application using Visual Studio.

## Security

- Database credentials are configured separately in Azure.
- SMTP passwords are stored using environment variables.
- Azure publishing profiles and sensitive configuration files are excluded from source control.

## Project Purpose

This project was developed to demonstrate practical software development skills, including object-oriented programming, MVC architecture, database integration, authentication, role-based authorization, email integration and cloud deployment.

## Application Screenshots

### Home Page
![Home Page](Screenshots/HomePage.png)

### Login Page
![Login Page](Screenshots/Login.png)

### Register Page
![Register Page](Screenshots/Register.png)

### Admin Dashboard
![Admin Dashboard](Screenshots/AdminDashboard.png)

### Events Page
![Events Page](Screenshots/EventsPage.png)

### Booking Management
![Booking Management](Screenshots/BookingManagement.png)
