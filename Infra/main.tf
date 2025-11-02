locals{
  base_name = "eshopmicroservice"
}

data "azurerm_client_config" "current" {}

module "resource_group" {
  source              = "../terraform-modules/Modules/ResourceGroup"
  resource_group_name = "${local.base_name}-rg"
  location            = "Norway East"
}

# Define the virtual network and subnet
module "vnet" {
  source                  = "../terraform-modules/Modules/VirtualNetwork"
  vnet_name               = "${local.base_name}-vnet"
  vnet_address_space      = ["10.2.0.0/16"]
  resource_group_name     = module.resource_group.resource_group_name
  resource_group_location = module.resource_group.location
}

module "subnet" {
  source                    = "../terraform-modules/Modules/Subnet"
  subnet_name               = "${local.base_name}-standard-subnet"
  subnet_address_prefixes   = ["10.2.0.0/27"]
  resource_group_name       = module.resource_group.resource_group_name
  virtual_network_name      = module.vnet.vnet_name
}

# AKS dedicated subnet
module "subnet-aks" {
  source                    = "../terraform-modules/Modules/Subnet"
  subnet_name               = "${local.base_name}-aks-subnet"
  subnet_address_prefixes   = ["10.2.1.0/28"]
  resource_group_name       = module.resource_group.resource_group_name
  virtual_network_name      = module.vnet.vnet_name
  create_delegation         = true
  delegation_name           = "${local.base_name}-aks-delegation"
  delegation_service        = "Microsoft.ContainerService/managedClusters"
  depends_on                = [module.vnet]
}

# Egress / private endpoint subnet for ACR / KeyVault
module "subnet-linux-egress" {
  source                    = "../terraform-modules/Modules/Subnet"
  subnet_name               = "${local.base_name}-linux-egress"
  subnet_address_prefixes   = ["10.2.2.0/28"]
  resource_group_name       = module.resource_group.resource_group_name
  virtual_network_name      = module.vnet.vnet_name
}

# AKS cluster using dedicated subnet
module "aks" {
  source = "../terraform-modules/Modules/AKS"
  
  cluster_name            = "${local.base_name}-aks"
  resource_group_location = module.resource_group.location
  resource_group_name     = module.resource_group.resource_group_name
  node_pool_name          = "agentpool"
  dns_prefix              = "aks-cluster"
  node_pool_count         = 3
  node_vm_size            = "Standard_D2s_v4"
  vnet_subnet_id          = module.subnet.subnet_id
  #private_cluster_enabled = false
  depends_on              = [module.subnet]
}

# ACR using egress subnet for private endpoint
module "acr" {
  source                  = "../terraform-modules/Modules/ContainerRegistry"
  acr_name                = "${local.base_name}acr"
  resource_group_name     = module.resource_group.resource_group_name
  resource_group_location = module.resource_group.location
  acr_sku                 = "Basic"
  principal_id            = module.aks.workload_identity_principal_id
  admin_enabled           = false
  public_access           = true   # Disable public access for private endpoint
  #subnet_id               = module.subnet-linux-egress.subnet_id
}


#module "keyvault" {
  #source              = "../terraform-modules/Modules/KeyVault"
  #name                = "${local.base_name}-kv"
  #location            = module.resource_group.location
  #resource_group_name = module.resource_group.resource_group_name
  #tenant_id           = data.azurerm_client_config.current.tenant_id
  
  # Grant access to current user
  #object_id = data.azurerm_client_config.current.object_id
  
  # Grant access to AKS workload identity
  #workload_identity_principal_id = module.aks.workload_identity_principal_id
#}

# SQL Server Module
#module "sql_server" {
  #source                       = "../terraform-modules/Modules/SqlServer"
  #name                         = "${local.base_name}sql"
  #location                     = module.resource_group.location
  #resource_group_name          = module.resource_group.resource_group_name
  #administrator_login          = "sqladmin"
  #administrator_login_password = "sqlserver@123"
#}

# SQL Database Module
#module "sql_database" {
  #source              = "../terraform-modules/Modules/SqlDatabase"
  #name                = "OrderDB"
  #server_id           = module.sql_server.sql_server_id
#}

# PostgreSQL Module
module "postgresql" {
  source                       = "../terraform-modules/Modules/PostgresSql"
  name                         = "${local.base_name}postgres"
  location                     = module.resource_group.location
  resource_group_name          = module.resource_group.resource_group_name
  administrator_login          = "postgres"
  administrator_login_password = "postgres123"
}

#module "postgres_db1" {
  #source              = "../terraform-modules/Modules/PostgresDB"
  #name                = "CatelogDB"
  #resource_group_name = module.resource_group.resource_group_name
  #server_id           = module.postgresql.id
#}

module "postgres_db2" {
  source              = "../terraform-modules/Modules/PostgresDB"
  name                = "BasketDB"
  resource_group_name = module.resource_group.resource_group_name
  server_id           = module.postgresql.id
}
