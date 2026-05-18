# BookHub

## Description
BookHub is a web-based platform for selling books across multiple genres. The system supports browsing, detailed search and filtering, user accounts with ratings and wishlists, and an administrative interface for managing book data. The system is implemented as a RESTful Web API with a simple frontend.

The project consists of two main applications:
- **RESTful Web API** - Backend API with full CRUD operations
- **MVC Web Application** - Frontend with authentication and user management

# Technical Overview 

## Architecture

#### WebAPI (RESTful API)
- **Technology**: ASP.NET Core 8.0
- **Features**: 
  - RESTful endpoints for all core entities (Books, Authors, Genres, Publishers, Orders, Ratings, Users, Wishlists, GiftCards)
  - Swagger/OpenAPI documentation at `/swagger/index.html` (Development mode only)
  - Token-based authentication
  - XML/JSON response formatting
  - Request logging to SQLite database
  - Search functionality
  - Memory caching
  - File upload support
- **Controllers**: `AuthorController`, `BookController`, `GenreController`, `OrderController`, `PublisherController`, `RatingController`, `UserController`, `WishlistController`, `GiftCardController`, `SearchController`

#### WebMVC (Frontend Application)
- **Technology**: ASP.NET Core MVC 8.0
- **Features**:
  - User authentication with ASP.NET Core Identity
  - Account management (login, register, profile)
  - Razor views for dynamic content rendering
  - Responsive UI with Bootstrap
  - Shopping cart functionality (session-based)
  - Order management
  - Wishlist management
  - Book browsing and search
  - Gift card management
  - Session management
  - Memory caching
  - File upload support
- **Controllers**: `AccountController`, `HomeController`, `AuthorsController`, `BooksController`, `CartController`, `GenresController`, `GiftCardsController`, `MyOrdersController`, `OrdersController`, `RatingController`, `WishlistController`

### Business Layer (BL)
- **Purpose**: Contains business logic and orchestration
- **Components**:
  - **Services**: `AuthorService`, `BookService`, `GenreService`, `OrderService`, `PublisherService`, `RatingService`, `UserService`, `WishlistService`, `GiftCardService`, `SearchService`, `LogService`, `FileService`
  - **DTOs**: Separate DTOs for each entity (Author, Book, Genre, Order, OrderItem, Publisher, Rating, User, Wishlist, WishlistItem, GiftCard, GiftCardCoupon)
  - **Mappers**: Object mapping with Mapster library
  - **Helpers**: `OrderHelper` for order-related operations
  - **Common**: `PagedResult<T>` for pagination support

### Infrastructure Layer
- **Purpose**: Implements repository pattern for data access
- **Pattern**: Generic repository with specialized repositories for each entity
- **Repositories**: `IRepository<T>`, `IAuthorRepository`, `IBookRepository`, `IAuditBookRepository`, `IGenreRepository`, `IOrderRepository`, `IOrderItemRepository`, `IPublisherRepository`, `IRatingRepository`, `IUserRepository`, `IWishlistRepository`, `IWishlistItemRepository`, `IGiftCardRepository`, `IGiftCardCouponRepository`

### Data Access Layer (DAL)

#### DAL (API Database)
- **ORM**: Entity Framework Core 8.0
- **Database**: SQLite
- **Features**:
  - Lazy loading proxies
  - Bogus library for seed data generation
  - Separate migrations assembly (DAL.API.Migrations)
- **Models**: `Author`, `Book`, `Genre`, `Order`, `OrderItem`, `Publisher`, `Rating`, `RequestLog`, `User`, `Wishlist`, `WishlistItem`, `GiftCard`, `GiftCardCoupon`

#### DAL (MVC Database)
- **ORM**: Entity Framework Core 8.0 with Identity
- **Database**: SQLite (separate from API)
- **Features**:
  - ASP.NET Core Identity for user authentication
  - Separate migrations assembly (DAL.MVC.Migrations)
