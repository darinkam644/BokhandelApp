using System;
using System.Windows;
using BokhandelApp.Data;
using Microsoft.EntityFrameworkCore;

namespace BokhandelApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LaggTillBok_Click(
            object sender, RoutedEventArgs e)
        {
            var fonster = new LaggTillBokWindow();

            fonster.Owner = this;

            fonster.ShowDialog();
        }

        private async void HamtaBocker_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                await using var context = DatabaseHelper.CreateContext();

                var bocker = await context.Bockers.ToListAsync();

                BockerDataGrid.ItemsSource = bocker;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}