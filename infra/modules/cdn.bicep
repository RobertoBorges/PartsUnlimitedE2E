/*
  CDN Module
  
  This module deploys Azure CDN to optimize delivery of static content for the PartsUnlimited application.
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

@description('The hostname of the web app to use as an origin')
param webAppHostname string

// ------------------------------------------------------------
// Variables
// ------------------------------------------------------------
var cdnProfileName = '${baseName}-cdn'
var cdnEndpointName = '${baseName}-endpoint'

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// CDN Profile
resource cdnProfile 'Microsoft.Cdn/profiles@2023-05-01' = {
  name: cdnProfileName
  location: location
  tags: tags
  sku: {
    name: 'Standard_Microsoft'
  }
}

// CDN Endpoint
resource cdnEndpoint 'Microsoft.Cdn/profiles/endpoints@2023-05-01' = {
  parent: cdnProfile
  name: cdnEndpointName
  location: location
  tags: tags
  properties: {
    originHostHeader: webAppHostname
    isHttpAllowed: false
    isHttpsAllowed: true
    queryStringCachingBehavior: 'UseQueryString'
    optimizationType: 'GeneralWebDelivery'
    origins: [
      {
        name: 'web-app-origin'
        properties: {
          hostName: webAppHostname
          originHostHeader: webAppHostname
          httpsPort: 443
          enabled: true
        }
      }
    ]
    contentTypesToCompress: [
      'application/javascript'
      'text/css'
      'text/html'
      'text/javascript'
      'application/json'
      'image/svg+xml'
      'application/font-woff'
      'application/font-woff2'
    ]
    isCompressionEnabled: true
    // We'll configure caching rules in the Azure Portal
    // as the Bicep schema for delivery policies is complex
  }
}

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output cdnProfileName string = cdnProfile.name
output cdnEndpointName string = cdnEndpoint.name
output cdnEndpointHostName string = cdnEndpoint.properties.hostName
