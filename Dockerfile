FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY cybunnymq.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish cybunnymq.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

ENTRYPOINT ["dotnet", "cybunnymq.dll"]
CMD ["caretaker"]
