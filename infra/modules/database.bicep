/*
  Database Module
  
  This module deploys the SQL Server and SQL Database resources needed for the PartsUnlimited application.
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

@description('SQL Server administrator username')
param sqlAdminUsername string

@description('SQL Server administrator password')
@secure()
param sqlAdminPassword string

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var sqlServerName = '${baseName}-sql-${resourceNameSuffix}'
var sqlDatabaseName = '${baseName}-db'
var databaseSkuName = {
  dev: 'Standard'
  test: 'Standard'
  prod: 'Premium'
}
var databaseTier = {
  dev: 'Standard'
  test: 'Standard'
  prod: 'Premium'
}
var databaseCapacity = {
  dev: 20
  test: 50
  prod: 125
}

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// SQL Server
resource sqlServer 'Microsoft.Sql/servers@2023-08-01' = {
  name: sqlServerName
  location: location
  tags: tags
  properties: {
    administratorLogin: sqlAdminUsername
    administratorLoginPassword: sqlAdminPassword
    version: '12.0'
    publicNetworkAccess: 'Enabled' // Consider 'Disabled' for production with private endpoints
    minimalTlsVersion: '1.2'
  }
}

// SQL Database
resource sqlDatabase 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: sqlServer
  name: sqlDatabaseName
  location: location
  tags: tags
  sku: {
    name: databaseSkuName[environmentName]
    tier: databaseTier[environmentName]
    capacity: databaseCapacity[environmentName]
  }
  properties: {
    collation: 'SQL_Latin1_General_CP1_CI_AS'
    maxSizeBytes: 1073741824 * 10 // 10GB
    zoneRedundant: environmentName == 'prod' ? true : false
    readScale: environmentName == 'prod' ? 'Enabled' : 'Disabled'
    requestedBackupStorageRedundancy: environmentName == 'prod' ? 'GeoZone' : 'Local'
  }
}

// Allow Azure services to access this server
resource allowAzureServices 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sqlServer
  name: 'AllowAllWindowsAzureIps'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output sqlServerName string = sqlServer.name
output sqlDatabaseName string = sqlDatabase.name
output sqlServerFqdn string = '${sqlServer.name}${environment().suffixes.sqlServerHostname}'
@secure()
output sqlConnectionString string = 'Server=tcp:${sqlServer.name}${environment().suffixes.sqlServerHostname},1433;Initial Catalog=${sqlDatabase.name};Persist Security Info=False;User ID=${sqlAdminUsername};Password=${sqlAdminPassword};MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'
