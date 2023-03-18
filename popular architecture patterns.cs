There are several popular architecture patterns used in .NET Core applications. Here are some of the most commonly used architecture patterns:

Model-View-Controller (MVC) - This is the most popular architecture pattern used in building .NET Core web applications. It separates the application into three interconnected components: Model, View, and Controller.
The Model represents the data and business logic of the application.
The View is responsible for presenting data to the user in a user-friendly manner.
The Controller acts as a mediator between the View and the Model, handling user input and updating the View based on changes in the Model.
Model-View-ViewModel (MVVM) - This architecture pattern is specifically designed for building user interfaces in WPF, Silverlight, and other XAML-based technologies.
The Model contains the data and business logic of the application.
The View is responsible for presenting data to the user.
The ViewModel acts as an intermediary between the View and the Model, providing data-binding functionality and handling user input.
Domain-Driven Design (DDD) - This is an architecture pattern that focuses on the business domain of the application. It emphasizes the importance of building a shared understanding of the domain between developers, domain experts, and stakeholders.
The domain layer contains the application's entities and business logic.
The application layer contains the use cases and business rules that apply to the domain.
The infrastructure layer provides services such as logging, configuration, and caching.
Clean Architecture - This architecture pattern emphasizes the separation of concerns and the independence of the application's layers.
The Domain layer contains the application's entities and business logic.
The Application layer contains the use cases and business rules that apply to the domain.
The Infrastructure layer provides services such as logging, configuration, and caching.
The Presentation layer handles the user interface and user interaction.