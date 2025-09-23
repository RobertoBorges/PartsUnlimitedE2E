/*
  Storage Module
  
  This module deploys an Azure Storage Account for storing media files and other static content.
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

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var storageAccountName = 'st${take(replace(replace(baseName, '-', ''), '_', ''), 14)}${take(resourceNameSuffix, 7)}'
var containerName = 'media'

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// Storage Account
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: storageAccountName
  location: location
  tags: tags
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
  properties: {
    accessTier: 'Hot'
    allowBlobPublicAccess: false
    allowSharedKeyAccess: true
    encryption: {
      keySource: 'Microsoft.Storage'
      services: {
        blob: {
          enabled: true
        }
        file: {
          enabled: true
        }
      }
    }
    minimumTlsVersion: 'TLS1_2'
    networkAcls: {
      bypass: 'AzureServices'
      defaultAction: 'Allow' // Consider changing to 'Deny' and using private endpoints
    }
    supportsHttpsTrafficOnly: true
  }
}

// Blob Service
resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2023-01-01' = {
  parent: storageAccount
  name: 'default'
  properties: {
    containerDeleteRetentionPolicy: {
      enabled: true
      days: 7
    }
    deleteRetentionPolicy: {
      enabled: true
      days: 7
    }
  }
}

// Media Container
resource container 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-01-01' = {
  parent: blobService
  name: containerName
  properties: {
    publicAccess: 'None'
  }
}

// Update Key Vault with Storage connection string
resource keyVault 'Microsoft.KeyVault/vaults@2024-11-01' existing = {
  name: '${baseName}-kv-${resourceNameSuffix}'
}

resource storageConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVault
  name: 'StorageConnectionString'
  properties: {
    value: 'DefaultEndpointsProtocol=https;AccountName=${storageAccount.name};AccountKey=${storageAccount.listKeys().keys[0].value};EndpointSuffix=${environment().suffixes.storage}'
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output storageAccountName string = storageAccount.name
output storageAccountId string = storageAccount.id
output blobEndpoint string = storageAccount.properties.primaryEndpoints.blob
output containerName string = container.name
