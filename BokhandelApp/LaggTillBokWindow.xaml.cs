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

        private Bocker? _valdBok;

        public LaggTillBokWindow(Bocker bok) : this()
        {
            _valdBok = bok;

            Title = "Redigera bok";
            RubrikTextBlock.Text = "Redigera bok";

            IsbnTextBox.Text = bok.Isbn13;
            IsbnTextBox.IsReadOnly = true;

            TitelTextBox.Text = bok.Titel;
            SprakTextBox.Text = bok.Sprak;
            PrisTextBox.Text = bok.Pris.ToString();
            GenreTextBox.Text = bok.Genre ?? "";

            UtgivningsdatumPicker.SelectedDate =
                bok.Utgivningsdatum?.ToDateTime(TimeOnly.MinValue);

            SparaButton.Content = "Spara ändringar";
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
                if (_valdBok != null)
                {
                    ForlagComboBox.SelectedValue = _valdBok.ForlagId;
                }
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

                Bocker bok;

                if (_valdBok == null)
                {
                    // Lägg till ny bok
                    bool finnsRedan = await context.Bockers
                        .AnyAsync(b => b.Isbn13 == isbn);

                    if (finnsRedan)
                    {
                        MessageBox.Show("Detta ISBN finns redan.");
                        return;
                    }

                    bok = new Bocker
                    {
                        Isbn13 = isbn
                    };

                    context.Bockers.Add(bok);
                }
                else
                {
                    // Redigera befintlig bok
                    var befintligBok = await context.Bockers
                        .FirstOrDefaultAsync(
                            b => b.Isbn13 == _valdBok.Isbn13);

                    if (befintligBok == null)
                    {
                        MessageBox.Show("Boken finns inte längre.");
                        return;
                    }

                    bok = befintligBok;
                }

                bok.Titel = TitelTextBox.Text.Trim();
                bok.Sprak = SprakTextBox.Text.Trim();
                bok.Pris = pris;

                bok.Utgivningsdatum =
                    UtgivningsdatumPicker.SelectedDate.HasValue
                    ? DateOnly.FromDateTime(
                        UtgivningsdatumPicker.SelectedDate.Value)
                    : null;

                bok.Genre = string.IsNullOrWhiteSpace(GenreTextBox.Text)
                    ? null
                    : GenreTextBox.Text.Trim();

                bok.ForlagId = ForlagComboBox.SelectedValue is int id
                    ? id
                    : null;

                await context.SaveChangesAsync();

                MessageBox.Show(_valdBok == null
                    ? "Boken har sparats!"
                    : "Boken har uppdaterats!");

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
