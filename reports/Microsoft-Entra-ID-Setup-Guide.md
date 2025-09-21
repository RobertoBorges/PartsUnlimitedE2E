# Microsoft Entra ID Setup Guide for Parts Unlimited

**Application**: Parts Unlimited .NET 8  
**Authentication**: Microsoft Entra ID (Azure Active Directory)  
**Date**: December 21, 2024

## 🎯 Overview

This guide walks you through setting up Microsoft Entra ID authentication for the Parts Unlimited e-commerce application. The application has been migrated from local ASP.NET Core Identity to enterprise-grade Microsoft Entra ID authentication.

## 📋 Prerequisites

1. **Azure Account**: An Azure subscription with active directory
2. **Admin Permissions**: Application Administrator or Application Developer role in Azure AD
3. **Development Environment**: .NET 8 SDK installed
4. **SSL Certificate**: For HTTPS development (dotnet dev-certs https --trust)

## 🚀 Step 1: Register Application in Microsoft Entra Admin Center

### 1.1 Create New App Registration
1. Navigate to [Microsoft Entra admin center](https://entra.microsoft.com)
2. Go to **Identity** > **Applications** > **App registrations**
3. Click **New registration**
4. Fill in the following details:
   - **Name**: `Parts Unlimited E-commerce`
   - **Supported account types**: Accounts in this organizational directory only
   - **Redirect URI**: Web - `https://localhost:5001/signin-oidc`

### 1.2 Record Application Details
After registration, record these values from the **Overview** page:
- **Application (client) ID**: `[Copy this value]`
- **Directory (tenant) ID**: `[Copy this value]`

### 1.3 Configure Authentication
1. Go to **Authentication** in the left menu
2. Under **Web** platform configuration, add:
   - **Redirect URIs**: `https://localhost:5001/signin-oidc`
   - **Front-channel logout URL**: `https://localhost:5001/signout-oidc`
3. Under **Implicit grant and hybrid flows**, check:
   - **ID tokens** (used for implicit and hybrid flows)

### 1.4 Create Client Secret
1. Go to **Certificates & secrets**
2. Click **New client secret**
3. Add description: `Parts Unlimited Development`
4. Choose expiration: `6 months` (for development)
5. Click **Add** and **copy the Value immediately** (it won't be shown again)

## 🔧 Step 2: Configure Application Settings

### 2.1 Update appsettings.json
Replace the placeholder values in your `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=PartsUnlimitedWebsite;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Encrypt=True;"
  },
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "[Your Directory (tenant) ID from Step 1.2]",
    "ClientId": "[Your Application (client) ID from Step 1.2]",
    "ClientSecret": "[Your Client Secret Value from Step 1.4]",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-oidc"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 2.2 Secure Client Secret (Production)
For production environments, store the client secret securely:

#### Using Azure Key Vault:
```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "TenantId": "[Your Tenant ID]",
  "ClientId": "[Your Client ID]",
  "KeyVaultSecretName": "PartsUnlimited-ClientSecret",
  "CallbackPath": "/signin-oidc",
  "SignedOutCallbackPath": "/signout-oidc"
}
```

#### Using User Secrets (Development):
```powershell
dotnet user-secrets set "AzureAd:ClientSecret" "[Your Client Secret]"
```

## 🔐 Step 3: Test Authentication Flow

### 3.1 Run the Application
```powershell
cd "C:\git\PartsUnlimitedE2E\PartsUnlimited-net8\src\PartsUnlimitedWebsite"
dotnet run
```

### 3.2 Test Sign-In Process
1. Navigate to `https://localhost:5001`
2. Click **Sign In** in the header
3. You should be redirected to Microsoft sign-in page
4. Sign in with your Azure AD credentials
5. After successful authentication, you'll be redirected back to the application

### 3.3 Verify User Information
- Check that your name appears in the user dropdown
- Verify that **My Orders** and **Sign Out** options are available
- Test the sign-out functionality

## 🛠️ Step 4: Advanced Configuration (Optional)

### 4.1 Custom Domain (External Tenants)
If using an external tenant with custom domain:
```json
"AzureAd": {
  "Instance": "https://yourdomain.ciamlogin.com/",
  "TenantId": "[Your Tenant ID]",
  // ... other settings
}
```

### 4.2 Additional Scopes
To access Microsoft Graph or other APIs, add scopes:
```json
"AzureAd": {
  // ... existing settings
  "Scopes": "User.Read"
}
```

### 4.3 Certificate Authentication (Production)
For enhanced security, use certificate-based authentication:
1. Upload certificate to Azure AD app registration
2. Update configuration:
```json
"AzureAd": {
  // ... existing settings
  "ClientCertificates": [
    {
      "SourceType": "StoreWithThumbprint",
      "CertificateStorePath": "CurrentUser/My",
      "CertificateThumbprint": "[Certificate Thumbprint]"
    }
  ]
}
```

## 🐛 Troubleshooting

### Common Issues and Solutions

#### 1. Redirect URI Mismatch
**Error**: `AADSTS50011: The redirect URI specified in the request does not match`
**Solution**: Ensure redirect URI in Azure AD matches exactly: `https://localhost:5001/signin-oidc`

#### 2. Invalid Client Secret
**Error**: `AADSTS7000215: Invalid client secret is provided`
**Solution**: Verify client secret is copied correctly and hasn't expired

#### 3. Insufficient Permissions
**Error**: User cannot access certain features
**Solution**: Check Azure AD role assignments and application permissions

#### 4. SSL Certificate Issues
**Error**: HTTPS redirection problems
**Solution**: Trust development certificate: `dotnet dev-certs https --trust`

## 📊 User Claims Available

With Microsoft Entra ID authentication, your application will have access to these user claims:
- `name`: User's display name
- `preferred_username`: User's email/username  
- `oid`: User's unique object ID
- `tid`: Tenant ID
- `sub`: Subject identifier
- `email`: User's email address (if available)

## 🔒 Security Considerations

1. **Client Secret Management**: Never commit secrets to source control
2. **HTTPS Only**: Always use HTTPS in production
3. **Certificate Authentication**: Use certificates instead of secrets for production
4. **Token Validation**: Microsoft.Identity.Web handles token validation automatically
5. **Session Management**: Configure appropriate session timeouts
6. **Audit Logging**: Enable Azure AD sign-in logs for monitoring

## 📈 Next Steps

1. **Test thoroughly** with different user accounts
2. **Configure user roles** and permissions if needed
3. **Implement authorization policies** for different user types
4. **Add external identity providers** (Google, Facebook) if required
5. **Set up monitoring** and logging for production

## 🎉 Completion

Once configured, your Parts Unlimited application will provide:
- ✅ Enterprise-grade authentication
- ✅ Single sign-on (SSO) capabilities  
- ✅ Multi-factor authentication support
- ✅ Centralized user management
- ✅ Enhanced security and compliance
- ✅ Seamless integration with Microsoft ecosystem

Your application is now ready for enterprise deployment with Microsoft Entra ID authentication!