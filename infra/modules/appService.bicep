/*
  AppService Module
  
  This module deploys the App Service resources needed for the PartsUnlimited application.
  Includes App Service Plan, Web App, and related configuration.
*/

// ------------------------------------------------------------
// Parameters
// ------------------------------------------------------------
@description('Azure region for all resources')
param location string

@description('Base name for all resources')
param baseName string

@description('A unique suffix to add to resource names that need to be globally unique')
param resourceNameSuffix string

@description('Resource tags')
param tags object

@description('Environment name (dev, test, prod)')
param environmentName string

@description('Application Insights connection string')
param applicationInsightsConnectionString string

@description('SQL Connection string')
param sqlConnectionString string

@description('Key Vault name')
param keyVaultName string

@description('Storage account name')
param storageAccountName string

@description('Redis Cache name')
param redisCacheName string

@description('Redis Connection string')
param redisConnectionString string

@description('Subnet ID for VNet integration')
param subnetId string

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var appServicePlanName = '${baseName}-asp'
var webAppName = '${baseName}-web-${resourceNameSuffix}'
var appServicePlanSku = {
  dev: {
    name: 'P1v2'
    tier: 'PremiumV2'
    size: 'P1v2'
    family: 'Pv2'
    capacity: 1
  }
  test: {
    name: 'P2v2'
    tier: 'PremiumV2'
    size: 'P2v2'
    family: 'Pv2'
    capacity: 1
  }
  prod: {
    name: 'P3v2'
    tier: 'PremiumV2'
    size: 'P3v2'
    family: 'Pv2'
    capacity: 1
  }
}

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// App Service Plan
resource appServicePlan 'Microsoft.Web/serverfarms@2024-11-01' = {
  name: appServicePlanName
  location: location
  tags: tags
  sku: appServicePlanSku[environmentName]
  properties: {
    reserved: false // Windows app service plan
    zoneRedundant: environmentName == 'prod' ? true : false
  }
}

// Web App
resource webApp 'Microsoft.Web/sites@2024-11-01' = {
  name: webAppName
  location: location
  tags: tags
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: {
      netFrameworkVersion: 'v8.0'
      alwaysOn: true
      http20Enabled: true
      minTlsVersion: '1.2'
      scmMinTlsVersion: '1.2'
      ftpsState: 'Disabled'
      webSocketsEnabled: true
      appSettings: [
        {
          name: 'APPINSIGHTS_INSTRUMENTATIONKEY'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/AppInsightsInstrumentationKey/)'
        }
        {
          name: 'ApplicationInsights:ConnectionString'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/AppInsightsConnectionString/)'
        }
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: environmentName == 'dev' ? 'Development' : environmentName == 'test' ? 'Staging' : 'Production'
        }
        {
          name: 'ConnectionStrings:DefaultConnection'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/SqlConnectionString/)'
        }
        {
          name: 'ConnectionStrings:RedisConnection'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/RedisConnectionString/)'
        }
        {
          name: 'AzureAd:Instance'
          value: 'https://login.microsoftonline.com/'
        }
        {
          name: 'AzureAd:TenantId'
          value: subscription().tenantId
        }
        {
          name: 'AzureAd:ClientId'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/AzureAdClientId/)'
        }
        {
          name: 'AzureAd:CallbackPath'
          value: '/signin-oidc'
        }
        {
          name: 'AzureAd:SignedOutCallbackPath'
          value: '/signout-callback-oidc'
        }
        {
          name: 'StorageAccount:Name'
          value: storageAccountName
        }
        {
          name: 'StorageAccount:ConnectionString'
          value: '@Microsoft.KeyVault(SecretUri=https://${keyVaultName}.vault.azure.net/secrets/StorageConnectionString/)'
        }
      ]
    }
  }
}

// Virtual Network integration
resource webAppNetworking 'Microsoft.Web/sites/networkConfig@2024-11-01' = {
  parent: webApp
  name: 'virtualNetwork'
  properties: {
    subnetResourceId: subnetId
    swiftSupported: true
  }
}

// Grant Web App access to Key Vault
module keyVaultAccess './keyVaultAccess.bicep' = {
  name: 'keyvault-access-webapp'
  params: {
    keyVaultName: keyVaultName
    principalId: webApp.identity.principalId
  }
}

// Store sensitive configuration in Key Vault
resource keyVaultRef 'Microsoft.KeyVault/vaults@2024-11-01' existing = {
  name: keyVaultName
}

// Store Application Insights connection string in Key Vault
resource appInsightsConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVaultRef
  name: 'AppInsightsConnectionString'
  properties: {
    value: applicationInsightsConnectionString
  }
}

// Store Application Insights instrumentation key in Key Vault
resource appInsightsInstrumentationKeySecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVaultRef
  name: 'AppInsightsInstrumentationKey'
  properties: {
    value: applicationInsightsConnectionString
  }
}

// Store SQL connection string in Key Vault
resource sqlConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVaultRef
  name: 'SqlConnectionString'
  properties: {
    value: sqlConnectionString
  }
}

// Store Redis connection string in Key Vault
resource redisConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVaultRef
  name: 'RedisConnectionString'
  properties: {
    value: redisConnectionString
  }
}

// For AzureAd integration, you would need to register an app in Microsoft Entra ID
// and update the ClientId secret in Key Vault

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output webAppName string = webApp.name
output webAppHostname string = webApp.properties.defaultHostName
output webAppResourceId string = webApp.id
output appServicePlanId string = appServicePlan.id
