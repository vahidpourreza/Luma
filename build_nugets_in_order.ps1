# PowerShell script to build and pack Luma NuGet packages in dependency order

$ErrorActionPreference = "Stop"
$BaseDir = "D:\2.GitHub\Luma"
$OutputDir = "$BaseDir\Onion\nuget-packages"

# Create output directory
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Luma NuGet Package Build Order" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Clean previous packages
Write-Host "Cleaning previous packages..." -ForegroundColor Yellow
Remove-Item "$OutputDir\*.nupkg" -Force -ErrorAction SilentlyContinue

# Function to build and pack a project
function Build-AndPack {
    param(
        [string]$ProjectPath,
        [string]$Name
    )

    Write-Host "[$Name]" -ForegroundColor Green
    Write-Host "  Building: $ProjectPath" -ForegroundColor Gray

    # Build
    dotnet build "$ProjectPath" -c Release --nologo
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ❌ Build failed!" -ForegroundColor Red
        exit 1
    }

    # Pack
    dotnet pack "$ProjectPath" -c Release --no-build --output "$OutputDir" --nologo
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ❌ Pack failed!" -ForegroundColor Red
        exit 1
    }

    Write-Host "  ✅ Success" -ForegroundColor Green
    Write-Host ""
}

# LEVEL 1: Abstractions (no dependencies on other Luma packages)
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 1: Abstractions" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Caching.Abstractions\Luma.Extensions.Caching.Abstractions.csproj" "Caching.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.ChangeDataLog.Abstractions\Luma.Extensions.ChangeDataLog.Abstractions.csproj" "ChangeDataLog.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.DependencyInjection.Abstractions\Luma.Extensions.DependencyInjection.Abstractions.csproj" "DependencyInjection.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Events.Abstractions\Luma.Extensions.Events.Abstractions.csproj" "Events.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Logger.Abstractions\Luma.Extensions.Logger.Abstractions.csproj" "Logger.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.MessageBus.Abstractions\Luma.Extensions.MessageBus.Abstractions.csproj" "MessageBus.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.ObjectMappers.Abstractions\Luma.Extensions.ObjectMappers.Abstractions.csproj" "ObjectMappers.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Serializers.Abstractions\Luma.Extensions.Serializers.Abstractions.csproj" "Serializers.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Translations.Abstractions\Luma.Extensions.Translations.Abstractions.csproj" "Translations.Abstractions"
Build-AndPack "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.UsersManagement.Abstractions\Luma.Extensions.UsersManagement.Abstractions.csproj" "UsersManagement.Abstractions"

# LEVEL 2: Utilities and Core Domain (depends on Abstractions)
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 2: Utilities & Core" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Onion\src\1.Utilities\Luma.Utilities\Luma.Utilities.csproj" "Utilities"
Build-AndPack "$BaseDir\Onion\src\2.Core\Luma.Core.Domain.Toolkits\Luma.Core.Domain.Toolkits.csproj" "Core.Domain.Toolkits"
Build-AndPack "$BaseDir\Onion\src\2.Core\Luma.Core.Domain\Luma.Core.Domain.csproj" "Core.Domain"

# LEVEL 3: Core Contracts and RequestResponse
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 3: Core Contracts & RequestResponse" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Onion\src\2.Core\Luma.Core.Contracts\Luma.Core.Contracts.csproj" "Core.Contracts"
Build-AndPack "$BaseDir\Onion\src\2.Core\Luma.Core.RequestResponse\Luma.Core.RequestResponse.csproj" "Core.RequestResponse"

# LEVEL 4: Infrastructure Data Layer
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 4: Infrastructure Data" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql\Luma.Infra.Data.Sql.csproj" "Infra.Data.Sql"
Build-AndPack "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql.Commands\Luma.Infra.Data.Sql.Commands.csproj" "Infra.Data.Sql.Commands"
Build-AndPack "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql.Queries\Luma.Infra.Data.Sql.Queries.csproj" "Infra.Data.Sql.Queries"

# LEVEL 5: Core ApplicationServices
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 5: Core ApplicationServices" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Onion\src\2.Core\Luma.Core.ApplicationServices\Luma.Core.ApplicationServices.csproj" "Core.ApplicationServices"

