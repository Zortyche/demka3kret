using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace ShoeShopva
{
public partial class OrdersWindow : Window {
 readonly bool admin;
public OrdersWindow(string user, bool admin) { InitializeComponent(); this.admin=admin; fio.Text=user;
 addButton.Visibility=editButton.Visibility=deleteButton.Visibility=admin ? Visibility.Visible : Visibility.Collapsed;
Refresh(); }
 void Back_Click(object s,RoutedEventArgs e){Close();}
 void Add_Click(object s,RoutedEventArgs e){try{if(admin) Edit(0);}catch(Exception ex){ProductsWindow.Error(ex);}}
 void Edit_Click(object s,RoutedEventArgs e){try{if(admin && Id()>0) Edit(Id());}catch(Exception ex){ProductsWindow.Error(ex);}}
 void List_DoubleClick(object s,System.Windows.Input.MouseButtonEventArgs e){Edit_Click(s,e);}
 void Delete_Click(object s,RoutedEventArgs e){try{if(admin) Delete();}catch(Exception ex){ProductsWindow.Error(ex);}}
        int Id() { return list.SelectedItem is RowItem item ? item.Id : 0; }
        void Edit(int id)
        {
            new OrderEditWindow(id) { Owner = this }.ShowDialog();
            Refresh();
        }
        void Delete()
        {
            if (Id() == 0) return;
            if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            Database.DeleteOrder(Id());
            Refresh();
        }
public class RowItem { public int Id {get;set;} public string Info {get;set;} }
 void Refresh(){list.Items.Clear(); foreach(DataRow row in Database.Orders().Rows) list.Items.Add(new RowItem { Id=(int)row["order_id"], Info="Заказ № " + row["order_id"] + "\nАртикулы: " + row["articles"] + "\nСтатус: " + row["status_name"] + "\nПункт выдачи: " + row["address"] + "\nДата заказа: " + ((DateTime)row["order_date"]).ToShortDateString() + "   Дата выдачи: " + ((DateTime)row["delivery_date"]).ToShortDateString() + "   Код: " + row["pickup_code"] }); }}}