namespace HTMX.Test.Integration;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Playwright;

/// <summary>
/// Reads, in a browser test, Edge's accessibility tree: what Edge gives a screen reader, which the page's markup does
/// not settle alone, since a stylesheet can change it: one that changes how a table's parts are displayed can take its
/// semantics away, and text it adds before or after an element is read as part of the element's name.
/// </summary>
/// <remarks>
/// The tree is read through the Chrome DevTools Protocol, which Edge speaks: <c>Accessibility.getFullAXTree</c>.
/// Playwright's own role queries work each role out from the markup, as the ARIA specification says to, so they cannot
/// tell what the browser did with it.
/// </remarks>
internal static class AccessibilityTree
{
    // What is read of an element that is not there, or that Edge gives no node.
    private static readonly AccessibleNode Nothing = new AccessibleNode
    {
        Role = string.Empty,
        Name = string.Empty,
        Required = false,
    };

    /// <summary>
    /// Counts the table its caption names, and its rows, column headers and cells, as Edge gives them to assistive
    /// technology, leaving out the nodes Edge ignores.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="caption">The table's caption, which is its accessible name.</param>
    /// <returns>How many of each the tree holds; none of any when no table has that name.</returns>
    internal static async Task<TableRoles> ReadTableAsync(IPage page, string caption)
    {
        ICDPSession devTools = await page.Context.NewCDPSessionAsync(page).ConfigureAwait(false);
        JsonElement? tree = await devTools.SendAsync("Accessibility.getFullAXTree").ConfigureAwait(false);
        JsonElement[] nodes = NodesOf(tree);
        Dictionary<string, JsonElement> byId = nodes.ToDictionary(
            static node => ValueOf(node, "nodeId"),
            StringComparer.Ordinal);
        Dictionary<string, int> roles = nodes
            .Where(node => RoleOf(node) == "table" && NameOf(node) == caption)
            .SelectMany(table => SelfAndDescendants(table, byId))
            .Where(static node => !node.GetProperty("ignored").GetBoolean())
            .GroupBy(RoleOf, StringComparer.Ordinal)
            .ToDictionary(static group => group.Key, static group => group.Count(), StringComparer.Ordinal);
        return new TableRoles
        {
            Tables = roles.GetValueOrDefault("table"),
            Rows = roles.GetValueOrDefault("row"),
            ColumnHeaders = roles.GetValueOrDefault("columnheader"),
            Cells = roles.GetValueOrDefault("cell"),
        };
    }

    /// <summary>
    /// Reads what Edge gives a screen reader of an element: its role; its accessible name, which for a control is its
    /// label's text, with any text the stylesheet adds to the label that is not given empty alt text; and whether it
    /// is required.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="selector">A selector that finds the element, such as <c>#Input_Name</c>.</param>
    /// <returns>The element's node, or one with no role and no name when the selector finds nothing.</returns>
    internal static async Task<AccessibleNode> ReadNodeAsync(IPage page, string selector)
    {
        ICDPSession devTools = await page.Context.NewCDPSessionAsync(page).ConfigureAwait(false);
        Dictionary<string, object> find = new Dictionary<string, object>
        {
            ["expression"] = "document.querySelector(" + JsonSerializer.Serialize(selector) + ")",
        };
        JsonElement? found = await devTools.SendAsync("Runtime.evaluate", find).ConfigureAwait(false);
        string element = ObjectIdOf(found);
        if (element.Length == 0)
        {
            return Nothing;
        }

        Dictionary<string, object> read = new Dictionary<string, object>
        {
            ["objectId"] = element,
            ["fetchRelatives"] = false,
        };
        JsonElement? tree = await devTools.SendAsync("Accessibility.getPartialAXTree", read)
            .ConfigureAwait(false);
        JsonElement[] nodes = NodesOf(tree);
        if (nodes.Length == 0)
        {
            return Nothing;
        }

        JsonElement node = nodes[0];
        return new AccessibleNode { Role = RoleOf(node), Name = NameOf(node), Required = IsRequired(node) };
    }

