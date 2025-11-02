minikube delete --all
minikube start --driver=docker --cpus=4 --memory=7168

cd .\Deployements\ 

docker build -t rijoyp/basketapi:2.0.0 -f services/Basket/BasketApi/Dockerfile .


docker build -t rijoyp/discountapi:2.0.0 -f services/Discount/DiscountApi/Dockerfile .    

docker build -t rijoyp/catelogapi:2.0.0 -f services/Catelog/CatelogApi/Dockerfile .    

docker build -t rijoyp/orderapi:2.0.0 -f services/Order/OrderApi/Dockerfile .          

kubectl apply -f Deployements/k8s-deploy/namespaces.yaml            

kubectl apply -f Deployements/k8s-deploy/secrets.yaml                             

kubectl apply -f Deployements/k8s-deploy/apis/

kubectl apply -f Deployements/k8s-deploy/postgres/        

kubectl apply -f Deployements/k8s-deploy/redis/ 

kubectl apply -f Deployements/k8s-deploy/sqlserver/     

kubectl apply -f Deployements/k8s-deploy/rabbitmq/                

kubectl apply -f Deployements/k8s-deploy/monitoring/

kubectl create namespace monitoring     

helm repo add prometheus-community https://prometheus-community.github.io/helm-charts

helm install prometheus prometheus-community/prometheus --namespace monitoring

minikube service prometheus-server -n monitoring

helm install grafana grafana/grafana --namespace monitoring               

minikube service grafana -n monitoring                                                                                     