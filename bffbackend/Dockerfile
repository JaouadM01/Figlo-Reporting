FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# Install necessary packages before switching users
RUN apt update \
&& apt install -y sudo libxkbcommon-x11-0 libc6 libc6-dev libgtk2.0-0 libnss3 libatk-bridge2.0-0 libx11-xcb1 libxcb-dri3-0 libdrm-common libgbm1 libasound2 libxrender1 libfontconfig1 libxshmfence1 libgdiplus libva-dev
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Create build argument so the nuget access token can be provided.
ARG ARG_GLOBAL_PROJECT_NAME
ARG ARG_ACCESS_TOKEN 
# Set as environment variable within this Docker run. Dotnet will use this variable to replace the token (%ACCESS_TOKEN%) in the nuget.config
ENV ENV_ACCESS_TOKEN=${ARG_ACCESS_TOKEN}
ENV ENV_PROJECT_NAME=${ARG_GLOBAL_PROJECT_NAME}

# Copy the entire solution
COPY . .

# Restore the packages
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore --configfile nuget.config "${ENV_PROJECT_NAME}/${ENV_PROJECT_NAME}.csproj" -v diag

# Set the working directory to the project we want to build
WORKDIR "/src/${ENV_PROJECT_NAME}"  

# Build the projects
FROM build AS publish
ARG ARG_GLOBAL_PROJECT_NAME
ENV ENV_PROJECT_NAME=${ARG_GLOBAL_PROJECT_NAME}
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish --no-restore "${ENV_PROJECT_NAME}.csproj" -c Release -o /app/publish

FROM base AS final
ARG ARG_GLOBAL_PROJECT_NAME
ENV ENV_PROJECT_NAME=${ARG_GLOBAL_PROJECT_NAME}
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT dotnet "${ENV_PROJECT_NAME}.dll"