using System.Data;
using Microsoft.Data.SqlClient;

public class ProductRepo
{
    private readonly IDbConnection _dbConnection;

    public ProductRepo(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }


    //insert
    public int AddProduct(string name, decimal price)
    {
        using var connection = _dbConnection;
        var command = _dbConnection.CreateCommand();
        command.CommandText = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";

        var nameParam = command.CreateParameter();
        nameParam.ParameterName = "@Name";
        nameParam.Value = name;
        command.Parameters.Add(nameParam);

        var priceParam = command.CreateParameter();
        priceParam.ParameterName = "@Price";
        priceParam.Value = price;
        command.Parameters.Add(priceParam);

        _dbConnection.Open();
        command.ExecuteScalar();
        _dbConnection.Close();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    //filling Dataset snapshot (Adapter open/Close)
    public DataSet GetAllProducts()
    {
        using var connection = _dbConnection;
        var command = _dbConnection.CreateCommand();
        command.CommandText = "SELECT * FROM Products";

        var adapter = new SqlDataAdapter((SqlCommand)command);
        var dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
    }

    
}