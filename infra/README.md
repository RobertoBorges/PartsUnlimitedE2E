# PartsUnlimited Azure Infrastructure

This directory contains Infrastructure as Code (IaC) files using Azure Bicep to deploy all resources required for the PartsUnlimited .NET 8 application.

## Infrastructure Architecture

The infrastructure consists of the following components:

### Core Resources
- **Azure App Service**: Hosts the .NET 8 web application with appropriate configuration
- **Azure SQL Database**: Provides the relational database for the application
- **Key Vault**: Securely stores and manages secrets, connection strings, and other sensitive data
- **Azure Application Insights**: Provides monitoring and logging for the application

### Performance & Scaling Resources
- **Azure Redis Cache**: Improves application performance with caching
- **Azure CDN**: Optimizes delivery of static content
- **Storage Account**: Stores media files and other static assets

### Security & Networking
- **Virtual Network**: Network isolation with appropriate subnets
- **Network Security Groups**: Controls traffic with security rules
- **Managed Identity**: Secure service-to-service authentication
- **Microsoft Entra ID Integration**: For user authentication

## Infrastructure Design Decisions

### Performance & Reliability
- App Service Plan uses Premium V2 tier for better performance and scaling capabilities
- SQL Database tier is chosen based on the environment (Standard for dev/test, Premium for production)
- Zone redundancy enabled for production environment resources
- Redis Cache for session state and output caching
- CDN for static content delivery with optimal caching rules

### Security
- HTTPS-only mode enabled on all endpoints
- TLS 1.2+ enforced for all communications
- Key Vault for centralized secrets management
- System-assigned managed identities for service-to-service authentication
- Network security groups with principle of least privilege access
- Virtual network integration for App Service
- Minimal public endpoints with network rules where possible

### Cost Optimization
- Environment-specific sizing (smaller instances for dev/test)
- Appropriate scaling settings for each environment
- Reserved instances could be used for production (not implemented in code)

### Monitoring & Management
- Application Insights for application monitoring
- Log Analytics workspace for centralized logging
- Resource tagging for cost allocation and management

## Deployment Instructions

### Prerequisites
1. Azure CLI installed and logged in
2. PowerShell 7+ or Azure Cloud Shell
3. Access to an Azure subscription with Contributor rights
4. An existing Key Vault with a secret named "SqlAdminPassword" (or update the parameters file)

### Deployment Steps

1. Update the parameters file for your environment:
   - Edit `parameters.dev.json` (or create `parameters.test.json`, `parameters.prod.json` as needed)
   - Replace the Key Vault reference with your actual Key Vault resource ID
   - Adjust other parameters as needed

2. Create a resource group if you don't have one:
   ```powershell
   az group create --name "rg-partsunlimited-dev" --location "eastus"
   ```

3. Deploy the infrastructure:
   ```powershell
   az deployment group create \
     --resource-group "rg-partsunlimited-dev" \
     --template-file ./main.bicep \
     --parameters @./parameters.dev.json
   ```

4. For incremental updates, you can use the `what-if` option to see changes before deploying:
   ```powershell
   az deployment group what-if \
     --resource-group "rg-partsunlimited-dev" \
     --template-file ./main.bicep \
     --parameters @./parameters.dev.json
   ```

### Post-Deployment Configuration

1. **Microsoft Entra ID Setup**:
   - Register a new application in Microsoft Entra ID
   - Configure redirect URIs for the deployed web app
   - Update the Client ID in Key Vault

2. **CDN Configuration**:
   - Set up caching rules in the Azure Portal
   - Configure custom domain if needed

3. **Database Migration**:
   - Run Entity Framework migrations to set up the database schema
   - Seed initial data if needed

## Environment-Specific Configurations

The infrastructure is designed to support multiple environments through parameterization:

- **Development**: Smaller instances, minimal redundancy
- **Test**: Medium-sized instances, some redundancy features
- **Production**: Larger instances, full redundancy, zone-redundancy enabled

## Infrastructure Management

For ongoing management:

- Use Azure Monitor for alerts and monitoring
- Use Azure Advisor for optimization recommendations
- Consider implementing Azure Policies for governance
- Review and adjust scaling settings based on actual usage patterns

## Future Enhancements

Potential improvements for the infrastructure:

- Private Endpoints for Azure services
- Azure Front Door for global distribution and additional security
- Deployment slots for zero-downtime deployments
- Geo-replication for the database
- Auto-scaling rules based on metrics