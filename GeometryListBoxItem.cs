using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kiosk_Application
{
    public class GeometryListBoxItem : ListBoxItem
    {
        public Geometry IconGeometry { get; set; }
        public string Text { get; set; }

        public GeometryListBoxItem(Geometry geometry, string text)
        {
            IconGeometry = geometry;
            Text = text;

            // Create UI for this item
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(5) };

            var path = new Path
            {
                Data = IconGeometry,
                Width = 20,
                Height = 20,
                Fill = Brushes.Black,
                Stretch = Stretch.Uniform
            };

            var textBlock = new TextBlock
            {
                Text = Text,
                Margin = new Thickness(5, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            panel.Children.Add(path);
            panel.Children.Add(textBlock);
            panel.Width = 200;

            this.Content = panel;
        }
    }
}