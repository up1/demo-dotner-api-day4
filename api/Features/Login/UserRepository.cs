using Npgsql;

namespace Api.Features.Login;

public sealed class UserRepository(NpgsqlDataSource dataSource)
{
    public async Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand(
            """
            SELECT id, username, password, admintrationlevel, area_of_responsibility
            FROM "user"
            WHERE username = $1
            """);
        command.Parameters.AddWithValue(username);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new User(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            (AdministrationLevel)reader.GetInt32(3),
            reader.IsDBNull(4) ? null : reader.GetInt32(4));
    }
}
