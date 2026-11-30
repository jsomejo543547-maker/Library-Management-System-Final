using System.Reflection;

namespace Library_Management_System_v0._1.Controls
{
    internal static class DataGridViewExtensions
    {
        private static readonly PropertyInfo? DoubleBufferedProperty = typeof(DataGridView).GetProperty(
            "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

        public static void EnableDoubleBuffering(this DataGridView grid) =>
            DoubleBufferedProperty?.SetValue(grid, true);
    }
}
