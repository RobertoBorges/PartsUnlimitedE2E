/*
  PartsUnlimited Azure Infrastructure - Main Deployment
  
  This Bicep template deploys all required resources for hosting the PartsUnlimited .NET 8 application in Azure.
*/

// ------------------------------------------------------------
// Parameters
// ------------------------------------------------------------
@description('Azure region for all resources')
param location string = resourceGroup().location

@description('Environment name (dev, test, prod)')
@allowed([
  'dev'
  'test'
  'prod'
])
param environmentName string = 'dev'

@description('A unique suffix to add to resource names that need to be globally unique')
@maxLength(13)
param resourceNameSuffix string = uniqueString(resourceGroup().id)

@description('The administrator username for the SQL server')
param sqlAdminUsername string

@description('The administrator password for the SQL server')
@secure()
param sqlAdminPassword string

@description('The tenant ID for Microsoft Entra ID integration')
param tenantId string = subscription().tenantId

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var baseName = 'partsunlimited-${environmentName}'
var tags = {
  Environment: environmentName
  Application: 'PartsUnlimited'
  Department: 'IT'
}

// ------------------------------------------------------------
// Module Deployments
// ------------------------------------------------------------

// Deploy monitoring resources (Application Insights)
module monitoring './modules/monitoring.bicep' = {
  name: 'monitoring-deployment'
  params: {
    location: location
    baseName: baseName
    tags: tags
  }
}

// Deploy Key Vault for secrets
module keyVault './modules/keyVault.bicep' = {
  name: 'keyvault-deployment'
  params: {
    location: location
    baseName: baseName
    resourceNameSuffix: resourceNameSuffix
    tenantId: tenantId
    tags: tags
  }
}

// Deploy networking resources
module networking './modules/networking.bicep' = {
  name: 'networking-deployment'
  params: {
    location: location
    baseName: baseName
    tags: tags
  }
}

// Deploy database resources
module database './modules/database.bicep' = {
  name: 'database-deployment'
  params: {
    location: location
    baseName: baseName
    resourceNameSuffix: resourceNameSuffix
    sqlAdminUsername: sqlAdminUsername
    sqlAdminPassword: sqlAdminPassword
    tags: tags
    environmentName: environmentName
  }
}

// Deploy storage for media files
module storage './modules/storage.bicep' = {
  name: 'storage-deployment'
  params: {
    location: location
    baseName: baseName
    resourceNameSuffix: resourceNameSuffix
    tags: tags
  }
}

// Deploy Redis Cache
module redis './modules/redis.bicep' = {
  name: 'redis-deployment'
  params: {
    location: location
    baseName: baseName
    resourceNameSuffix: resourceNameSuffix
    tags: tags
    environmentName: environmentName
  }
}

// Deploy App Service resources
module appService './modules/appService.bicep' = {
  name: 'appservice-deployment'
  params: {
    location: location
    baseName: baseName
    resourceNameSuffix: resourceNameSuffix
    tags: tags
    environmentName: environmentName
    applicationInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    sqlConnectionString: database.outputs.sqlConnectionString
    keyVaultName: keyVault.outputs.keyVaultName
    storageAccountName: storage.outputs.storageAccountName
    redisCacheName: redis.outputs.redisCacheName
    redisConnectionString: redis.outputs.redisConnectionString
    subnetId: networking.outputs.appServiceSubnetId
  }
}

// Deploy CDN for static content
module cdn './modules/cdn.bicep' = {
  name: 'cdn-deployment'
  params: {
    location: location
    baseName: baseName
    tags: tags
    webAppHostname: appService.outputs.webAppHostname
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output webAppName string = appService.outputs.webAppName
output webAppHostname string = appService.outputs.webAppHostname
output sqlServerName string = database.outputs.sqlServerName
output sqlDatabaseName string = database.outputs.sqlDatabaseName
output keyVaultName string = keyVault.outputs.keyVaultName
output appInsightsName string = monitoring.outputs.appInsightsName
output storageAccountName string = storage.outputs.storageAccountName
output redisCacheName string = redis.outputs.redisCacheName
output cdnProfileName string = cdn.outputs.cdnProfileName
