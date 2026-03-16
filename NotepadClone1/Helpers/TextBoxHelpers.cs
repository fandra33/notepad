using System.Windows;
using System.Windows.Controls;

namespace NotepadClone1.Helpers
{
    public static class TextBoxHelpers
    {
        public static readonly DependencyProperty SelectionStartProperty =
            DependencyProperty.RegisterAttached(
                "SelectionStart",
                typeof(int),
                typeof(TextBoxHelpers),
                new PropertyMetadata(0, OnSelectionStartChanged));

        public static int GetSelectionStart(DependencyObject obj) => (int)obj.GetValue(SelectionStartProperty);
        public static void SetSelectionStart(DependencyObject obj, int value) => obj.SetValue(SelectionStartProperty, value);

        private static void OnSelectionStartChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                if (textBox.SelectionStart != (int)e.NewValue)
                {
                    textBox.SelectionStart = (int)e.NewValue;
                    textBox.ScrollToLine(textBox.GetLineIndexFromCharacterIndex(textBox.SelectionStart));
                }
            }
        }

        public static readonly DependencyProperty SelectionLengthProperty =
            DependencyProperty.RegisterAttached(
                "SelectionLength",
                typeof(int),
                typeof(TextBoxHelpers),
                new PropertyMetadata(0, OnSelectionLengthChanged));

        public static int GetSelectionLength(DependencyObject obj) => (int)obj.GetValue(SelectionLengthProperty);
        public static void SetSelectionLength(DependencyObject obj, int value) => obj.SetValue(SelectionLengthProperty, value);

        private static void OnSelectionLengthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                if (textBox.SelectionLength != (int)e.NewValue)
                {
                    textBox.SelectionLength = (int)e.NewValue;
                    if ((int)e.NewValue > 0)
                    {
                        textBox.Focus();
                    }
                }
            }
        }
    }
}
