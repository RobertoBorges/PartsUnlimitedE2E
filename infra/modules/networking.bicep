/*
  Networking Module
  
  This module deploys the virtual network and related networking resources.
*/

// ------------------------------------------------------------
// Parameters
// ------------------------------------------------------------
@description('Azure region for all resources')
param location string

@description('Base name for all resources')
param baseName string

@description('Resource tags')
param tags object

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var vnetName = '${baseName}-vnet'
var subnetNames = {
  appService: '${baseName}-snet-app'
  privateEndpoints: '${baseName}-snet-pe'
}
var nsgNames = {
  appService: '${baseName}-nsg-app'
  privateEndpoints: '${baseName}-nsg-pe'
}

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// Network Security Group for App Service subnet
resource nsgAppService 'Microsoft.Network/networkSecurityGroups@2023-09-01' = {
  name: nsgNames.appService
  location: location
  tags: tags
  properties: {
    securityRules: [
      {
        name: 'AllowHTTPInbound'
        properties: {
          priority: 100
          direction: 'Inbound'
          access: 'Allow'
          protocol: 'Tcp'
          sourceAddressPrefix: '*'
          sourcePortRange: '*'
          destinationAddressPrefix: '*'
          destinationPortRange: '80'
        }
      }
      {
        name: 'AllowHTTPSInbound'
        properties: {
          priority: 110
          direction: 'Inbound'
          access: 'Allow'
          protocol: 'Tcp'
          sourceAddressPrefix: '*'
          sourcePortRange: '*'
          destinationAddressPrefix: '*'
          destinationPortRange: '443'
        }
      }
      {
        name: 'DenyAllInbound'
        properties: {
          priority: 1000
          direction: 'Inbound'
          access: 'Deny'
          protocol: '*'
          sourceAddressPrefix: '*'
          sourcePortRange: '*'
          destinationAddressPrefix: '*'
          destinationPortRange: '*'
        }
      }
    ]
  }
}

// Network Security Group for Private Endpoints subnet
resource nsgPrivateEndpoints 'Microsoft.Network/networkSecurityGroups@2023-09-01' = {
  name: nsgNames.privateEndpoints
  location: location
  tags: tags
  properties: {
    securityRules: []  // Private endpoints don't need specific inbound rules
  }
}

// Virtual Network
resource vnet 'Microsoft.Network/virtualNetworks@2023-09-01' = {
  name: vnetName
  location: location
  tags: tags
  properties: {
    addressSpace: {
      addressPrefixes: [
        '10.0.0.0/16'
      ]
    }
    subnets: [
      {
        name: subnetNames.appService
        properties: {
          addressPrefix: '10.0.0.0/24'
          networkSecurityGroup: {
            id: nsgAppService.id
          }
          delegations: [
            {
              name: 'delegation'
              properties: {
                serviceName: 'Microsoft.Web/serverFarms'
              }
            }
          ]
        }
      }
      {
        name: subnetNames.privateEndpoints
        properties: {
          addressPrefix: '10.0.1.0/24'
          networkSecurityGroup: {
            id: nsgPrivateEndpoints.id
          }
          privateEndpointNetworkPolicies: 'Disabled'
        }
      }
    ]
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output vnetId string = vnet.id
output vnetName string = vnet.name
output appServiceSubnetId string = vnet.properties.subnets[0].id
output privateEndpointsSubnetId string = vnet.properties.subnets[1].id
