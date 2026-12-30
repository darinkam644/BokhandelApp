using System;
using System.Linq;
using System.Windows;
using BokhandelApp.Data;
using BokhandelApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BokhandelApp
{
    public partial class LaggTillBokWindow : Window
    {
        public LaggTillBokWindow()
        {
            InitializeComponent();

            Loaded += LaggTillBokWindow_Loaded;
            SparaButton.Click += SparaButton_Click;
        }

        private async void LaggTillBokWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                await using var context = DatabaseHelper.CreateContext();

                var forlag = await context.Set<Forlag>()
                    .AsNoTracking()
                    .OrderBy(f => f.Namn)
                    .ToListAsync();

                ForlagComboBox.ItemsSource = forlag;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunde inte hämta förlag: " + ex.Message);
            }
        }

        private async void SparaButton_Click(
            object sender, RoutedEventArgs e)
        {
            string isbn = IsbnTextBox.Text.Trim();

            if (isbn.Length != 13 ||
                !isbn.All(c => c >= '0' && c <= '9'))
            {
                MessageBox.Show("ISBN måste innehålla 13 siffror.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitelTextBox.Text) ||
                string.IsNullOrWhiteSpace(SprakTextBox.Text))
            {
                MessageBox.Show("Fyll i titel och språk.");
                return;
            }

            if (!decimal.TryParse(PrisTextBox.Text, out decimal pris)
                || pris < 0)
            {
                MessageBox.Show("Ange ett giltigt pris.");
                return;
            }

            SparaButton.IsEnabled = false;

            try
            {
                await using var context = DatabaseHelper.CreateContext();

                bool finnsRedan = await context.Bockers
                    .AnyAsync(b => b.Isbn13 == isbn);

                if (finnsRedan)
                {
                    MessageBox.Show("Detta ISBN finns redan.");
                    return;
                }

                var bok = new Bocker
                {
                    Isbn13 = isbn,
                    Titel = TitelTextBox.Text.Trim(),
                    Sprak = SprakTextBox.Text.Trim(),
                    Pris = pris,

                    Utgivningsdatum =
                        UtgivningsdatumPicker.SelectedDate.HasValue
                        ? DateOnly.FromDateTime(
                            UtgivningsdatumPicker.SelectedDate.Value)
                        : null,

                    Genre = string.IsNullOrWhiteSpace(GenreTextBox.Text)
                        ? null
                        : GenreTextBox.Text.Trim(),

                    ForlagId = ForlagComboBox.SelectedValue is int id
                        ? id
                        : null
                };

                context.Bockers.Add(bok);

                await context.SaveChangesAsync();

                MessageBox.Show("Boken har sparats!");

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunde inte spara boken: " + ex.Message);
            }
            finally
            {
                SparaButton.IsEnabled = true;
            }
        }
    }
}