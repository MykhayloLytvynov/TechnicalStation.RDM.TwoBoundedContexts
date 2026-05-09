using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace Common.Tests.Extensions
{

    public static class ReflectionExtensions
    {
        public static T DeepCopyX<T>(this T element) where T : class
        {
            var serialized = JsonSerializer.Serialize(element);
            return JsonSerializer.Deserialize<T>(serialized);
        }

        // Assuming you have a DeepClone method - here's a simple implementation
        public static T DeepCloneX<T>(this T source) where T : class
        {
            // If your commands are records or have copy constructors, use that
            // Otherwise, use serialization or memberwise clone
            // For simplicity in tests, we'll use reflection-based clone

            if (source == null) return null;

            var type = source.GetType();
            var constructor = type.GetConstructor(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                Type.EmptyTypes,
                null);

            if (constructor != null)
            {
                var clone = constructor.Invoke(null) as T;

                // Copy all properties
                foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (property.CanRead && property.CanWrite)
                    {
                        var value = property.GetValue(source);
                        property.SetValue(clone, value);
                    }
                }

                return clone;
            }

            throw new InvalidOperationException($"Type {type.Name} does not have a parameterless constructor");
        }

        public static T DeepCopy<T>(this T obj) where T: class
        {

            if (obj == null)
                return null;
            Type type = obj.GetType();


            if (type.IsClass)
            {

                object toret = Activator.CreateInstance(obj.GetType());
                FieldInfo[] fields = type.GetFields(BindingFlags.Public |
                                                    BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (FieldInfo field in fields)
                {
                    object fieldValue = field.GetValue(obj);
                    if (fieldValue == null)
                        continue;
                    field.SetValue(toret, DeepCopy(fieldValue));
                }
                return (T)toret;
            }
            else
                throw new ArgumentException("Unknown type");

        }

        private const BindingFlags DeclaredOnlyLookup = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        
        public static T SetProperty<T,TValue>(this T model, Expression<Func<T, TValue>> selector, TValue value) where T : class
        {
            var setter = GetSetterForProperty<T, TValue>(selector);
            setter?.Invoke(model, value);
            return model;
        }

        public static Action<T, TValue>? GetSetterForProperty<T, TValue> (Expression<Func<T, TValue>> selector) where T : class
        {
            
            var expression = selector.Body;
            var propertyInfo = expression.NodeType == ExpressionType.MemberAccess ? (PropertyInfo)((MemberExpression)expression).Member : null;

            if (propertyInfo is null)
            {
                return null;
            }

            var setter = GetPropertySetter(propertyInfo);

            return setter;

            static Action<T, TValue> GetPropertySetter(PropertyInfo prop)
            {
                var setter = prop.GetSetMethod(nonPublic: true);
                if (setter is not null)
                {
                    return (obj, value) => setter.Invoke(obj, new object?[] { value });
                }

                var backingField = prop.DeclaringType?.GetField($"<{prop.Name}>k__BackingField", DeclaredOnlyLookup);
                if (backingField is null)
                {
                    throw new InvalidOperationException($"Could not find a way to set {prop.DeclaringType?.FullName}.{prop.Name}. Try adding a private setter.");
                }

                return (obj, value) => backingField.SetValue(obj, value);
            }
        }
    }
}
