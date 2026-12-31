namespace Mjonir.Controls
{
    internal static class DataGridHelper
    {
        internal static void SyncColumnProperty<T>(MjonirObject column, MjonirObject content, MjonirProperty<T> property)
        {
            SyncColumnProperty(column, content, property, property);
        }

        internal static void SyncColumnProperty<T>(MjonirObject column, MjonirObject content, MjonirProperty<T> contentProperty, MjonirProperty<T> columnProperty)
        {
            if (!column.IsSet(columnProperty))
            {
                content.ClearValue(contentProperty);
            }
            else
            {
                content.SetValue(contentProperty, column.GetValue(columnProperty));
            }
        }
    }
}
