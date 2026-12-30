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


        private void RedigeraBok_Click(
     object sender, RoutedEventArgs e)
        {
            if (BockerDataGrid.SelectedItem is not Models.Bocker valdBok)
            {
                MessageBox.Show("Markera en bok i tabellen först.");
                return;
            }

            var fonster = new LaggTillBokWindow(valdBok);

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

        private async void TaBortBok_Click(
    object sender, RoutedEventArgs e)
        {
            if (BockerDataGrid.SelectedItem is not Models.Bocker valdBok)
            {
                MessageBox.Show("Markera en bok i tabellen först.");
                return;
            }

            var svar = MessageBox.Show(
                $"Vill du verkligen ta bort '{valdBok.Titel}'?",
                "Bekräfta radering",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (svar != MessageBoxResult.Yes)
                return;

            var knapp = (System.Windows.Controls.Button)sender;
            knapp.IsEnabled = false;

            try
            {
                await using var context = DatabaseHelper.CreateContext();

                var bok = await context.Bockers
                    .Include(b => b.LagerSaldos)
                    .Include(b => b.OrderDetaljers)
                    .FirstOrDefaultAsync(b => b.Isbn13 == valdBok.Isbn13);

                if (bok == null)
                {
                    MessageBox.Show("Boken finns inte längre.");
                    return;
                }

                if (bok.LagerSaldos.Count > 0 ||
                    bok.OrderDetaljers.Count > 0)
                {
                    MessageBox.Show(
                        "Boken kan inte tas bort eftersom den är kopplad till lager eller beställningar.");
                    return;
                }

                context.Bockers.Remove(bok);
                await context.SaveChangesAsync();

                BockerDataGrid.ItemsSource =
                    await context.Bockers.ToListAsync();

                MessageBox.Show("Boken har tagits bort!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunde inte ta bort boken: " + ex.Message);
            }
            finally
            {
                knapp.IsEnabled = true;
            }
        }
    }
}