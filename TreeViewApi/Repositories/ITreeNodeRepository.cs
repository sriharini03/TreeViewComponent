using TreeViewApi.Models;

namespace TreeViewApi.Repositories
{
    public interface ITreeNodeRepository
    {
        Task<List<TreeNode>> GetAllNodesAsync();
        Task<List<TreeNode>> GetChildNodesAsync(int parentId);
        Task<TreeNode> GetNodeByIdAsync(int id);
        Task<int> AddNodeAsync(TreeNode node);
        Task<bool> UpdateNodeAsync(TreeNode node);
        Task<bool> DeleteNodeAsync(int id);
    }
}