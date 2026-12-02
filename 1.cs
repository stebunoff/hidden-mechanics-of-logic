public class DatabaseStorage : Storage {
  private readonly IDbConnection _connection;

  public DatabaseStorage(IDbConnection connection) {
      _connection = connection;
  }

  public void save(string Data) {
    using IDbCommand command = _connection.CreateCommand();

    command.CommandText = "INSERT INTO Storage (Data) VALUES (@data)";

    IDbDataParameter parameter = command.CreateParameter();
    parameter.ParameterName = "@data";
    parameter.Value = data;

    command.Parameters.Add(parameter);
    command.ExecuteNonQuery();
  }

  public string retrieve(int id) {
    using IDbCommand command = _connection.CreateCommand();

    command.CommandText = "SELECT Data FROM Storage WHERE Id = @id";

    IDbDataParameter parameter = command.CreateParameter();
    parameter.ParameterName = "@id";
    parameter.Value = id;

    command.Parameters.Add(parameter);

    return command.ExecuteScalar() as string ?? throw new KeyNotFoundException($"Record {id} not found");
  }
}
