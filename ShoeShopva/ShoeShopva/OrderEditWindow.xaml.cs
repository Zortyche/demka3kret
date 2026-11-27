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
    public partial class OrderEditWindow : Window
    {
 readonly int id;
 public OrderEditWindow(int id) { InitializeComponent(); this.id=id; Title=(id==0 ? "Добавление " : "Редактирование ")+"заказа"; DataRow row=id==0 ? null : Database.Table("order").Rows.Find(id);
Fill(customer, Database.Choices("app_user", "user_id", ""), row, "user_id");
Fill(status, Database.Choices("order_status", "status_id", "status_name"), row, "status_id");
Fill(point, Database.Choices("pickup_point", "point_id", ""), row, "point_id");
orderDate.SelectedDate = row == null ? DateTime.Today : (DateTime)row["order_date"];
deliveryDate.SelectedDate = row == null ? DateTime.Today : (DateTime)row["delivery_date"];
code.Text = Value(row, "pickup_code");
items.Text = id == 0 ? "" : Database.Items(id, ":");
}
string Value(DataRow row,string column) { return row == null ? "" : row[column].ToString(); }
 void Fill(ComboBox box, DataTable table, DataRow row, string column) { box.ItemsSource=table.DefaultView; box.SelectedValuePath=table.Columns[0].ColumnName; box.DisplayMemberPath=table.Columns[1].ColumnName; box.SelectedIndex=0; if(row!=null) box.SelectedValue=row[column]; }
 void Back_Click(object s,RoutedEventArgs e) { Close(); }
 void Save_Click(object s,RoutedEventArgs e) { try { SaveOrder(); Close(); } catch(Exception ex) { ProductsWindow.Error(ex); } }
        void SaveOrder()
        {
            if (!orderDate.SelectedDate.HasValue || !deliveryDate.SelectedDate.HasValue || deliveryDate.SelectedDate < orderDate.SelectedDate || string.IsNullOrWhiteSpace(code.Text) || code.Text.Length > 10 || string.IsNullOrWhiteSpace(items.Text))
                throw new Exception("Укажите даты, код получения до 10 символов и товары. Дата выдачи не может быть раньше даты заказа.");
            Database.SaveOrder(id, customer.SelectedValue, point.SelectedValue, orderDate.SelectedDate.Value, deliveryDate.SelectedDate.Value, code.Text.Trim(), status.SelectedValue, items.Text);
        }
}}