# Ovolt & Sharz Admin Panel

Multi-brand admin panel for managing Ovolt EV charging network and Sharz B2B energy solutions.

## Features

### Multi-Brand Management
- **Ovolt**: EV charging stations, forms, analytics
- **Sharz**: Products, quotes, B2B solutions, inventory management

### Core Functionality
- **Authentication & Authorization**: JWT-based with role-based permissions
- **Forms Management**: Handle contact forms, fleet inquiries, solution requests
- **Product Catalog**: Comprehensive product management for Sharz B2B solutions
- **Station Management**: EV charging station monitoring and management
- **Analytics Dashboard**: Cross-brand analytics and reporting
- **User Management**: Admin users with brand-specific access control

## Technology Stack

### Backend (.NET 8)
- **ASP.NET Core 8** - Web API framework
- **Entity Framework Core** - ORM with MySQL database
- **JWT Authentication** - Secure API authentication
- **Swagger** - API documentation
- **BCrypt** - Password hashing

### Frontend (React + TypeScript)
- **React 18** - Modern React with hooks
- **TypeScript** - Type-safe JavaScript
- **Tailwind CSS** - Utility-first CSS framework
- **Vite** - Fast build tool
- **Axios** - HTTP client for API calls
- **React Router** - Client-side routing

## Project Structure

```
admin_panel/
├── AdminPanel/                 # .NET 8 Backend
│   ├── Controllers/           # API controllers
│   ├── Models/               # Entity models
│   ├── Services/             # Business logic
│   ├── Data/                 # Database context
│   ├── DTOs/                 # Data transfer objects
│   ├── Constants/            # Application constants
│   └── Program.cs            # Application entry point
├── frontend/                  # React Frontend
│   ├── src/
│   │   ├── components/       # Reusable UI components
│   │   ├── pages/           # Page components
│   │   ├── services/        # API services
│   │   └── ...
│   └── package.json
└── README.md
```

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- MySQL 8.0+

### Backend Setup

1. **Navigate to AdminPanel directory**:
   ```bash
   cd AdminPanel
   ```

2. **Install dependencies**:
   ```bash
   dotnet restore
   ```

3. **Update database connection string** in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=admin_panel_db;User=root;Password=yourpassword;"
     }
   }
   ```

4. **Create database migration**:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the backend**:
   ```bash
   dotnet run
   ```

The API will be available at: `https://localhost:5001` or `http://localhost:5000`

### Frontend Setup

1. **Navigate to frontend directory**:
   ```bash
   cd frontend
   ```

2. **Install dependencies**:
   ```bash
   npm install
   ```

3. **Update environment variables** in `.env.development`:
   ```
   VITE_API_URL=http://localhost:5000
   ```

4. **Run the frontend**:
   ```bash
   npm run dev
   ```

The frontend will be available at: `http://localhost:5173`

## API Documentation

Once the backend is running, visit:
- **Swagger UI**: `http://localhost:5000/swagger`

## User Roles & Permissions

### Roles
- **super_admin**: Full access to all features across both brands
- **admin**: Full access within assigned brand(s)
- **brand_manager**: Content and form management for assigned brand
- **product_manager**: Product catalog and inventory (Sharz only)
- **sales_manager**: Leads, quotes, customer management (Sharz only)
- **editor**: Content management for assigned brands
- **support**: Form management and basic content access
- **analyst**: Analytics and reporting access

### Brand Access
Users can have access to:
- **Ovolt**: EV charging platform
- **Sharz**: B2B energy solutions platform
- **Both**: Cross-brand management

## Key Features Implementation

### Based on Roadmap (admin.v2.md)
- ✅ Multi-brand authentication system
- ✅ JWT-based authorization with role-based permissions
- ✅ Database models for Products, Stations, Forms, Users
- ✅ API structure following REST conventions
- ✅ React frontend with Tailwise template
- ✅ Environment configuration for development/production
- 🚧 CRUD operations for core entities
- 🚧 Dashboard analytics
- 🚧 Form management interface
- 🚧 Product catalog management

### API Endpoints Structure
Following the roadmap specification:
- `/api/admin/v1/auth/*` - Authentication endpoints
- `/api/admin/v1/dashboard/*` - Dashboard and analytics
- `/api/admin/v1/forms/*` - Form submissions management
- `/api/admin/v1/products/*` - Product catalog (Sharz)
- `/api/admin/v1/stations/*` - Station management
- `/api/admin/v1/users/*` - User management

## Development Notes

### Database Design
- Uses MySQL with JSON columns for flexible data storage
- Supports multi-brand data separation
- Audit trails for all major entities

### Security Features
- JWT token authentication
- Password hashing with BCrypt
- CORS configuration for frontend access
- Role-based authorization on API endpoints

### Frontend Architecture
- Component-based React architecture
- TypeScript for type safety
- Axios with interceptors for API calls
- Token management and automatic refresh

## Next Steps

1. **Database Seeding**: Create initial admin users and sample data
2. **Complete API Implementation**: Finish all CRUD operations
3. **Frontend Pages**: Build all management interfaces
4. **Testing**: Add unit and integration tests
5. **Deployment**: Configure production environment
6. **Documentation**: Expand API and user documentation

## License

This project is proprietary to Ovolt and Sharz platforms.