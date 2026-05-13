FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "./ConsoleApp2.csproj"
RUN dotnet build "ConsoleApp2.csproj" -c Release -o /app/build
RUN dotnet publish "ConsoleApp2.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:6.0 AS base
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ConsoleApp2.dll"]

