/*
  Key Vault Access Module
  
  This is a helper module to grant access to a Key Vault
*/

// ------------------------------------------------------------
// Parameters
// ------------------------------------------------------------
@description('Key Vault name')
param keyVaultName string

@description('Principal ID to grant access to')
param principalId string

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------
resource keyVault 'Microsoft.KeyVault/vaults@2024-11-01' existing = {
  name: keyVaultName
}

// Update the Key Vault access policies
resource keyVaultPolicy 'Microsoft.KeyVault/vaults/accessPolicies@2024-11-01' = {
  name: 'add'
  parent: keyVault
  properties: {
    accessPolicies: [
      {
        tenantId: subscription().tenantId
        objectId: principalId
        permissions: {
          secrets: [
            'get'
            'list'
          ]
          certificates: [
            'get'
            'list'
          ]
        }
      }
    ]
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output keyVaultName string = keyVault.name
