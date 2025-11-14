FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["SeasiaConnectSalary.WebAPI/SeasiaConnectSalary.WebAPI.csproj", "SeasiaConnectSalary.WebAPI/"]
RUN dotnet restore "SeasiaConnectSalary.WebAPI/SeasiaConnectSalary.WebAPI.csproj"
COPY . .
WORKDIR "/src/SeasiaConnectSalary.WebAPI"
RUN dotnet build "SeasiaConnectSalary.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SeasiaConnectSalary.WebAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SeasiaConnectSalary.WebAPI.dll"]
