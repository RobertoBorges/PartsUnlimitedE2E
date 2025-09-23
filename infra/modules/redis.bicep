/*
  Redis Cache Module
  
  This module deploys an Azure Redis Cache for improved application performance.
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

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var redisCacheName = '${baseName}-redis-${resourceNameSuffix}'

var redisCacheSku = {
  dev: {
    name: 'Basic'
    family: 'C'
    capacity: 0
  }
  test: {
    name: 'Standard'
    family: 'C'
    capacity: 1
  }
  prod: {
    name: 'Premium'
    family: 'P'
    capacity: 1
  }
}

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// Redis Cache
resource redisCache 'Microsoft.Cache/redis@2023-04-01' = {
  name: redisCacheName
  location: location
  tags: tags
  properties: {
    sku: redisCacheSku[environmentName]
    enableNonSslPort: false
    minimumTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled' // Consider 'Disabled' for production with private endpoints
    redisConfiguration: {
      'maxmemory-policy': 'allkeys-lru'
    }
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output redisCacheName string = redisCache.name
output redisCacheId string = redisCache.id
output redisHostName string = redisCache.properties.hostName
@secure()
output redisConnectionString string = '${redisCache.properties.hostName}:${redisCache.properties.sslPort},password=${redisCache.listKeys().primaryKey},ssl=True,abortConnect=False'