# LEVEL 6: Extensions Implementations
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 6: Extensions Implementations" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Caching
Build-AndPack "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.InMemory\Luma.Extensions.Caching.InMemory\Luma.Extensions.Caching.InMemory.csproj" "Caching.InMemory"
Build-AndPack "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.Distributed.Redis\Luma.Extensions.Caching.Distributed.Redis\Luma.Extensions.Caching.Distributed.Redis.csproj" "Caching.Distributed.Redis"
Build-AndPack "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.Distributed.Sql\Luma.Extensions.Caching.Distributed.Sql\Luma.Extensions.Caching.Distributed.Sql.csproj" "Caching.Distributed.Sql"

# ChangeDataLog
Build-AndPack "$BaseDir\Extensions\Databases\Luma.Extensions.ChangeDataLog\Luma.Extensions.ChangeDataLog.Hamster\Luma.Extensions.ChangeDataLog.Hamster.csproj" "ChangeDataLog.Hamster"
Build-AndPack "$BaseDir\Extensions\Databases\Luma.Extensions.ChangeDataLog\Luma.Extensions.ChangeDataLog.Sql\Luma.Extensions.ChangeDataLog.Sql.csproj" "ChangeDataLog.Sql"

# DependencyInjection
Build-AndPack "$BaseDir\Extensions\DependencyInjection\Luma.Extensions.DependencyInjection\Luma.Extensions.DependencyInjection\Luma.Extensions.DependencyInjection.csproj" "DependencyInjection"

# Events
Build-AndPack "$BaseDir\Extensions\Events\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher.csproj" "Events.PollingPublisher"
Build-AndPack "$BaseDir\Extensions\Events\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher.Dal.Dapper\Luma.Extensions.Events.PollingPublisher.Dal.Dapper.csproj" "Events.PollingPublisher.Dal.Dapper"
Build-AndPack "$BaseDir\Extensions\Events\Luma.Extensions.Events.Outbox\Luma.Extensions.Events.Outbox.Dal.EF\Luma.Extensions.Events.Outbox.Dal.EF.csproj" "Events.Outbox.Dal.EF"

# MessageBus
Build-AndPack "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.csproj" "MessageBus.MessageInbox"
Build-AndPack "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper.csproj" "MessageBus.MessageInbox.Dal.Dapper"
Build-AndPack "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ.csproj" "MessageBus.RabbitMQ"

# ObjectMappers
Build-AndPack "$BaseDir\Extensions\ObjectMappers\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper.csproj" "ObjectMappers.AutoMapper"

# Serializers
Build-AndPack "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus.csproj" "Serializers.EPPlus"
Build-AndPack "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft.csproj" "Serializers.Microsoft"
Build-AndPack "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft.csproj" "Serializers.NewtonSoft"

# Translations
Build-AndPack "$BaseDir\Extensions\Translations\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot.csproj" "Translations.Parrot"

# UsersManagement
Build-AndPack "$BaseDir\Extensions\UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement.csproj" "UsersManagement"

# LEVEL 7: Utilities
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 7: Utility Services" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication.csproj" "Auth.ApiAuthentication"
Build-AndPack "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization.csproj" "Auth.ApiAuthorization"
Build-AndPack "$BaseDir\Utilities\OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration.csproj" "OpenTelemetryRegistration"
Build-AndPack "$BaseDir\Utilities\ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration.csproj" "ScalarRegistration"
Build-AndPack "$BaseDir\Utilities\SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration.csproj" "SerilogRegistration"
Build-AndPack "$BaseDir\Utilities\SoftwarePartDetector\Luma.Utilities.SoftwarePartsDetector\Luma.Utilities.SoftwarePartDetector\Luma.Utilities.SoftwarePartDetector.csproj" "SoftwarePartDetector"

# LEVEL 8: Endpoints
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "LEVEL 8: Endpoints" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

Build-AndPack "$BaseDir\Onion\src\4.EndPoints\Luma.EndPoints.Web\Luma.EndPoints.Web.csproj" "EndPoints.Web"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✅ ALL PACKAGES BUILT SUCCESSFULLY!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Output directory: $OutputDir" -ForegroundColor Yellow

# Count packages
$packageCount = (Get-ChildItem "$OutputDir\*.nupkg").Count
Write-Host "Total packages created: $packageCount" -ForegroundColor Yellow
Write-Host ""
Write-Host "To install to local NuGet cache, run:" -ForegroundColor Cyan
Write-Host "  Get-ChildItem '$OutputDir\*.nupkg' | ForEach-Object { dotnet nuget push `$_.FullName --source `"D:\LocalNuGet`" }" -ForegroundColor Gray
