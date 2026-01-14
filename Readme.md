This an API for an e-commerce platform, developed in C# using .NET 8. It provides a robust backend for managing products, users, and shopping carts. The API follows RESTful principles and uses JWT for authentication, ensuring secure and scalable operations. It integrates with a PostgreSQL database via Entity Framework Core and includes features like pagination, soft deletes, and role-based access control.

The project is structured to be easily extensible and maintainable, with a clear separation of concerns between controllers, services, repositories, and data models.

## Features

-   **User Authentication**: Secure user registration and login using JWT tokens.
-   **Role-Based Access Control**: Differentiated access for administrators and customers.
-   **Product Management**: CRUD operations for products, with exclusive access for administrators.
-   **Shopping Cart**: Operations to add, view, and remove items from the shopping cart.
-   **Pagination**: Efficient data loading for product lists.
-   **Soft Deletes**: Products are marked as deleted without being permanently removed from the database.

## Technologies Used

-   **.NET 8**: The main framework for building the API.
-   **Entity Framework Core**: For data access and management.
-   **PostgreSQL**: The relational database used.
-   **JWT (JSON Web Tokens)**: For secure authentication.
-   **ASP.NET Core Identity**: For user and role management.
-   **Swagger/OpenAPI**: For API documentation and testing.

## API Endpoints

### Authentication

-   `POST /api/auth/register`: Register a new user.
-   `POST /api/auth/login`: Log in a user and get a JWT token.

### Products

-   `GET /api/products`: Get a paginated list of products.
-   `GET /api/products/{id}`: Get a product by its ID.
-   `POST /api/products`: Create a new product (Admin only).
-   `PUT /api/products/{id}`: Update an existing product (Admin only).
-   `DELETE /api/products/{id}`: Soft delete a product (Admin only).

### Shopping Cart

-   `GET /api/cart`: Get the current user's shopping cart.
-   `POST /api/cart/items`: Add an item to the cart.
-   `DELETE /api/cart/items/{productId}`: Remove an item from the cart.
-   `DELETE /api/cart`: Clear the entire shopping cart.

## Getting Started

To get the project up and running on your local machine, follow these steps:

1.  **Clone the repository**:
    ```sh
    git clone https://your-repository-url.com
    ```
2.  **Configure the database**:
    -   Make sure you have PostgreSQL installed and running.
    -   Rename `appsettings.json.example` to `appsettings.json`.
    -   Update the connection string in `appsettings.json` with your database credentials.
3.  **Apply migrations**:
    ```sh
    dotnet ef database update
    ```
4.  **Run the application**:
    ```sh
    dotnet run
    ```
The API will be available at `https://localhost:5001`. You can use the Swagger UI at `https://localhost:5001/swagger` to explore and test the endpoints.
