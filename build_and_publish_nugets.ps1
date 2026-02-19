# PowerShell script to build, pack, and publish Luma NuGet packages in dependency order

$ErrorActionPreference = "Stop"
$BaseDir = "D:\2.GitHub\Luma"
$OutputDir = "$BaseDir\Onion\nuget-packages"
$LocalNuGetSource = "D:\LocalNuGet"

# Create directories
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
New-Item -ItemType Directory -Force -Path $LocalNuGetSource | Out-Null

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Luma NuGet Package Build & Publish" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Output: $OutputDir" -ForegroundColor Gray
Write-Host "Local Source: $LocalNuGetSource" -ForegroundColor Gray
Write-Host ""

# Clean previous packages
Write-Host "Cleaning previous packages..." -ForegroundColor Yellow
Remove-Item "$OutputDir\*.nupkg" -Force -ErrorAction SilentlyContinue

# Add local nuget source if not exists
$sources = dotnet nuget list source
if ($sources -notmatch "LocalLuma") {
    Write-Host "Adding local NuGet source..." -ForegroundColor Yellow
    dotnet nuget add source "$LocalNuGetSource" --name "LocalLuma"
}

# Function to build, pack, and publish a project
function Build-Pack-Publish {
    param(
        [string]$ProjectPath,
        [string]$Name
    )

    Write-Host "[$Name]" -ForegroundColor Green

    # Build
    dotnet build "$ProjectPath" -c Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ❌ Build failed!" -ForegroundColor Red
        exit 1
    }

    # Pack
    dotnet pack "$ProjectPath" -c Release --no-build --output "$OutputDir" --nologo -v quiet
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ❌ Pack failed!" -ForegroundColor Red
        exit 1
    }

    # Get the package file
    $packageFile = Get-ChildItem "$OutputDir\*.nupkg" | Where-Object { $_.Name -like "*$($Name.Replace('.', '*'))*" } | Select-Object -Last 1

    if ($packageFile) {
        # Push to local source
        dotnet nuget push $packageFile.FullName --source "$LocalNuGetSource" --skip-duplicate 2>&1 | Out-Null
        Write-Host "  ✅ $($packageFile.Name)" -ForegroundColor Green
    }
}

# LEVEL 1: Abstractions
Write-Host "`n========== LEVEL 1: Abstractions ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Caching.Abstractions\Luma.Extensions.Caching.Abstractions.csproj" "Caching.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.ChangeDataLog.Abstractions\Luma.Extensions.ChangeDataLog.Abstractions.csproj" "ChangeDataLog.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.DependencyInjection.Abstractions\Luma.Extensions.DependencyInjection.Abstractions.csproj" "DependencyInjection.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Events.Abstractions\Luma.Extensions.Events.Abstractions.csproj" "Events.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Logger.Abstractions\Luma.Extensions.Logger.Abstractions.csproj" "Logger.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.MessageBus.Abstractions\Luma.Extensions.MessageBus.Abstractions.csproj" "MessageBus.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.ObjectMappers.Abstractions\Luma.Extensions.ObjectMappers.Abstractions.csproj" "ObjectMappers.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Serializers.Abstractions\Luma.Extensions.Serializers.Abstractions.csproj" "Serializers.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.Translations.Abstractions\Luma.Extensions.Translations.Abstractions.csproj" "Translations.Abstractions"
Build-Pack-Publish "$BaseDir\Extensions\Luma.Extensions.Abstractions\Luma.Extensions.UsersManagement.Abstractions\Luma.Extensions.UsersManagement.Abstractions.csproj" "UsersManagement.Abstractions"

# LEVEL 2: Utilities & Core
Write-Host "`n========== LEVEL 2: Utilities & Core ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Onion\src\1.Utilities\Luma.Utilities\Luma.Utilities.csproj" "Utilities"
Build-Pack-Publish "$BaseDir\Onion\src\2.Core\Luma.Core.Domain.Toolkits\Luma.Core.Domain.Toolkits.csproj" "Core.Domain.Toolkits"
Build-Pack-Publish "$BaseDir\Onion\src\2.Core\Luma.Core.Domain\Luma.Core.Domain.csproj" "Core.Domain"

# LEVEL 3: Core Contracts & RequestResponse
Write-Host "`n========== LEVEL 3: Core Contracts & RequestResponse ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Onion\src\2.Core\Luma.Core.Contracts\Luma.Core.Contracts.csproj" "Core.Contracts"
Build-Pack-Publish "$BaseDir\Onion\src\2.Core\Luma.Core.RequestResponse\Luma.Core.RequestResponse.csproj" "Core.RequestResponse"

# LEVEL 4: Infrastructure Data
Write-Host "`n========== LEVEL 4: Infrastructure Data ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql\Luma.Infra.Data.Sql.csproj" "Infra.Data.Sql"
Build-Pack-Publish "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql.Commands\Luma.Infra.Data.Sql.Commands.csproj" "Infra.Data.Sql.Commands"
Build-Pack-Publish "$BaseDir\Onion\src\3.Infra\Data\Luma.Infra.Data.Sql.Queries\Luma.Infra.Data.Sql.Queries.csproj" "Infra.Data.Sql.Queries"

