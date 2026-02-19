# Build remaining packages

$ErrorActionPreference = "Stop"
$BaseDir = "D:\2.GitHub\Luma"
$OutputDir = "$BaseDir\Onion\nuget-packages"
$LocalNuGetSource = "D:\LocalNuGet"

function Build-Pack-Publish {
    param([string]$ProjectPath, [string]$Name)
    Write-Host "[$Name]" -ForegroundColor Green
    dotnet build "$ProjectPath" -c Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Write-Host "  ❌ Build failed!" -ForegroundColor Red; exit 1 }
    dotnet pack "$ProjectPath" -c Release --no-build --output "$OutputDir" --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Write-Host "  ❌ Pack failed!" -ForegroundColor Red; exit 1 }
    $packageFile = Get-ChildItem "$OutputDir\*.nupkg" | Where-Object { $_.Name -like "*$($Name.Replace('.', '*'))*" } | Select-Object -Last 1
    if ($packageFile) {
        dotnet nuget push $packageFile.FullName --source "$LocalNuGetSource" 2>&1 | Out-Null
        Write-Host "  ✅ $($packageFile.Name)" -ForegroundColor Green
    }
}

Write-Host "`n========== Building Remaining Packages ==========" -ForegroundColor Cyan

# Events.Outbox.Dal.EF
Build-Pack-Publish "$BaseDir\Extensions\Events\Luma.Extensions.Events.Outbox\Luma.Extensions.Events.Outbox.Dal.EF\Luma.Extensions.Events.Outbox.Dal.EF.csproj" "Events.Outbox.Dal.EF"

# MessageBus
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.csproj" "MessageBus.MessageInbox"
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.MessageInbox\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper\Luma.Extensions.MessageBus.MessageInbox.Dal.Dapper.csproj" "MessageBus.MessageInbox.Dal.Dapper"
Build-Pack-Publish "$BaseDir\Extensions\MessageBus\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ\Luma.Extensions.MessageBus.RabbitMQ.csproj" "MessageBus.RabbitMQ"

# ObjectMappers
Build-Pack-Publish "$BaseDir\Extensions\ObjectMappers\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper\Luma.Extensions.ObjectMappers.AutoMapper.csproj" "ObjectMappers.AutoMapper"

# Serializers
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus\Luma.Extensions.Serializers.EPPlus.csproj" "Serializers.EPPlus"
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft\Luma.Extensions.Serializers.Microsoft.csproj" "Serializers.Microsoft"
Build-Pack-Publish "$BaseDir\Extensions\Serializers\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft\Luma.Extensions.Serializers.NewtonSoft.csproj" "Serializers.NewtonSoft"

# Translations
Build-Pack-Publish "$BaseDir\Extensions\Translations\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot\Luma.Extensions.Translations.Parrot.csproj" "Translations.Parrot"

# UsersManagement
Build-Pack-Publish "$BaseDir\Extensions\UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement\Luma.Extensions.UsersManagement.csproj" "UsersManagement"

# Utility Services
Build-Pack-Publish "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication\Luma.Utilities.Auth.ApiAuthentication.csproj" "Auth.ApiAuthentication"
Build-Pack-Publish "$BaseDir\Utilities\Auth\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization\Luma.Utilities.Auth.ApiAuthorization.csproj" "Auth.ApiAuthorization"
Build-Pack-Publish "$BaseDir\Utilities\OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration\Luma.Utilities.OpenTelemetryRegistration.csproj" "OpenTelemetryRegistration"
Build-Pack-Publish "$BaseDir\Utilities\ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration\Luma.Utilities.ScalarRegistration.csproj" "ScalarRegistration"
Build-Pack-Publish "$BaseDir\Utilities\SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration\Luma.Utilities.SerilogRegistration.csproj" "SerilogRegistration"
Build-Pack-Publish "$BaseDir\Utilities\SoftwarePartDetector\Luma.Utilities.SoftwarePartsDetector\Luma.Utilities.SoftwarePartDetector\Luma.Utilities.SoftwarePartDetector.csproj" "SoftwarePartDetector"

# Endpoints
Build-Pack-Publish "$BaseDir\Onion\src\4.EndPoints\Luma.EndPoints.Web\Luma.EndPoints.Web.csproj" "EndPoints.Web"

Write-Host "`n✅ BUILD COMPLETE!" -ForegroundColor Green
$packageCount = (Get-ChildItem "$OutputDir\*.nupkg").Count
Write-Host "Total packages: $packageCount" -ForegroundColor Yellow
