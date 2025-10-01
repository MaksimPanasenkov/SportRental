using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SportRental.Models;

namespace SportRental.Services
{
    public class ReceiptGenerator
    {
        public byte[] Generate(Rental rental)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(14));

                    page.Header()
                        .Text("Чек аренды")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium)
                        .AlignCenter();

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        col.Item().Text($"Имя клиента: {rental.User.FirstName} {rental.User.LastName}");
                        col.Item().Text($"Телефон: {rental.User.PhoneNumber}");
                        col.Item().Text($"Инвентарь: {rental.Equipment.Name}");
                        col.Item().Text($"Начало аренды: {rental.StartDate:dd.MM.yyyy HH:mm}");
                        col.Item().Text($"Окончание аренды: {rental.EndDate:dd.MM.yyyy HH:mm}");
                        col.Item().Text($"Сумма: {rental.TotalPrice} ₽").Bold();
                        col.Item().Text($"Статус: {(rental.isPaid ? "Оплачено" : "Ожидает оплаты")}");
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(txt =>
                        {
                            txt.Span("Спасибо за использование нашего сервиса!");
                        });
                });
            }).GeneratePdf();
        }
    }
}
