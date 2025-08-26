FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2022 AS build
WORKDIR /app
COPY packages.config .
COPY *.csproj .
RUN nuget restore -PackagesDirectory packages
COPY . .
RUN msbuild /p:Configuration=Release

FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2022
SHELL ["powershell", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

# Diretórios de logs
RUN mkdir "C:\inetpub\wwwroot\Log"; \
    mkdir "C:\inetpub\wwwroot\logs"; \
    mkdir "C:\inetpub\wwwroot\App_Data"

RUN icacls "C:\inetpub\wwwroot\Log" /grant 'Everyone:(OI)(CI)F'; \
    icacls "C:\inetpub\wwwroot\logs" /grant 'Everyone:(OI)(CI)F'; \
    icacls "C:\inetpub\wwwroot\App_Data" /grant 'Everyone:(OI)(CI)F'

# Cópia da aplicação
COPY --from=build /app/ C:/inetpub/wwwroot

# Removendo arquivos desnecessários
RUN Remove-Item -Force -Recurse -ErrorAction SilentlyContinue C:\inetpub\wwwroot\packages; \
    Remove-Item -Force -Recurse -ErrorAction SilentlyContinue C:\inetpub\wwwroot\obj; \
    Remove-Item -Force -ErrorAction SilentlyContinue C:\inetpub\wwwroot\*.md; \
    Remove-Item -Force -ErrorAction SilentlyContinue C:\inetpub\wwwroot\*.bat; \
    Remove-Item -Force -ErrorAction SilentlyContinue C:\inetpub\wwwroot\*.sln; \
    Remove-Item -Force -ErrorAction SilentlyContinue C:\inetpub\wwwroot\*.csproj; \
    Remove-Item -Force -ErrorAction SilentlyContinue C:\inetpub\wwwroot\Dockerfile*

WORKDIR /inetpub/wwwroot/

EXPOSE 80
