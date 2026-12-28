FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /src/backend/app
COPY bin/p3publish/ .
ENTRYPOINT ["dotnet","JobBoard.ResumeService.dll"]