    /// <summary>
    /// Reads the id the protocol gave the element a script found, by which a later command names it.
    /// </summary>
    /// <param name="found">The protocol's answer to the script, or <see langword="null"/> when it gave none.</param>
    /// <returns>The element's id, or an empty string when the script found no element.</returns>
    private static string ObjectIdOf(JsonElement? found)
    {
        if (found is null)
        {
            return string.Empty;
        }

        JsonElement answer = found.Value;
        JsonElement result = answer.GetProperty("result");
        return ValueOf(result, "objectId");
    }

    /// <summary>
    /// Reads the nodes of the tree the protocol answered with.
    /// </summary>
    /// <param name="tree">The protocol's answer, or <see langword="null"/> when it gave none.</param>
    /// <returns>The tree's nodes, in the order the protocol gave them.</returns>
    private static JsonElement[] NodesOf(JsonElement? tree)
    {
        if (tree is null)
        {
            return [];
        }

        JsonElement answer = tree.Value;
        JsonElement nodes = answer.GetProperty("nodes");
        return nodes.EnumerateArray().ToArray();
    }

    /// <summary>
    /// Reads a node and every node under it, the nodes Edge ignores included, since a node it ignores, such as a
    /// table's row group, can hold nodes it does not.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <param name="byId">Every node in the tree, by its id.</param>
    /// <returns>The node, then the nodes under it.</returns>
    private static IEnumerable<JsonElement> SelfAndDescendants(
        JsonElement node,
        IReadOnlyDictionary<string, JsonElement> byId)
    {
        return ChildIdsOf(node)
            .Where(byId.ContainsKey)
            .SelectMany(id => SelfAndDescendants(byId[id], byId))
            .Prepend(node);
    }

    /// <summary>
    /// Reads the ids of a node's children.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>Its children's ids, none when it has no children.</returns>
    private static IEnumerable<string> ChildIdsOf(JsonElement node)
    {
        if (!node.TryGetProperty("childIds", out JsonElement ids))
        {
            return [];
        }

        return ids.EnumerateArray().Select(static id => id.ToString());
    }

    /// <summary>
    /// Reads a node's role, such as table or cell.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The role, or an empty string when the node has none.</returns>
    private static string RoleOf(JsonElement node)
    {
        return ValueOf(node, "role");
    }

    /// <summary>
    /// Reads a node's accessible name.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The name, or an empty string when the node has none.</returns>
    private static string NameOf(JsonElement node)
    {
        return ValueOf(node, "name");
    }

    /// <summary>
    /// Says whether a node is required, as a control that says <c>aria-required="true"</c> or <c>required</c> is.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when Edge gives the node the required property, set.</returns>
    private static bool IsRequired(JsonElement node)
    {
        if (!node.TryGetProperty("properties", out JsonElement properties))
        {
            return false;
        }

        return properties.EnumerateArray()
            .Any(static property => ValueOf(property, "name") == "required" && IsSet(property));
    }

    /// <summary>
    /// Says whether one of a node's properties, a flag such as required, is set.
    /// </summary>
    /// <param name="property">The property, a name and a value that holds a value of its own.</param>
    /// <returns><see langword="true"/> when the property's value is true.</returns>
    private static bool IsSet(JsonElement property)
    {
        if (!property.TryGetProperty("value", out JsonElement field)
            || !field.TryGetProperty("value", out JsonElement value))
        {
            return false;
        }

        return value.ValueKind == JsonValueKind.True;
    }

    /// <summary>
    /// Reads one of a node's properties: as written when it is a string, such as the node's id, or the value it holds
    /// when it is an object, as a role and a name are.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <param name="property">The property's name.</param>
    /// <returns>The property's value, or an empty string when the node does not have it.</returns>
    private static string ValueOf(JsonElement node, string property)
    {
        if (!node.TryGetProperty(property, out JsonElement field))
        {
            return string.Empty;
        }

        if (field.ValueKind != JsonValueKind.Object || !field.TryGetProperty("value", out JsonElement value))
        {
            return field.ToString();
        }

        return value.ToString();
    }
}
