using System;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.Globalization;

namespace ShoeShopva
{
    public partial class ProductEditWindow : Window
    {
 readonly int id;
 string oldPhoto = "", selectedPhoto = "";
 public ProductEditWindow(int id) { InitializeComponent(); this.id=id; Title=(id==0 ? "Добавление " : "Редактирование ")+"товара"; DataRow row=id==0 ? null : Database.Table("product").Rows.Find(id);
oldPhoto = Value(row, "photo_path"); photo.Source = LoadPhoto(Database.Photo(oldPhoto));
article.Text = Value(row, "article");
name.Text = Value(row, "name");
Fill(category, Database.Choices("category", "category_id", "category_name"), row, "category_id");
description.Text = Value(row, "description");
Fill(manufacturer, Database.Choices("manufacturer", "manufacturer_id", "manufacturer_name"), row, "manufacturer_id");
Fill(supplier, Database.Choices("supplier", "supplier_id", "supplier_name"), row, "supplier_id");
Fill(unit, Database.Choices("unit", "unit_id", "unit_name"), row, "unit_id");
price.Text = row == null ? "0" : Value(row, "price");
stock.Text = row == null ? "0" : Value(row, "stock_qty");
discount.Text = row == null ? "0" : Value(row, "discount");
}
string Value(DataRow row,string column) { return row == null ? "" : row[column].ToString(); }
 void Fill(ComboBox box, DataTable table, DataRow row, string column) { box.ItemsSource=table.DefaultView; box.SelectedValuePath=table.Columns[0].ColumnName; box.DisplayMemberPath=table.Columns[1].ColumnName; box.SelectedIndex=0; if(row!=null) box.SelectedValue=row[column]; }
 void Back_Click(object s,RoutedEventArgs e) { Close(); }
 void Save_Click(object s,RoutedEventArgs e) { try { SaveProduct(); Close(); } catch(Exception ex) { ProductsWindow.Error(ex); } }
        BitmapImage LoadPhoto(string path)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(path);
            image.EndInit();
            return image;
        }
        void ChoosePhoto()
        {
            var dialog = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dialog.ShowDialog() != true) return;
            photo.Source = LoadPhoto(dialog.FileName);
            selectedPhoto = dialog.FileName;
        }
        void SaveProduct()
        {
            decimal cost, sale;
            int quantity;
            if (string.IsNullOrWhiteSpace(article.Text) || string.IsNullOrWhiteSpace(name.Text) || !decimal.TryParse(price.Text, out cost) || cost < 0 || !int.TryParse(stock.Text, out quantity) || quantity < 0 || !decimal.TryParse(discount.Text, out sale) || sale < 0 || sale > 100)
                throw new Exception("Заполните артикул и название. Цена и остаток должны быть неотрицательными, скидка — от 0 до 100.");
            string filename = oldPhoto;
            if (selectedPhoto != "")
            {
                filename = Guid.NewGuid().ToString("N") + ".jpg";
                var source = LoadPhoto(selectedPhoto);
                double scale = Math.Min(1, Math.Min(300.0 / source.PixelWidth, 200.0 / source.PixelHeight));
                var resized = new TransformedBitmap(source, new System.Windows.Media.ScaleTransform(scale, scale));
                var encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(resized));
                using (var stream = File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", filename))) encoder.Save(stream);
            }
            try
            {
                Database.SaveProduct(id, article.Text.Trim(), name.Text.Trim(), category.SelectedValue, description.Text, manufacturer.SelectedValue, supplier.SelectedValue, unit.SelectedValue, cost, quantity, sale, filename);
            }
            catch
            {
                if (selectedPhoto != "") File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", filename));
                throw;
            }
            if (selectedPhoto != "" && oldPhoto != "" && oldPhoto != "picture.png" && !Database.PhotoUsed(oldPhoto))
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Path.GetFileName(oldPhoto));
                if (File.Exists(path)) File.Delete(path);
            }
        }
void Photo_Click(object s,RoutedEventArgs e) { try { ChoosePhoto(); } catch(Exception ex) { ProductsWindow.Error(ex); } }
}}