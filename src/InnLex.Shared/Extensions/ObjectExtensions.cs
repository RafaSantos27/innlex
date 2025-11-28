using System.Reflection;

namespace InnLex.Shared.Extensions
{
    public static class ObjectExtensions
    {
        public static T ConvertTo<T>(this object obj) where T : class
        {
            Type type = typeof(T);
            var instance = Activator.CreateInstance(type, nonPublic: true);

            foreach (PropertyInfo prop in obj.GetType().GetProperties())
            {
                var targetProp = type.GetProperty(prop.Name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (targetProp != null && targetProp.CanWrite)
                {
                    targetProp.SetValue(instance, prop.GetValue(obj));
                }
            }

            return (instance as T)!;
        }
    }
}
