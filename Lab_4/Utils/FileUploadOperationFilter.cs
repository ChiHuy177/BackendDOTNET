using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Lab_4.Utils
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Check if the action has Consumes attribute with multipart/form-data
            var consumesAttribute = context.MethodInfo.GetCustomAttributes(true)
                .OfType<Microsoft.AspNetCore.Mvc.ConsumesAttribute>()
                .FirstOrDefault();

            if (consumesAttribute == null || !consumesAttribute.ContentTypes.Contains("multipart/form-data"))
                return;

            // Get all form parameters
            var formParams = context.ApiDescription.ParameterDescriptions
                .Where(p => p.Source.Id == "Form" || p.Source.Id == "Body")
                .ToList();

            if (!formParams.Any())
                return;

            // Clear existing parameters
            operation.Parameters.Clear();

            var properties = new Dictionary<string, OpenApiSchema>();
            var requiredParams = new HashSet<string>();

            foreach (var param in formParams)
            {
                // Handle IFormFile
                if (param.Type == typeof(IFormFile))
                {
                    properties[param.Name] = new OpenApiSchema
                    {
                        Type = "string",
                        Format = "binary"
                    };
                }
                // Handle complex types (like Book model)
                else if (param.Type.IsClass && param.Type != typeof(string))
                {
                    // Flatten the complex type properties
                    var modelProperties = param.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    
                    foreach (var prop in modelProperties)
                    {
                        // Skip navigation properties and collections
                        if (prop.PropertyType.IsClass && 
                            prop.PropertyType != typeof(string) && 
                            !prop.PropertyType.IsValueType)
                        {
                            // Check if it's a collection
                            if (typeof(System.Collections.IEnumerable).IsAssignableFrom(prop.PropertyType))
                                continue;
                            
                            // Skip navigation properties (likely has ForeignKey attribute)
                            continue;
                        }

                        var propName = $"{param.Name}.{prop.Name}";
                        var schema = GetSchemaForType(prop.PropertyType);
                        
                        if (schema != null)
                        {
                            properties[propName] = schema;

                            // Check if property is required
                            var requiredAttr = prop.GetCustomAttribute<RequiredAttribute>();
                            if (requiredAttr != null)
                            {
                                requiredParams.Add(propName);
                            }
                        }
                    }
                }
                // Handle simple types
                else
                {
                    var schema = GetSchemaForType(param.Type);
                    if (schema != null)
                    {
                        properties[param.Name] = schema;

                        // Add to required if it's not nullable and not IFormFile
                        if (param.Type != typeof(IFormFile) && 
                            !param.Type.IsGenericType && 
                            Nullable.GetUnderlyingType(param.Type) == null &&
                            param.Type.IsValueType)
                        {
                            requiredParams.Add(param.Name);
                        }
                    }
                }
            }

            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = properties,
                            Required = requiredParams
                        }
                    }
                }
            };
        }

        private OpenApiSchema? GetSchemaForType(Type type)
        {
            if (type == typeof(IFormFile))
            {
                return new OpenApiSchema
                {
                    Type = "string",
                    Format = "binary"
                };
            }
            else if (type == typeof(string))
            {
                return new OpenApiSchema { Type = "string" };
            }
            else if (type == typeof(DateTime))
            {
                return new OpenApiSchema
                {
                    Type = "string",
                    Format = "date-time"
                };
            }
            else if (type == typeof(DateTime?))
            {
                return new OpenApiSchema
                {
                    Type = "string",
                    Format = "date-time",
                    Nullable = true
                };
            }
            else if (type == typeof(bool))
            {
                return new OpenApiSchema { Type = "boolean" };
            }
            else if (type == typeof(bool?))
            {
                return new OpenApiSchema { Type = "boolean", Nullable = true };
            }
            else if (type == typeof(int))
            {
                return new OpenApiSchema
                {
                    Type = "integer",
                    Format = "int32"
                };
            }
            else if (type == typeof(int?))
            {
                return new OpenApiSchema
                {
                    Type = "integer",
                    Format = "int32",
                    Nullable = true
                };
            }
            else if (type.IsValueType)
            {
                return new OpenApiSchema { Type = "string" };
            }

            return null;
        }
    }
}
