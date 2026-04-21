# Social Connect Fullstack website

## Architecture

### FE

1. React
2. Typescript
   (simplest without any ui framework)

### BE

1. .NET Core 10 - Minimal API
2. Entity Framework
3. PostgreSQL
   (Simplest allow connect, store user-social information)

## Requierements

### Connect

1. Connect Discord via OAuth2
2. From token get discord user information
3. Redirect URI is a FE URI which show a popup modal which call BE API to store discord user information

### Join chanel

1. If user never connect Discord before, connect Discord. Else Join discord chanel

## Note

If you have any confuse please answer be before do anything

**Output**: plan.md which is planning to implement fullstack website
