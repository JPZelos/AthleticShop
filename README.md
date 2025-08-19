## Solution AthleticShop

**Summary**

The objective of this thesis is the development of a comprehensive e-commerce website focused on the sale of sporting goods. The project is undertaken within the framework of the Department of **Computer Engineering and Informatics, School of Engineering, University of West Attica**, and aims to highlight best practices in the design and implementation of web-based commercial applications.

The solution consists of the following projects (AtS.Core, AtS.Data, AtS.Services, AtS.Web, AtS.Web.Framework).

All the projects of the application have the acronym (AtS.) as a prefix in their namespace.

The application’s architecture is based on the Dependency Injection Design Pattern and is divided into 5 layers, separated into two Solution Folders (Libraries, Presentation), which do not define namespaces but assist in the easy organization of the projects within the Solution Explorer.

### Read me, before you start, Install DataBase ###

To install the **Athletic Shop** project, clone this repository.
Open the **Ats.Web** project's **web.config** file and change the existing connection string as follows:

### Change the connection string ###

	<add name="AtsContext" 
	connectionString="Data Source=[YOUR-SQL-SERVER];Initial Catalog=[DB-NAME];user id=[DB-USER];password=[DB-PASSWORD];
	Integrated Security=False;Persist Security Info=False;Connection Timeout=5"
	providerName="System.Data.SqlClient" />
<ul>
	<li><strong>[YOUR-SQL-SERVER]</strong>, The full name of the MS SQL Server you are using, MS SQL Server 2019 is recommended;</li>
	<li><strong>[DB-NAME]</strong>, the name of the database, whatever you want.</li>
	<li><strong>[DB-USER]</strong>, the username that has rights to create and manage the database, for local use for development, usually sa.</li>
	<li><strong>[DB-PASSWORD]</strong>, the user's password.</li>
</ul>

### Build and Run ###
<ul>
	<li>Create the database with the name you gave in the connection string.</li>
	<li>Make sure the <strong>Ats.Web</strong> project is the startup project, otherwise select it, right-click and give the command <strong>Set as Startup Project.</strong></li>
	<li>Build the solution, it build the tables and inserts sample data.</li>
	<li>Run the <strong>Ats.Web</strong> project with <strong>F5</strong>.</li>
	<li>To login as Administrator choose Login from Header menu and in Login page use the following credentials:</li>
	<li>Username: <strong>admin</strong></li>
	<li>Password: <strong>123</strong></li>
</ul>

## Creation of the Solution Projects

**Libraries**

**AtS.Core (class library .NETFramework 4.7.2)**  
Contains the core classes and interfaces that are common to all other projects, as well as the entity classes representing the application’s domain, which will form the schema of the database.

**AtS.Data (class library .NETFramework 4.7.2)**  
Contains the necessary mappings between entity classes, such as relationships, restrictions, etc.

Includes all the essential classes for communication with the chosen database (MS SQL Server 2019) and the required classes for generating the database from the core.domain classes. For this purpose, the EntityFramework 6.0 library with the Code First architecture will be used.

**AtS.Services (class library .NETFramework 4.7.2)**  
Contains classes that act as the intermediary between the database data and the data required by the presentation project.

All classes end with the suffix …Service, and each one implements its own interface.

**Presentation**

**AtS.Web (web project ASP.NET Web Application – Web.Mvc 5.2.7.0)**  
Will contain the static files required for the presentation, the main class to initialize the MVC application (Global.asax), the _Controllers_ folder with the controllers, the _Models_ folder with the necessary view models, the _Views_ folder with the views in _.cshtml_, and the _web.config_ file to configure the MVC application.

The project will include two areas: _web_ and _admin_. The _web_ area will be accessible to both anonymous users and authenticated customers, while the _admin_ area will only be accessible to authenticated administrator users.

**AtS.Web.Framework (class library .NETFramework 4.7.2)**  
Will contain classes and helpers that are common across all MVC projects, specifically within the _web_ and _admin_ areas.

## Dependencies between layers

AtS.Core: None

AtS.Data: AtS.Core

AtS.Service: Ats.Core, AtS.Data

AtS.Web: Ats.Core, AtS.Data, AtS.Service, AtS.Web.Framework

AtS.Web.Framework: Ats.Core, AtS.Data, AtS.Service

### Data/IRepository

IRepository an interface that we must create so our Repositories classes for the specific entities (classes that represent database tables) inherit from. It will gives us a reliable class hierarchy to work with.

It must define the generic methods for fetch records from database and methods that serve GRUD (Greate, Read, Update, Delete).

### Domain

Folder that will contain the entity classes that will make up the database schema that will be created by the Code-First technique.

### Fakes

Folder that will contain classes that fake replicate the **HttpRequest, HttpResponse, HttpContext, HttpSessionState**. These classes may be used for Unit Test, if we decide these in the future.

### Infrastructure

Folder that will contain classes that define core features for Dependency Injection Resolver (**Autofac**) and **AutoMapper** a simple little library built to solve a deceptively complex problem - getting rid of code that mapped one object to another.

**IEngine** interface and **Engine** (AtsEngine) classe implementing this interface serve as a portal for the various services composing the AthleticShop engine. Edit functionality, modules and implementations access most AthleticShop functionality through this interface.

**ITypeFinder** interface, Classes implementing this interface will provide information about types to various services in the **AthleticShop** engine.

**AppDomainTypeFinder** : _ITypeFinder_, class that finds types needed by AthleticShop by looping assemblies in the currently executing AppDomain. Only assemblies whose names matches certain patterns are investigated and an optional list of assemblies referenced by are always investigated.

