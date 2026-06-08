namespace TreeViewApi.Models
{
    public class TreeNode
    {
        public int? Id {get; set;}
        public int? ParentId {get; set;}
        public string Label {get; set;}
        public List<TreeNode> Children {get; set;}
    }
}