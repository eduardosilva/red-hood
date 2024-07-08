### Database Migration

To set up the database for the Red Hood app, follow these steps:

1. Open a terminal and navigate to the project directory.
2. Run the following command to generate database migration:

```bash
dotnet ef migrations add InitialCreate -o infrastructure/databases/migrations --project src/red-hood-api.csproj
```
3. Apply the migration to create the database:

```bash
dotnet ef database update --verbose --project src/red-hood-api.csproj
```