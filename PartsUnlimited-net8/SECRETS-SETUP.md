# Secret Management Setup for PartsUnlimited

This application uses .NET User Secrets for secure local development and Azure Key Vault for production deployments.

## Local Development Setup

### Prerequisites
- .NET 8 SDK installed
- Azure AD Application Registration configured

### Setting Up User Secrets

1. **Initialize User Secrets** (if not already done):
   ```powershell
   dotnet user-secrets init --project src/PartsUnlimitedWebsite/PartsUnlimitedWebsite.csproj
   ```

2. **Configure Azure AD Settings**:
   ```powershell
   # Set your Azure AD Tenant ID
   dotnet user-secrets set "AzureAd:TenantId" "your-tenant-id-here" --project src/PartsUnlimitedWebsite/PartsUnlimitedWebsite.csproj
   
   # Set your Azure AD Client ID (Application ID)
   dotnet user-secrets set "AzureAd:ClientId" "your-client-id-here" --project src/PartsUnlimitedWebsite/PartsUnlimitedWebsite.csproj
   
   # Set your Azure AD Client Secret
   dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret-here" --project src/PartsUnlimitedWebsite/PartsUnlimitedWebsite.csproj
   ```

3. **Verify Secrets Configuration**:
   ```powershell
   dotnet user-secrets list --project src/PartsUnlimitedWebsite/PartsUnlimitedWebsite.csproj
   ```

### Azure AD Application Registration

To get the required values, you need to:

1. **Create an Azure AD App Registration**:
   - Go to Azure Portal → Azure Active Directory → App registrations
   - Click "New registration"
   - Set redirect URI to: `https://localhost:7000/signin-oidc` (adjust port as needed)

2. **Get the Configuration Values**:
   - **Tenant ID**: Found in Azure AD → Overview → Directory (tenant) ID
   - **Client ID**: Found in your App Registration → Overview → Application (client) ID
   - **Client Secret**: Found in your App Registration → Certificates & secrets → Create new secret

3. **Configure Redirect URIs**:
   - In your App Registration → Authentication
   - Add redirect URIs for your application (e.g., `https://localhost:7000/signin-oidc`)

## Production Deployment

For production deployments, use Azure Key Vault instead of User Secrets:

### Azure Key Vault Setup

1. **Create Azure Key Vault**:
   ```bash
   az keyvault create --name "partsunlimited-kv" --resource-group "your-rg" --location "eastus"
   ```

2. **Store Secrets in Key Vault**:
   ```bash
   az keyvault secret set --vault-name "partsunlimited-kv" --name "AzureAd--TenantId" --value "your-tenant-id"
   az keyvault secret set --vault-name "partsunlimited-kv" --name "AzureAd--ClientId" --value "your-client-id"
   az keyvault secret set --vault-name "partsunlimited-kv" --name "AzureAd--ClientSecret" --value "your-client-secret"
   ```

3. **Configure Managed Identity**:
   - Enable managed identity on your Azure App Service
   - Grant Key Vault access to the managed identity

## Security Best Practices

✅ **DO**:
- Use User Secrets for local development
- Use Azure Key Vault for production
- Use Managed Identity for Key Vault access
- Rotate client secrets regularly
- Use least privilege principles for permissions

❌ **DON'T**:
- Commit secrets to source control
- Share production secrets via email/chat
- Use the same secrets across environments
- Store secrets in configuration files

## Troubleshooting

### User Secrets Not Found
If you get configuration errors:
1. Verify User Secrets are set: `dotnet user-secrets list`
2. Check the UserSecretsId in your .csproj file
3. Ensure you're running from the correct directory

### Azure AD Authentication Errors
1. Verify redirect URIs match your application URLs
2. Check that the Azure AD app has the correct permissions
3. Ensure client secret hasn't expired

## Environment Configuration

| Environment | Secret Storage | Configuration Method |
|-------------|----------------|----------------------|
| Development | User Secrets   | `dotnet user-secrets` |
| Staging     | Azure Key Vault| Managed Identity |
| Production  | Azure Key Vault| Managed Identity |

For more information, see:
- [User Secrets in .NET](https://docs.microsoft.com/en-us/aspnet/core/security/app-secrets)
- [Azure Key Vault Configuration Provider](https://docs.microsoft.com/en-us/aspnet/core/security/key-vault-configuration)