using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Linq;

namespace ShoeShopva
{
public partial class ProductsWindow : Window {
 readonly bool admin;
readonly string user;
public ProductsWindow(string name, string role) { InitializeComponent(); user=name; admin=role=="Администратор"; bool manager=admin || role=="Менеджер"; fio.Text=name+" — "+role;
 addButton.Visibility=editButton.Visibility=deleteButton.Visibility=admin ? Visibility.Visible : Visibility.Collapsed;
search.Visibility=manufacturer.Visibility=sort.Visibility=ordersButton.Visibility=manager ? Visibility.Visible : Visibility.Collapsed;
                manufacturer.Items.Add("Все производители");
                foreach (DataRow row in Database.Choices("manufacturer", "manufacturer_id", "manufacturer_name").Rows)
                    manufacturer.Items.Add(row[1].ToString());
                manufacturer.SelectedIndex = 0;
                sort.ItemsSource = new[] { "Без сортировки", "Остаток ↑", "Остаток ↓", "Цена ↑", "Цена ↓", "Скидка ↑", "Скидка ↓" };
                sort.SelectedIndex = 0;
search.TextChanged+=(s,e)=>Refresh(); manufacturer.SelectionChanged+=(s,e)=>Refresh(); sort.SelectionChanged+=(s,e)=>Refresh();
Refresh(); }
 void Back_Click(object s,RoutedEventArgs e){Close();}
 void Add_Click(object s,RoutedEventArgs e){try{if(admin) Edit(0);}catch(Exception ex){ProductsWindow.Error(ex);}}
 void Edit_Click(object s,RoutedEventArgs e){try{if(admin && SelectedId()>0) Edit(SelectedId());}catch(Exception ex){ProductsWindow.Error(ex);}}
 void List_DoubleClick(object s,System.Windows.Input.MouseButtonEventArgs e){Edit_Click(s,e);}
 void Delete_Click(object s,RoutedEventArgs e){try{if(admin) Delete();}catch(Exception ex){ProductsWindow.Error(ex);}}
void Orders_Click(object s,RoutedEventArgs e){try{new OrdersWindow(user,admin){Owner=this}.ShowDialog();}catch(Exception ex){Error(ex);}}
        public static void Error(Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        int SelectedId() { return list.SelectedItem is RowItem item ? item.Id : 0; }
        void Edit(int id)
        {
            new ProductEditWindow(id) { Owner = this }.ShowDialog();
            Refresh();
        }
        void Delete()
        {
            int id = SelectedId();
            if (id == 0) return;
            if (Database.Used(id))
            {
                MessageBox.Show("Товар присутствует в заказе. Удаление запрещено.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            Database.DeleteProduct(id);
            Refresh();
        }
        static BitmapImage ReadPhoto(string path)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(path);
            image.EndInit();
            return image;
        }
public class RowItem { public int Id {get;set;} public string Heading {get;set;} public string Info {get;set;} public string Price {get;set;} public string NewPrice {get;set;} public string Stock {get;set;} public bool Discounted {get;set;} public Brush Background {get;set;} public BitmapImage Photo {get;set;} }
        void Refresh()
        {
            try
            {
                string[] ordering = { "product_id", "stock_qty ASC", "stock_qty DESC", "price ASC", "price DESC", "discount ASC", "discount DESC" };
                string filter = manufacturer.SelectedIndex > 0 ? manufacturer.SelectedItem.ToString() : "";
                var rows = Database.Products(search.Text.Trim(), filter, ordering[Math.Max(0, sort.SelectedIndex)]);
                list.Items.Clear();
                foreach (DataRow row in rows.Rows)
                {
                    decimal discount = Convert.ToDecimal(row["discount"]);
                    decimal price = Convert.ToDecimal(row["price"]);
                    int stock = Convert.ToInt32(row["stock_qty"]);
list.Items.Add(new RowItem { Id=(int)row["product_id"], Heading=row["category_name"]+" | "+row["name"], Info="Артикул: "+row["article"]+"\nОписание: "+row["description"]+"\nПроизводитель: "+row["manufacturer_name"]+"\nПоставщик: "+row["supplier_name"], Price="Цена: "+price.ToString("N2")+" ₽", NewPrice=discount>0 ? (price*(100-discount)/100).ToString("N2")+" ₽" : "", Discounted=discount>0, Stock="Ед. измерения: "+row["unit_name"]+" | Остаток: "+stock+" | Скидка: "+discount+"%", Photo=ReadPhoto(Database.Photo(row["photo_path"].ToString())), Background=stock==0 ? Brushes.LightBlue : discount>15 ? Brushes.PeachPuff : Brushes.White }); } } catch(Exception ex){Error(ex);} }}}