**WebAppTypeFinder** : _ITypeFinder_, class that provides information about types in the current web application. Optionally this class can look at all assemblies in the bin folder.

EngineContext class, Initializes a static instance of the AthleticShop factory.

**Singleton&lt;T&gt;**, A statically compiled "singleton" used to store objects throughout the lifetime of the app domain. Not so much singleton in the pattern's sense of the word as a standardized way to store single instances.

### In Ats.Core Namespace the following classes

**CommonHelper** class that will represent a common helper for methods like IsValidIpAddress, IsValidIpAddress, GenerateRandomDigitCode, GenerateRandomInteger e.t.c.

**Static class** Extensions, that will extend strings, booleans, numbers, and other basic types.

**Abstract class BaseEntity**. Base class for entities, it defines a int Id. It will allow as to collect entity classes.

**IWebHelper** interface, and **WebHelper** class that implements it. Will define and implement methods such as GetUrlReferrer, GetCurrentIpAddress, GetThisPageUrl, ServerVariables, IsCurrentConnectionSecured e.t.c.

**Static class** MimeTypes. Collection of MimeType Constants for using to avoid Typos If needed MimeTypes.

AtsException class that inherits from Exception class and will some more functionality.

**AtS.Data (class library .NETFramework 4.7.2)**

The Ats.Data project will contains classes that serves to database access. The Ats.Data library will help us to separate data-access logic for business objects. We will use the Code-First approach.

Then we use EntityFramework to generate the entity classes. Then we can query our db objects using LINQ.

### Mapping folder

Folder that will contains **AtsEntityTypeConfiguration&lt;T&gt; : EntityTypeConfiguration&lt;T&gt;** custom implementation in order to mapping entity classes to db tables and corresponting relationships.

Also all mapping configurations entity classes, must have as name rule the following convention: <_ClassName_\>**Map**.

**In Ats.Data namespace**

**public interface IDbContext**

Will define the methods that implemented by **AtsContext** class, **a bridge between our entity classes and the database**.

**public class AtsContext : DbContext, IDbContext**

Object context that will inherits form System.Data.Entity.DbContext and implements the IDbContext interface. DbContext is the primary class that is responsible for interacting with the database.

**public class EfRepository&lt;T&gt; : IRepository&lt;T&gt; where T : BaseEntity**

Generic class that will have methods for fetch records from database and methods that serve GRUD (Greate, Read, Update, Delete) operations.

**AtS.Services** **(class library .NETFramework 4.7.2)**

In Ats architecture, this is the last layer of application core projects library. This project has a dependency on all other projects that belong to application core library. This project contains a set of core services, business logic, validations, or calculations related to the data if needed. This layer contains service classes and follows a repository pattern to expose its features or functionalities.

Classes will be organized per Entity that serves or functionality that implements.

**Authentication**

Will contain the **IAuthenticationService** interface and **FormsAuthenticationService** concrete class that authenticate, Sign in, Sign Out and GetAuthenticatedCustomer methods.

**Categories**

Will contain **ICategoryService** interface and **CategoryService** concrete class that implement it with basic methods such as (GetAllCategories, GetCategoryById).

**Customers**

Will contain **ICustomerService** interface and **CustomerService** concrete class that implement it with CRUD methods and some other methods.

**Installation**

Will contain the necessary classes to install the database and add sample data to it. For these purposes the **IInstallationService** interface and **InstallationService** methods will create the database and **FakeProductFactory** class with **Bogus 34.0.2 NuGet** library in order to help create random fake products and classes.

**Orders**

Will contain **IShoppingCartService** interface and **ShoppingCartService** concrete class that implement the basic CRUD methods as also methods to migrate shopping cart items from guest customer to registered and so on.

**Products**

Will contain **IProductService** interface and **ProductService** concrete class that implement it with CRUD methods and other methods such as (GetProductPrice, GetProductsByCategory). Also will have the **FakeProductFactory** classes that has all the necessary properties and methods to create fake categories and products as real as possible to the concept of an Athletic Shop project.

**Security**

Will contain the **IPermissionService** interface and **PermissionService** concrete class that implements methods that will provide the necessary rights to users based on the role they belong to. It also defines the basic permissions for the basic roles defined in the application: Guests, Registered and Administrators.

**Seo**

Will contain Search Engine Optimization Extensions such as convert Greek Phrases to Latin friendly Urls (SeName) and get of that the corresponding rute.

**AtS.Web.Framework (class library .NETFramework 4.7.2)**

**Controllers folder**

Will contain **AdminAuthorizeAttribute :FilterAttribute, IAuthorizationFilter** that checks the perimissions on **AtS.Web.Controllers.AdminController** actions.

We need also FormValueRequiredAttribute **: ActionMethodSelectorAttribute**, Attribute to validate whether a certain form name (or value) was submitted. We can, with this technique, decide which actions must be taken.

**DependencyRegistrar : IDependencyRegistrar** class will conain all Autofac registrations. Inside of AtsEngine it calls configure on the **ContainerManager**. Inside of the configure call it reflects all implementations of **IDependencyRegistrar** and registers dependencies. This code must be executed once during the life of the application and that will be when the application first starts.

WebWorkContext will implementation of the **IWorkContext** interface.

This class implements the application's user handling. Each anonymous user is registered as a **Customer** with a **Guest** role and a cookie is stored depending on the duration chosen by the user. So, the visitor has all his history and preferences: all user/customer data, language (provision for multilingual version), basket, and in the next version currency and wish list. If the anonymous user registers or logins, all the above data will be migrated.