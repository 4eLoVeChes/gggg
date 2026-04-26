using Avalonia.Controls;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace DbDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void OnListHuman(object? sender, Avalonia.Interactivity.RoutedEventArgs e) 
        {
            var user = GetUsers();
            int result = user.Count;

            UsersList.ItemsSource = user;
        }
        private void OnCreateLifeForeverMaybe(object? sender, Avalonia.Interactivity.RoutedEventArgs e) 
        {

            using var connetion = new SqliteConnection("Data Source=app.db");
            connetion.Open();

            var command = connetion.CreateCommand();
            command.CommandText = "SELECT Name, Email FROM Users";
     
            command.ExecuteNonQuery();
        }
        private void OnClearAllAlive(object? sender, Avalonia.Interactivity.RoutedEventArgs e) 
        {
            var user = GetUsers();
            UsersList.ItemsSource = null;
        }
        private void OnLoadClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var user = GetUsers();
            UsersList.ItemsSource = user;
        }

        private List<string> GetUsers()
        {
            var res =new List<string>();

            using var connetion = new SqliteConnection("Data Source=app.db");
            connetion.Open();

            var command = connetion.CreateCommand();
            command.CommandText = "SELECT Name, Email FROM Users";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var name = reader.GetString(0);
                var email = reader.GetString(1);
                res.Add($"{name} {email}");
            }
            return res;
        }
    }
}