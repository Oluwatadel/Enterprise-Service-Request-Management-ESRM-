FROM node:22-alpine AS tailwind-build

WORKDIR /src

COPY ["Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS)/package.json", "./"]
COPY ["Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS)/package-lock.json", "./"]
RUN npm ci

COPY ["Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS)/", "./"]
RUN npm run css:build


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish

WORKDIR /src

COPY ["Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS).csproj", "app/"]
RUN dotnet restore "app/Enterprise Service Request Management System (ESRMS).csproj"

COPY ["Enterprise Service Request Management System (ESRMS)/Enterprise Service Request Management System (ESRMS)/", "app/"]
COPY --from=tailwind-build /src/wwwroot/css/tailwind.css "app/wwwroot/css/tailwind.css"

WORKDIR /src/app
RUN dotnet publish "Enterprise Service Request Management System (ESRMS).csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app
COPY --from=publish /app/publish .

RUN mkdir -p /var/data/keys

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Data Source=/var/data/esrms.db"
ENV DataProtection__KeysPath=/var/data/keys

EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet 'Enterprise Service Request Management System (ESRMS).dll' --urls http://0.0.0.0:${PORT:-10000}"]
