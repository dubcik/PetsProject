using System.ComponentModel.DataAnnotations;

namespace PetsProject.Core.Helper
{
    public static class DisplayNameHelper
    {
        public static string GetDisplayName(Type type)
        {
            var displayAttr = type.GetCustomAttributes(typeof(DisplayAttribute), true)
                                  .FirstOrDefault() as DisplayAttribute;

            return displayAttr?.Name ?? type.Name;
        }

        public static string GetDisplayName<T>()
        {
            return GetDisplayName(typeof(T));
        }
    }
}