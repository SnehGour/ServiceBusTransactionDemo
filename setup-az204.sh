az group create -n rg_delete -l eastasia

az servicebus namespace create -g rg_delete -n snehgour --sku standard

az servicebus queue create -g rg_delete --namespace-name snehgour -n orders

az servicebus queue create -g rg_delete --namespace-name snehgour -n payments

