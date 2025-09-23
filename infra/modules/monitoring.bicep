/*
  Monitoring Module
  
  This module deploys Application Insights and related monitoring resources.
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
var appInsightsName = '${baseName}-ai'
var logAnalyticsName = '${baseName}-log'

// ------------------------------------------------------------
// Resources
// ------------------------------------------------------------

// Log Analytics Workspace
resource logAnalytics 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: logAnalyticsName
  location: location
  tags: tags
  properties: {
    retentionInDays: 30
    sku: {
      name: 'PerGB2018'
    }
    workspaceCapping: {
      dailyQuotaGb: 1
    }
  }
}

// Application Insights
resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  tags: tags
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: logAnalytics.id
    publicNetworkAccessForIngestion: 'Enabled'
    publicNetworkAccessForQuery: 'Enabled'
  }
}

// We'll create dashboards using the Azure Portal or workbooks instead
// to avoid schema complexity in the Bicep file

// ------------------------------------------------------------
// Outputs
// ------------------------------------------------------------
output appInsightsName string = appInsights.name
output appInsightsId string = appInsights.id
output appInsightsConnectionString string = appInsights.properties.ConnectionString
output logAnalyticsWorkspaceId string = logAnalytics.id
