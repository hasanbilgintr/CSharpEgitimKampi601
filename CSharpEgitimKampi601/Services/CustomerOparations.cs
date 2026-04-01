using CSharpEgitimKampi601.Entities;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi601.Services
{
    public class CustomerOparations
    {
        public void AddCustomer(Customer customer)
        {
            var connection = new MongoDbCollection();
            var customerCollection = connection.GetCustomerCollection();


            var document = new BsonDocument
            {
                 {"CustomerName", customer.CustomerName },
                { "CustomerSurname", customer.CustomerSurname },
                { "CustomerCity", customer.CustomerCity },
                { "CustomerBalance", customer.CustomerBalance },
                { "CustomerShoppingCount", customer.CustomerShoppingCount }
            };
            customerCollection.InsertOne(document);


        }

        public List<Customer> GetAllCustomer()
        {
            var connection = new MongoDbCollection { };
            var customerCollection = connection.GetCustomerCollection();
            var customers = customerCollection.Find(new BsonDocument()).ToList();
            List<Customer> customerList = new List<Customer>();

            foreach (var cus in customers)
            {
                customerList.Add(new Customer
                {
                    CustomerId = cus["_id"].ToString(),
                    CustomerBalance = decimal.Parse(cus["CustomerBalance"].ToString()),
                    CustomerCity = cus["CustomerCity"].ToString(),
                    CustomerName = cus["CustomerName"].ToString(),
                    CustomerShoppingCount = int.Parse(cus["CustomerShoppingCount"].ToString()),
                    CustomerSurname = cus["CustomerSurname"].ToString()
                });
            }
            return customerList;
        }


        public void DeleteCustomer(string id)
        {
            var connection = new MongoDbCollection();
            var customerCollection = connection.GetCustomerCollection();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            customerCollection.DeleteOne(filter);
        }

        public void UpdateCustomer(Customer customer)
        {
            var connection = new MongoDbCollection();
            var customerCollection = connection.GetCustomerCollection();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(customer.CustomerId));
            var updatedValue = Builders<BsonDocument>.Update
            .Set("CustomerName", customer.CustomerName)
            .Set("CustomerSurname", customer.CustomerSurname)
            .Set("CustomerCity", customer.CustomerCity)
            .Set("CustomerBalance", customer.CustomerBalance)
            .Set("CustomerShoppingCount", customer.CustomerShoppingCount);
            customerCollection.UpdateOne(filter, updatedValue);

        }



        public Customer GetCustomerById(string id)
        {

            var connection = new MongoDbCollection();
            var customerCollection = connection.GetCustomerCollection();
            var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = customerCollection.Find(filter).FirstOrDefault();
            return new Customer
            {
                CustomerBalance = decimal.Parse(result["CustomerBalance"].ToString()),
                CustomerCity = result["CustomerCity"].ToString(),
                CustomerId = id,
                CustomerName = result["CustomerName"].ToString(),
                CustomerShoppingCount = int.Parse(result["CustomerShoppingCount"].ToString()),
                CustomerSurname = result["CustomerSurname"].ToString()
            };
        }
    }
}
