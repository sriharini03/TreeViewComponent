using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using TreeViewApi.Models;
using TreeViewApi.Repositories;

namespace TreeViewApi.Controllers
{
    [ApiController]
    [Route("api/tree")]
    public class TreeController : ControllerBase
    {
        private readonly ITreeNodeRepository _repo;
        public TreeController(ITreeNodeRepository repo)
        {
            _repo = repo;
        }

    [HttpGet("nodes")]
    public async Task<IActionResult> GetAllNodes()
    {
        try
        {
            var flat = await _repo.GetAllNodesAsync();
            var nested = BuildTree(flat);
            return Ok(nested);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("nodes/{id:int}")]
    public async Task<IActionResult> GetNodeById(int id)
        {
            try
            {
                var node = await _repo.GetNodeByIdAsync(id);

                if(node == null)
                    return NotFound($"Node {id} not found");
                
                return Ok(node);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    [HttpGet("nodes/{id:int}/children")]
    public async Task<IActionResult> GetChildNodes(int id)
        {
            try
            {
                var nodes = await _repo.GetChildNodesAsync(id);
                return Ok(nodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    [HttpPost("nodes")]
    public async Task<IActionResult> AddNode([FromBody] TreeNode node)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(node.Label))
                    return BadRequest("Label is required");
                
                var newId = await _repo.AddNodeAsync(node);
                var created = await _repo.GetNodeByIdAsync(newId);
                return CreatedAtAction(nameof(GetNodeById), new{id = newId}, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    [HttpPut("nodes/{id:int}")]
    public async Task<IActionResult> UpdateNode(int id, [FromBody] TreeNode node)
        {
            try
            {
                node.Id = id;
                var updated = await _repo.UpdateNodeAsync(node);

                if(!updated)
                    return NotFound($"Node {id} not found");

                var result = await _repo.GetNodeByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    
    [HttpDelete("node/{id:int}")]
    public async Task<IActionResult> DeleteNode(int id)
        {
            try
            {
                var deleted = await _repo.DeleteNodeAsync(id);

                if(!deleted)
                    return NotFound($"Node {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    private List<TreeNode> BuildTree(List<TreeNode> flat)
    {
        var map = flat.ToDictionary(n => n.Id);
        var roots = new List<TreeNode>();
    
        foreach (var node in flat)
        {
            node.Children = new List<TreeNode>();
        }
    
        foreach (var node in flat)
        {
            if (node.ParentId == null)
                roots.Add(node);
            else
            {
                map[node.ParentId.Value].Children!.Add(node);
            }
        }
    
        return roots;
    }
    }
}
