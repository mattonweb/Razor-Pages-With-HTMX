namespace HTMX.Adapter.Customers.Data;

using System;
using System.Reflection;
using HTMX.Adapter.Customers.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

/// <summary>
/// Teaches Entity Framework to read a value out of a column that holds JSON, as <see cref="ComparisonTranslations"/>
/// teaches it to compare wrapped values: <see cref="PhoneNumbersExtensions.FirstNumber"/> becomes
/// <c>json_extract("c"."PhoneNumbers", '$[0]')</c>.
/// </summary>
internal static class JsonTranslations
{
    /// <summary>
    /// Maps <see cref="PhoneNumbersExtensions.FirstNumber"/> as a function whose SQL reads the array's first item, which
    /// is NULL when the array is empty.
    /// </summary>
    /// <remarks>
    /// The function is NULL for a column that is not, so no argument passes its nullability on: were the column said to,
    /// Entity Framework would take the answer as never NULL and leave a test for it out of the SQL.
    /// </remarks>
    /// <param name="modelBuilder">The builder for the model.</param>
    internal static void Map(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        const string Name = nameof(PhoneNumbersExtensions.FirstNumber);
        MethodInfo method = typeof(PhoneNumbersExtensions).GetMethod(Name, BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"{nameof(PhoneNumbersExtensions)} has no {Name} to map.");
        modelBuilder
            .HasDbFunction(method)
            .HasTranslation(static arguments => new SqlFunctionExpression(
                "json_extract",
                [arguments[0], new SqlFragmentExpression("'$[0]'")],
                nullable: true,
                argumentsPropagateNullability: [false, false],
                typeof(string),
                typeMapping: null));
    }
}