- **Models**: `LocalIdentityUser`, `User`, `BaseEntity`

### Testing Layer
- **BL.Tests**: Unit tests for business services
  - Test coverage for: `AuthorService`, `BookService`, `GenreService`, `OrderService`, `RatingService`, `PublisherService`, `UserService`, `WishlistService`, `GiftCardService`
  - Testing framework: xUnit with NSubstitute for mocking
- **TestUtilities**: Shared testing utilities and in-memory database helpers

### Middlewares

#### WebAPI Middlewares

The middleware pipeline executes in the following order:
1. **Request Logging Middleware**  
   Logs all incoming HTTP requests to a separate SQLite database (`logs.db`).  
   Captures request method, path, timestamp, and other relevant information.  
   Accessed via `LogService` for debugging, monitoring, and auditing API usage.

2. **HTTPS Redirection**  
   Redirects HTTP requests to HTTPS.

3. **Authorization**  
   ASP.NET Core authorization middleware.

4. **Token Authentication Middleware**  
   A token-based authentication mechanism for API security.  
   Incoming requests must include a valid bearer token to access protected API routes.  
   Configured in Swagger UI for easy testing.

5. **Response Format Middleware**  
   Transforms API responses to XML or JSON format based on client preferences.  
   The middleware checks the `Accept` header to determine the desired response format:
   - **Default**: Returns JSON responses
   - **Accept: application/xml**: Converts JSON responses to XML format
   - **Accept: text/xml**: Converts JSON responses to XML format
   
   The middleware handles various JSON structures (objects, arrays, primitives) and provides graceful error handling if transformation fails.

#### WebMVC Middlewares

The middleware pipeline executes in the following order:
1. **Request Logging Middleware**  
   Logs all incoming HTTP requests to a separate SQLite database (`logs.db`).  
   Similar to the API middleware, but tagged with "MVC" for identification.

2. **HTTPS Redirection**  
   Redirects HTTP requests to HTTPS.

3. **Static Files**  
   Serves static files from the `wwwroot` directory.

4. **Routing**  
   ASP.NET Core routing middleware.

5. **Authentication**  
   ASP.NET Core Identity authentication middleware.

6. **Authorization**  
   ASP.NET Core authorization middleware (all controllers require authentication by default).

7. **Session**  
   Session management middleware for shopping cart and user session data.


## Project Structure

```
BookHub.sln                          # Solution file containing all projects
│
├── WebAPI/                          # RESTful API application
│   ├── Controllers/                 # API controllers for each entity
│   ├── Middlewares/                 # Custom middleware (auth, logging, response format)
│   ├── Program.cs                   # Application entry point and configuration
│   └── appsettings.json            # Configuration (connection strings, logging)
│
├── WebMVC/                          # MVC web application
│   ├── Controllers/                 # MVC controllers (Account, Home)
│   ├── Views/                       # Razor views (Account, Home, Shared)
│   ├── Models/                      # View models
│   ├── wwwroot/                     # Static files (CSS, JS, images)
│   └── Program.cs                   # Application entry point with Identity setup
│
├── BL/                              # Business logic layer
│   ├── Services/                    # Service implementations
│   │   └── Interfaces/              # Service interfaces
│   ├── DTOs/                        # Data Transfer Objects for each entity
│   ├── Mappers/                     # Object mapping configuration
│   ├── Helpers/                     # Helper classes (OrderHelper)
│   ├── Common/                      # Common classes (PagedResult)
│   └── Middlewares/                 # Middleware components
│
├── Infrastructure/                  # Infrastructure layer
│   └── Repository/                  # Repository pattern implementations
│       ├── IRepository.cs           # Generic repository interface
│       ├── BaseRepository.cs        # Base repository implementation
│       └── [Entity]Repository.cs    # Specialized repositories
│
├── DAL/                             # Data access for API and MVC
│   ├── Models/                      # Entity models
│   ├── Data/                        # DbContext and configurations
│   └── Enums/                       # Enumeration types
│
├── DAL.API.Migrations/              # EF Core migrations for API database
│   └── Migrations/                  # Migration files
│
├── DAL.MVC.Migrations/              # EF Core migrations for MVC Identity database
│   └── Migrations/                  # Identity migration files
│
├── BL.Tests/                        # Unit tests for business layer
│   └── Services/                    # Service test classes
│
├── TestUtilities/                   # Shared testing utilities
│   └── Data/                        # Test data helpers
│
├── Dockerfile                       # Docker configuration for deployment
└── .gitlab-ci.yml                  # CI/CD pipeline configuration
```

