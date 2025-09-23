/*
  Key Vault Module
  
  This module deploys an Azure Key Vault to securely store application secrets.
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

@description('The tenant ID for Microsoft Entra ID integration')
param tenantId string = subscription().tenantId

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var keyVaultName = '${baseName}-kv-${resourceNameSuffix}'

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// Key Vault
resource keyVault 'Microsoft.KeyVault/vaults@2024-11-01' = {
  name: keyVaultName
  location: location
  tags: tags
  properties: {
    enabledForDeployment: false
    enabledForDiskEncryption: false
    enabledForTemplateDeployment: true
    enableSoftDelete: true
    softDeleteRetentionInDays: 90
    enableRbacAuthorization: false
    tenantId: tenantId
    sku: {
      name: 'standard'
      family: 'A'
    }
    accessPolicies: []
    networkAcls: {
      defaultAction: 'Allow'
      bypass: 'AzureServices'
    }
  }
}

// Create a storage account connection string placeholder
resource storageConnectionStringSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVault
  name: 'StorageConnectionString'
  properties: {
    value: 'placeholder-will-be-updated-after-storage-deployment'
  }
}

// Create a placeholder for the Azure AD Client ID
resource azureAdClientIdSecret 'Microsoft.KeyVault/vaults/secrets@2024-11-01' = {
  parent: keyVault
  name: 'AzureAdClientId'
  properties: {
    value: 'placeholder-requires-app-registration'
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output keyVaultName string = keyVault.name
output keyVaultId string = keyVault.id
