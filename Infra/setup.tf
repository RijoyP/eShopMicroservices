#terraform {
  #required_providers {
    #azurerm = {
      #source  = "hashicorp/azurerm"
      #version = "~> 3.84.0"
    #}
    #azuread = {
      #source  = "hashicorp/azurerd"
      #version = "= 2.15.0"
    #}
  #}  
#}

terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "=4.22.0"
    }
    azapi = {
      source  = "azure/azapi"
      version = ">= 1.13.0"
    }
  }
}


provider "azurerm" {
    features {
       resource_group {
           prevent_deletion_if_contains_resources = true
       }
    }
}

terraform {
  backend "azurerm" {
    resource_group_name   = "base-rg"
    storage_account_name  = "basesa"
    container_name        = "eshopmicroservice"
    key                   = "eshopmicroservice.tfstate"
  }
}