## Technology Stack

- **Framework**: .NET 8.0
- **Web Frameworks**: ASP.NET Core Web API, ASP.NET Core MVC
- **ORM**: Entity Framework Core 8.0
- **Database**: SQLite (separate databases for API and MVC)
- **Authentication**: 
  - API: Custom token-based authentication
  - MVC: ASP.NET Core Identity
- **Object Mapping**: Mapster
- **Testing**: xUnit, NSubstitute, Entity Framework In-Memory
- **Data Generation**: Bogus (for seed data)
- **API Documentation**: Swagger/OpenAPI
- **Features**: Lazy Loading Proxies, Memory Caching, Session Management
- **CI/CD**: Configured via .gitlab-ci.yml (can be adapted for other platforms)

## Installation

Follow the steps below to set up and run the project locally.

### Requirements

Before you begin, make sure you have the following installed:

- **.NET 8.0**
  [Download here](https://dotnet.microsoft.com/en-us/download)
- **Git**

---

### Steps to Install and Run

1. **Clone the repository**
   ```bash
   git clone <your-repository-url>
   ```

2. **Navigate to the project directory**
   ```bash
   cd BookHub
   ```

3. **Restore dependencies**
   ```bash
   dotnet restore
   ```

4. **Run the Web API** (in one terminal)
   ```bash
   dotnet run --project WebAPI
   ```
   
   The API will be available at:
   - HTTPS: `https://localhost:7000`
   - HTTP: `http://localhost:5000`
   - Swagger UI: `https://localhost:7000/swagger/index.html`

5. **Run the MVC Web Application** (in another terminal)
   ```bash
   dotnet run --project WebMVC
   ```
   
   The web application will be available at:
   - HTTPS: `https://localhost:5001` (or check terminal output for exact port)

### Running Tests

Execute all unit tests:
```bash
dotnet test
```

Run tests for a specific project:
```bash
dotnet test BL.Tests/BL.Tests.csproj
```

## Docker Production Deployment

For production deployment using Docker Compose:

1. **Build and run with Docker Compose**
   ```bash
   docker compose up -d
   ```

   This will start both services:
   - **WebMVC**: Available at `http://localhost:8080`
   - **WebAPI**: Available at `http://localhost:5000`
   - **Swagger UI**: `http://localhost:5000/swagger/index.html` (Note: Swagger is only enabled in Development mode)

2. **Stop the services**
   ```bash
   docker compose down
   ```

3. **View logs**
   ```bash
   docker compose logs -f
   ```

The database files are persisted in Docker volumes (`webmvc-data` and `api-data`).

### Alternative: Individual Docker Builds

You can also build and run each service individually:

**WebAPI:**
```bash
docker build -f WebAPI/Dockerfile -t bookhub-api .
docker run -d -p 5000:80 -v api-data:/app/data --name bookhub-api bookhub-api
```

**WebMVC:**
```bash
docker build -f WebMVC/Dockerfile -t bookhub-mvc .
docker run -d -p 8080:80 -v webmvc-data:/app/data --name bookhub-mvc bookhub-mvc
```

## Database Configuration

The project uses **SQLite databases** for data persistence:

### API Databases
- **Main Database**: Stores all application data (books, authors, orders, etc.)
  - Development: `bookhub.db` (in WebAPI directory)
  - Production (Docker): `/app/data/bookhub.db` (in Docker volume)
- **Log Database**: Stores HTTP request logs
  - Development: `logs.db` (in WebAPI directory)
  - Production (Docker): `/app/data/logs.db` (in Docker volume)

### MVC Databases
- **Main Database**: Stores application data for MVC app (shared with Identity)
  - Development: `bookhub.db` (in WebMVC directory)
  - Production (Docker): `/app/data/bookhub.db` (in Docker volume)
- **Identity Database**: Uses the same database as the main database (ASP.NET Core Identity tables are in `bookhub.db`)
  - Note: The Identity system stores user authentication data in the same database as application data
- **Log Database**: Stores HTTP request logs
  - Development: `logs.db` (in WebMVC directory)
  - Production (Docker): `/app/data/logs.db` (in Docker volume)

### Database Migrations

Migrations are automatically applied on application startup. To manually create or apply migrations:

**For API Database:**
```bash
dotnet ef migrations add MigrationName --project DAL.API.Migrations/DAL.API.Migrations.csproj --startup-project WebAPI/WebAPI.csproj --context DAL.Data.DBContext --output-dir Migrations
dotnet ef database update --project DAL.API.Migrations --startup-project WebAPI --context DAL.Data.DBContext
```

**For MVC Identity Database:**
```bash
dotnet ef migrations add MigrationName --project DAL.MVC.Migrations/DAL.MVC.Migrations.csproj --startup-project WebMVC/WebMVC.csproj --context DAL.Data.DBContext --output-dir Migrations
dotnet ef database update --project DAL.MVC.Migrations --startup-project WebMVC --context DAL.Data.DBContext
```

## API Endpoints

The Web API exposes RESTful endpoints for the following resources:

- `/api/authors` - Author management
- `/api/books` - Book catalog and search
- `/api/genres` - Genre classification
- `/api/orders` - Order processing
- `/api/publishers` - Publisher information
- `/api/ratings` - Book ratings and reviews
- `/api/users` - User management
- `/api/wishlists` - User wishlists
- `/api/giftcards` - Gift card management
- `/api/search` - Search functionality

All endpoints support standard CRUD operations (GET, POST, PUT, DELETE) where applicable.

### Authentication

**WebAPI Authentication:**
API requests require a bearer token. Include it in the request header:
```
Authorization: Bearer TodoHardcodedToken123
```

You can test authenticated endpoints directly in Swagger UI by clicking "Authorize" and entering the token.

**WebMVC Authentication:**
The MVC application uses ASP.NET Core Identity for authentication. All controllers require authentication by default (except Account controller for login/register). Use the default admin account or register a new user to access the application.

## CI/CD Pipeline

The project includes a CI/CD pipeline configuration (`.gitlab-ci.yml`) with two stages:

1. **Build Stage**: Compiles the solution in Release configuration
2. **Test Stage**: Runs all unit tests

The pipeline runs automatically on each push to the repository.

## Authors
- **xdekany**  
- **xpiatkov**  
- **xcech3**


## Project Status

BookHub is a fully functional prototype showcasing modern web development practices with .NET.

> ⚙️ **Status:** Functional Prototype  
> 💡 **Current Features:** Full CRUD operations, authentication, shopping cart, wishlists, gift cards, search, file uploads, and comprehensive MVC frontend.

## Use case diagram
![alt text](image.png)

The **use case diagram** illustrates the main interactions between users and the system.  
It identifies key actors and the operations they can perform.  

## Data model
![alt text](BookHub.png)

The **data model diagram** (ERD) describes the structure of the relational database used in the application.  
It defines the main entities, their attributes, and relationships between them.

Key aspects of the data model:
- Each entity (e.g., `Book`, `Author`, `User`, `Order`) corresponds to a table in the database.  
- Relationships (one-to-many, many-to-many) define how entities interact — for example, an **author can have multiple books**, and a **user can create multiple orders**.
- The model is implemented via **Entity Framework Core**, which automatically maps these relationships to the database schema.
