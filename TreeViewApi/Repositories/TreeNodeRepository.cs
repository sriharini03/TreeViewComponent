using System.Data;
using Microsoft.Data.SqlClient;
using TreeViewApi.Models;

namespace TreeViewApi.Repositories
{
    public class TreeNodeRepository : ITreeNodeRepository
    {
        private readonly string _connectionString;

        public TreeNodeRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("TreeViewDb");
        }
        public async Task<int> AddNodeAsync(TreeNode node)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                @"INSERT INTO TreeNodes (ParentId, Label)
                OUTPUT INSERTED.Id
                VALUES (@ParentId, @Label)", conn);
            cmd.Parameters.Add("@ParentId", SqlDbType.Int).Value = 
                node.ParentId.HasValue ? node.ParentId.Value : DBNull.Value;
            cmd.Parameters.AddWithValue("@Label", node.Label);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> DeleteNodeAsync(int id)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "DELETE FROM TreeNodes WHERE Id = @Id", conn
            );

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;

        }

        public async Task<List<TreeNode>> GetAllNodesAsync()
        {
            var nodes = new List<TreeNode>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "SELECT Id, ParentId, Label FROM TreeNodes ORDER BY ParentId, Label", conn);
            
            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader. ReadAsync())
            {
                nodes.Add(MapRow(reader));
            }
            return nodes;
        }

        private TreeNode MapRow(IDataRecord row) => new()
        {
            Id = row.GetInt32(row.GetOrdinal("Id")),
            ParentId = row.IsDBNull(row.GetOrdinal("ParentId")) ?
                       null : row.GetInt32(row.GetOrdinal("ParentId")),
            Label = row.GetString(row.GetOrdinal("Label"))
          
        };

        public async Task<List<TreeNode>> GetChildNodesAsync(int parentId)
        {
            var nodes = new List<TreeNode>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "SELECT Id, ParentId, Label FROM TreeNodes WHERE ParentId = @ParentId", conn
            );

            cmd.Parameters.AddWithValue("@ParentId", parentId);

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                nodes.Add(MapRow(reader));
            }

            return nodes;
        }

        public async Task<TreeNode> GetNodeByIdAsync(int id)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(
                "SELECT Id, ParentId, Label FROM TreeNodes WHERE Id = @Id", conn
            );

            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            if(await reader.ReadAsync())
                return MapRow(reader);
            
            return null;
        }

        public async Task<bool> UpdateNodeAsync(TreeNode node)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(@"
                UPDATE TreeNodes 
                SET ParentId = @ParentId,
                    Label = @Label
                WHERE Id = @Id", conn
            );

            cmd.Parameters.Add("@ParentId", SqlDbType.Int).Value = 
                node.ParentId.HasValue ? node.ParentId.Value : DBNull.Value;
            cmd.Parameters.AddWithValue("@Label", node.Label);
            cmd.Parameters.AddWithValue("@Id", node.Id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
    }
}