# LEVEL 5: Core ApplicationServices
Write-Host "`n========== LEVEL 5: Core ApplicationServices ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Onion\src\2.Core\Luma.Core.ApplicationServices\Luma.Core.ApplicationServices.csproj" "Core.ApplicationServices"

# LEVEL 6: Extensions Implementations
Write-Host "`n========== LEVEL 6: Extensions Implementations ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.InMemory\Luma.Extensions.Caching.InMemory\Luma.Extensions.Caching.InMemory.csproj" "Caching.InMemory"
Build-Pack-Publish "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.Distributed.Redis\Luma.Extensions.Caching.Distributed.Redis\Luma.Extensions.Caching.Distributed.Redis.csproj" "Caching.Distributed.Redis"
Build-Pack-Publish "$BaseDir\Extensions\Caching\Luma.Extensions.Caching.Distributed.Sql\Luma.Extensions.Caching.Distributed.Sql\Luma.Extensions.Caching.Distributed.Sql.csproj" "Caching.Distributed.Sql"
Build-Pack-Publish "$BaseDir\Extensions\Databases\Luma.Extensions.ChangeDataLog\Luma.Extensions.ChangeDataLog.Hamster\Luma.Extensions.ChangeDataLog.Hamster.csproj" "ChangeDataLog.Hamster"
Build-Pack-Publish "$BaseDir\Extensions\Databases\Luma.Extensions.ChangeDataLog\Luma.Extensions.ChangeDataLog.Sql\Luma.Extensions.ChangeDataLog.Sql.csproj" "ChangeDataLog.Sql"
Build-Pack-Publish "$BaseDir\Extensions\DependencyInjection\Luma.Extensions.DependencyInjection\Luma.Extensions.DependencyInjection\Luma.Extensions.DependencyInjection.csproj" "DependencyInjection"
Build-Pack-Publish "$BaseDir\Extensions\Events\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher.csproj" "Events.PollingPublisher"
Build-Pack-Publish "$BaseDir\Extensions\Events\Luma.Extensions.Events.PollingPublisher\Luma.Extensions.Events.PollingPublisher.Dal.Dapper\Luma.Extensions.Events.PollingPublisher.Dal.Dapper.csproj" "Events.PollingPublisher.Dal.Dapper"
Build-Pack-Publish "$BaseDir\Extensions\Events\Luma.Extensions.Events.Outbox\Luma.Extensions.Events.Outbox.Dal.EF\Luma.Extensions.Events.Outbox.Dal.EF.csproj" "Events.Outbox.Dal.EF"
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.csproj" "MessageBus.MessageInbox"
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper.csproj" "MessageBus.MessageInbox.Dal.Dapper"
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ.csproj" "MessageBus.RabbitMQ"
Build-Pack-Publish "$BaseDir\Extensions\ObjectMappers\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper.csproj" "ObjectMappers.AutoMapper"
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus.csproj" "Serializers.EPPlus"
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft.csproj" "Serializers.Microsoft"
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft.csproj" "Serializers.NewtonSoft"
Build-Pack-Publish "$BaseDir\Extensions\Translations\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot.csproj" "Translations.Parrot"
Build-Pack-Publish "$BaseDir\Extensions\UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement.csproj" "UsersManagement"

# LEVEL 7: Utility Services
Write-Host "`n========== LEVEL 7: Utility Services ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication.csproj" "Auth.ApiAuthentication"
Build-Pack-Publish "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization.csproj" "Auth.ApiAuthorization"
Build-Pack-Publish "$BaseDir\Utilities\OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration.csproj" "OpenTelemetryRegistration"
Build-Pack-Publish "$BaseDir\Utilities\ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration.csproj" "ScalarRegistration"
Build-Pack-Publish "$BaseDir\Utilities\SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration.csproj" "SerilogRegistration"
Build-Pack-Publish "$BaseDir\Utilities\SoftwarePartDetector\Luma.Utilities.SoftwarePartsDetector\Luma.Utilities.SoftwarePartDetector\Luma.Utilities.SoftwarePartDetector.csproj" "SoftwarePartDetector"

# LEVEL 8: Endpoints
Write-Host "`n========== LEVEL 8: Endpoints ==========" -ForegroundColor Cyan
Build-Pack-Publish "$BaseDir\Onion\src\4.EndPoints\Luma.EndPoints.Web\Luma.EndPoints.Web.csproj" "EndPoints.Web"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "✅ BUILD COMPLETE!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
$packageCount = (Get-ChildItem "$OutputDir\*.nupkg").Count
Write-Host "Total packages: $packageCount" -ForegroundColor Yellow
Write-Host "Output: $OutputDir" -ForegroundColor Yellow
Write-Host "Local Source: $LocalNuGetSource" -ForegroundColor Yellow
