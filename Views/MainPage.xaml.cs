using FinansApp2.Model;
using FinansApp2.Services;

namespace FinansApp2.Views;

public partial class MainPage : ContentPage
{
    private readonly FinanceDatabase _database;
    private readonly IServiceProvider _serviceProvider;

    public MainPage(FinanceDatabase database, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _database = database;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Sayfa her göründüğünde (açıldığında veya geri dönüldüğünde) verileri yeniler.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        try
        {
            // 1. Veritabanından tüm işlemleri çek ve listeye bağla
            var transactions = await _database.GetTransactionsAsync();
            FinanceList.ItemsSource = transactions;

            // 2. Toplam bakiyeyi hesapla ve kartı güncelle
            double total = 0;
            foreach (var item in transactions)
            {
                if (item.IsIncome)
                    total += item.Amount;
                else
                    total -= item.Amount;
            }

            // Bakiyeyi yerel para birimi formatında (₺) göster
            BalanceLabel.Text = total.ToString("C2");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Hata", "Veriler yüklenirken bir sorun oluştu: " + ex.Message, "Tamam");
        }
    }

    /// <summary>
    /// Listeden bir öğe kaydırılıp "Sil"e basıldığında tetiklenir.
    /// </summary>
    private async void OnDelete(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;
        var item = swipeItem?.CommandParameter as Transaction;

        if (item == null) return;

        bool confirm = await Shell.Current.DisplayAlertAsync("Silme Onayı", $"'{item.Description}' işlemini silmek istediğinize emin misiniz?", "Evet", "Hayır");

        if (confirm)
        {
            await _database.DeleteAsync(item);
            await LoadData(); // Listeyi ve bakiyeyi tazele
        }
    }

    /// <summary>
    /// Listeden bir öğeye tıklandığında (Düzenleme için)
    /// Not: CollectionView SelectionChanged olayına veya bir butona bağlanabilir.
    /// </summary>
    private async
    /// <summary>
    /// Listeden bir öğeye tıklandığında (Düzenleme için)
    /// Not: CollectionView SelectionChanged olayına veya bir butona bağlanabilir.
    /// </summary>
    Task
OnEditTransaction(Transaction item)
    {
        var editPage = _serviceProvider.GetService<TransactionEditPage>();
        if (editPage != null)
        {
            editPage.SetTransaction(item);
            await Navigation.PushAsync(editPage);
        }
    }

    // XAML'deki SelectionChanged burayı tetikler
    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Seçilen öğeyi alıyoruz
        var current = e.CurrentSelection.FirstOrDefault() as Transaction;

        if (current != null)
        {
            // Senin yazdığın düzenleme metodunu çağırıyoruz
            await OnEditTransaction(current);
        }

        // Tıklama efektinden sonra seçimi temizliyoruz (Tekrar tıklanabilmesi için)
        ((CollectionView)sender).SelectedItem = null;
    }
}
