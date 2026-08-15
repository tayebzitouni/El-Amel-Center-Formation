using Application.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace El_Amel_Center_Formation.Helpers;

internal static class IdentificationCardPdfGenerator
{
    private const string CenterName = "Disney Kids Crèche";

    public static void GenerateStudentCard(StudentGetDto student, string outputPath, byte[] logoBytes)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        GenerateCard(
            outputPath,
            logoBytes,
            "Carte Enfant",
            student.FullName,
            student.PhotoPath,
            student.BarcodePath,
            student.UId,
            new[]
            {
                ("Téléphone", student.Phone),
                ("Adresse", student.Address),
                ("Date naissance", student.BirthDate?.ToString("dd/MM/yyyy") ?? "—"),
                ("Numéro", student.UId)
            },
            string.IsNullOrWhiteSpace(student.Zomra) ? null : $"Rhésus : {student.Zomra.Trim()}");
    }

    public static void GenerateEmployeeCard(TeacherGetDto employee, string outputPath, byte[] logoBytes)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        GenerateCard(
            outputPath,
            logoBytes,
            "Carte d'identification Employé",
            employee.FullName,
            employee.PhotoPath,
            employee.BarcodePath,
            employee.Uid,
            new[]
            {
                ("Numéro", employee.Uid),
                ("Type", employee.type),
                ("Téléphone", employee.Phone),
                ("Adresse", employee.address)
            });
    }

    private static void GenerateCard(
        string outputPath,
        byte[] logoBytes,
        string cardTitle,
        string fullName,
        string? photoPath,
        string? barcodePath,
        string identifier,
        IEnumerable<(string Label, string? Value)> details,
        string? badge = null)
    {
        var photoBytes = ReadImage(photoPath);
        var barcodeBytes = ReadImage(barcodePath);

        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(85.6f, 54f, Unit.Millimetre);
                page.Margin(3, Unit.Millimetre);
                page.Background(Colors.White);
                page.DefaultTextStyle(style => style.FontSize(7).FontColor(Colors.Grey.Darken4));

                page.Content().Border(1).BorderColor(Colors.Blue.Darken2).Column(column =>
                {
                    column.Item().Background(Colors.Blue.Darken3).Padding(3).Row(header =>
                    {
                        header.ConstantItem(24).Height(18).Image(logoBytes, ImageScaling.FitArea);
                        header.RelativeItem().PaddingLeft(4).Column(text =>
                        {
                            text.Item().Text(CenterName).FontSize(11).Bold().FontColor(Colors.White);
                            text.Item().Text(cardTitle).FontSize(7).FontColor(Colors.Grey.Lighten3);
                        });
                    });

                    column.Item().Padding(4).Row(body =>
                    {
                        body.ConstantItem(55).Column(photo =>
                        {
                            if (photoBytes is not null)
                                photo.Item().Height(63).Border(1).BorderColor(Colors.Grey.Medium).Image(photoBytes, ImageScaling.FitArea);
                            else
                                photo.Item().Height(63).Border(1).BorderColor(Colors.Grey.Medium).AlignCenter().AlignMiddle().Text("Photo\n(N/A)").FontSize(7);
                        });

                        body.RelativeItem().PaddingLeft(5).Column(info =>
                        {
                            info.Item().Text(fullName?.ToUpperInvariant() ?? "—").FontSize(10).Bold().FontColor(Colors.Black);

                            foreach (var (label, value) in details)
                            {
                                info.Item().PaddingTop(1).Text(text =>
                                {
                                    text.Span($"{label} : ").SemiBold();
                                    text.Span(string.IsNullOrWhiteSpace(value) ? "—" : value);
                                });
                            }

                            if (barcodeBytes is not null)
                                info.Item().PaddingTop(3).Height(24).Image(barcodeBytes, ImageScaling.FitArea);

                            info.Item().AlignCenter().Text(identifier ?? string.Empty).FontSize(5);
                        });

                        if (!string.IsNullOrWhiteSpace(badge))
                        {
                            body.ConstantItem(62).PaddingLeft(3).AlignMiddle().Text(badge)
                                .FontSize(9).Bold().FontColor(Colors.Red.Darken2);
                        }
                    });
                });
            });
        }).GeneratePdf(outputPath);
    }

    private static byte[]? ReadImage(string? path)
    {
        return !string.IsNullOrWhiteSpace(path) && File.Exists(path)
            ? File.ReadAllBytes(path)
            : null;
    }
}
