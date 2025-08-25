using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc;

namespace _30_WebAPiConventionDemo.Conventions
{
    public class MyApiConventions
    {
        // Convention for GET actions that return a list of items
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesDefaultResponseType] // Catches any other unhandled responses, often means success with a body.
        public static void GetList()
        {
            // This method does nothing, it's just a placeholder for attributes.
            // It implicitly matches methods named "GetList" or similar via "match behavior" (not explicitly defined here,
            // but implied by DefaultApiConventions' logic which matches Get without params).
        }

        // Convention for GET actions that retrieve a single item by ID
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // For invalid ID formats (e.g., non-numeric)
        [ProducesDefaultResponseType]
        // This convention will apply to methods starting with "Get" that take an "id" parameter.
        // DefaultApiConventions already does this based on common patterns.
        // We can be more explicit with ApiConventionNameMatch/TypeMatch
        public static void Get(
            [ApiConventionNameMatch(ApiConventionNameMatchBehavior.Suffix)] // Parameter name must end with "id"
            [ApiConventionTypeMatch(ApiConventionTypeMatchBehavior.Any)] // Parameter can be any type
            object id) // Using object to match any type of ID (int, string, GUID etc.)
        {
            // This method does nothing, it's just a placeholder for attributes.
        }

        // Convention for POST actions
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public static void Post(
            [ApiConventionTypeMatch(ApiConventionTypeMatchBehavior.Any)] // Match any type for parameter
            object model) // Represents the body parameter
        {
        }
    }
}
