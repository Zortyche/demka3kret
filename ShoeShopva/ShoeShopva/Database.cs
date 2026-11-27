using System;
using System.Data;
using System.IO;
using System.Linq;
namespace ShoeShopva
{
    public static partial class Database
    {
        static readonly DataSet Store = new DataSet("Shop");
        static readonly string FileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShopData.xml");
        static Database()
        {
            Seed();
            if (File.Exists(FileName)) { Store.EnforceConstraints = false; Store.Clear(); Store.ReadXml(FileName); Store.EnforceConstraints = true; }
        }
        public static DataTable Table(string name) { return Store.Tables[name]; }
        public static void Save() { Store.WriteXml(FileName); }
        static string Lookup(string table, object id, string column) { return Table(table).Rows.Find(id)[column].ToString(); }
        static string Fio(DataRow r) { return r["last_name"] + " " + r["first_name"] + " " + r["middle_name"]; }
        static string Address(DataRow r) { return r["postal_code"] + ", " + r["city"] + ", " + r["street"] + ", " + r["house"]; }
        public static DataTable Login(string login, string password)
        {
            var t = new DataTable(); t.Columns.Add("fio"); t.Columns.Add("role_name");
            foreach (DataRow r in Table("app_user").Rows)
                if (r["login"].ToString() == login && r["password_hash"].ToString() == password && (bool)r["is_active"]) t.Rows.Add(Fio(r), Lookup("role", r["role_id"], "role_name"));
            return t;
        }
        public static DataTable Choices(string table, string id, string label)
        {
            var t = new DataTable(); t.Columns.Add(id, typeof(int)); t.Columns.Add("label");
            foreach (DataRow r in Table(table).Rows) t.Rows.Add(r[id], table == "app_user" ? Fio(r) : table == "pickup_point" ? Address(r) : r[label].ToString());
            t.DefaultView.Sort = "label"; return t.DefaultView.ToTable();
        }
        public static DataTable Products(string search, string filter, string sort)
        {
            var t = Table("product").Clone();
            foreach (string n in new[] { "unit", "category", "supplier", "manufacturer" }) t.Columns.Add(n + "_name");
            foreach (DataRow r in Table("product").Rows)
            {
                var a = t.NewRow(); a.ItemArray = r.ItemArray;
                foreach (string n in new[] { "unit", "category", "supplier", "manufacturer" }) a[n + "_name"] = Lookup(n, r[n + "_id"], n + "_name");
                string text = string.Join(" ", a.ItemArray);
                if ((filter == "" || filter == a["manufacturer_name"].ToString()) && search.Split(new[] {' '}, StringSplitOptions.RemoveEmptyEntries).All(w => text.IndexOf(w, StringComparison.CurrentCultureIgnoreCase) >= 0)) t.Rows.Add(a);
            }
            t.DefaultView.Sort = sort; return t.DefaultView.ToTable();
        }
        public static bool Used(int id) { return Table("order_item").AsEnumerable().Any(r => (int)r["product_id"] == id); }
        public static bool PhotoUsed(string name) { return Table("product").AsEnumerable().Any(r => r["photo_path"].ToString() == name); }
        public static void DeleteProduct(int id) { if (Used(id)) throw new Exception("Товар присутствует в заказе"); Table("product").Rows.Remove(Table("product").Rows.Find(id)); Save(); }
        static int Next(DataTable t) { return t.AsEnumerable().Select(r => (int)r[0]).DefaultIfEmpty(0).Max() + 1; }
        public static void SaveProduct(int id, string article, string name, object category, string description, object manufacturer, object supplier, object unit, decimal price, int stock, decimal discount, string photo)
        {
            var t = Table("product");
            if (t.AsEnumerable().Any(r => (int)r[0] != id && r["article"].ToString() == article)) throw new Exception("Артикул уже существует");
            object[] values = { id == 0 ? Next(t) : id, article, name, unit, price, supplier, manufacturer, category, discount, stock, description, photo };
            if (id == 0) t.Rows.Add(values); else t.Rows.Find(id).ItemArray = values; Save();
        }
        public static string Items(int id, string separator)
        {
            return string.Join(", ", Table("order_item").AsEnumerable().Where(r => (int)r["order_id"] == id).Select(r => Lookup("product", r["product_id"], "article") + separator + r["quantity"]));
        }
        public static DataTable Orders()
        {
            var t = Table("order").Copy(); t.Columns.Add("status_name"); t.Columns.Add("address"); t.Columns.Add("articles");
            foreach (DataRow r in t.Rows) { r["status_name"] = Lookup("order_status", r["status_id"], "status_name"); r["address"] = Address(Table("pickup_point").Rows.Find(r["point_id"])); r["articles"] = Items((int)r[0], " × "); }
            return t;
        }
        static void RemoveItems(int id) { foreach (var r in Table("order_item").AsEnumerable().Where(r => (int)r[0] == id).ToArray()) Table("order_item").Rows.Remove(r); }
        public static void DeleteOrder(int id) { RemoveItems(id); Table("order").Rows.Remove(Table("order").Rows.Find(id)); Save(); }
        public static void SaveOrder(int id, object user, object point, DateTime date, DateTime delivery, string code, object status, string items)
        {
            var parts = Table("order_item").Clone(); var t = Table("order"); int key = id == 0 ? Next(t) : id;
            foreach (string entry in items.Split(','))
            {
                var pair = entry.Split(':'); int qty;
                if (pair.Length != 2 || !int.TryParse(pair[1], out qty) || qty <= 0) throw new Exception("Введите артикул:количество");
                var product = Table("product").AsEnumerable().FirstOrDefault(r => r["article"].ToString() == pair[0].Trim());
                if (product == null) throw new Exception("Не найден артикул: " + pair[0]);
                parts.Rows.Add(key, product[0], qty);
            }
            object[] values = { key, user, point, date, delivery, code, status };
            if (id == 0) t.Rows.Add(values); else t.Rows.Find(id).ItemArray = values;
            RemoveItems(key); foreach (DataRow r in parts.Rows) Table("order_item").Rows.Add(r.ItemArray); Save();
        }
        public static string Photo(string name)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", Path.GetFileName(name ?? ""));
            return File.Exists(path) ? path : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png");
        }
    }
}
