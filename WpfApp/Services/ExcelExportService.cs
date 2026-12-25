using ClosedXML.Excel;
using WpfApp.Interfaces;
using WpfApp.Screens.Admin.Models;

namespace WpfApp.Services
{
    public class ExcelExportService : IExcelExportService
    {
        // DocumentList用ヘッダー
        private const string HeaderFileName = "ファイル名";
        private const string HeaderLastWriteTime = "更新日時";
        private const string HeaderCategoryName = "項目";
        private const string HeaderAramashiButtonLabel = "詳細項目";
        private const string HeaderWorkId = "事業ID";
        private const string HeaderWorkName = "事業名";
        private const string HeaderWorkButtonLabel = "事業全般項目";
        private const string HeaderLandownerId = "地権者ID";
        private const string HeaderLandownerName = "地権者名";
        private const string HeaderLandownerButtonLabel = "地権者個別項目";

        public void ExportDocumentList(string path, Dictionary<int, List<FileItemData>> fileItemsDictionary)
        {
            using var workbook = new XLWorkbook();

            // 補償のあらまし
            if (fileItemsDictionary.TryGetValue(1, out var aramashiFiles))
            {
                // シートを作成する
                var sheetName = aramashiFiles[0].ScreenName;
                var worksheet = workbook.Worksheets.Add(sheetName);

                // セルを追加する
                int rowIndex = 1;
                // タイトル
                worksheet.Cell(rowIndex, 1).Value = sheetName;
                rowIndex++;
                // ヘッダー行
                worksheet.Cell(rowIndex, 1).Value = HeaderFileName;
                worksheet.Cell(rowIndex, 2).Value = HeaderLastWriteTime;
                worksheet.Cell(rowIndex, 3).Value = HeaderCategoryName;
                worksheet.Cell(rowIndex, 4).Value = HeaderAramashiButtonLabel;
                rowIndex++;
                // データ行
                foreach (var file in aramashiFiles)
                {
                    worksheet.Cell(rowIndex, 1).Value = file.FileName;
                    worksheet.Cell(rowIndex, 2).Value = file.LastWriteTime.ToString("yyyy/MM/dd HH:mm");
                    worksheet.Cell(rowIndex, 3).Value = file.CategoryName;
                    worksheet.Cell(rowIndex, 4).Value = file.AramashiButtonLabel;
                    rowIndex++;
                }
                // 列の幅を設定する
                worksheet.Column(1).Width = 30;
                worksheet.Column(2).Width = 20;
                worksheet.Column(3).Width = 20;
                worksheet.Column(4).Width = 20;
                // スタイルを設定する
                SetWorksheetStyle(worksheet);
            }

            // 各種資料（事業全般資料）
            if (fileItemsDictionary.TryGetValue(2, out var documentWorkFiles))
            {
                // シートを作成する
                var sheetName = $"{documentWorkFiles[0].ScreenName}（{documentWorkFiles[0].CategoryName}）";
                var worksheet = workbook.Worksheets.Add(sheetName);
                // セルを追加する
                AddWorkFilesData(worksheet, documentWorkFiles, sheetName);
                // スタイルを設定する
                SetWorksheetStyle(worksheet);
            }

            // 各種資料（地権者個別資料）
            if (fileItemsDictionary.TryGetValue(3, out var documentLandownerFiles))
            {
                // シートを作成する
                var sheetName = $"{documentLandownerFiles[0].ScreenName}（{documentLandownerFiles[0].CategoryName}）";
                var worksheet = workbook.Worksheets.Add(sheetName);
                // セルを追加する
                AddLandownerFilesData(worksheet, documentLandownerFiles, sheetName);
                // スタイルを設定する
                SetWorksheetStyle(worksheet);
            }

            // 管理資料（事業全般管理資料）
            if (fileItemsDictionary.TryGetValue(4, out var adminDocumentWorkFiles))
            {
                // シートを作成する
                var sheetName = $"{adminDocumentWorkFiles[0].ScreenName}（{adminDocumentWorkFiles[0].CategoryName}）";
                var worksheet = workbook.Worksheets.Add(sheetName);
                // セルを追加する
                AddWorkFilesData(worksheet, adminDocumentWorkFiles, sheetName);
                // スタイルを設定する
                SetWorksheetStyle(worksheet);
            }

            // 管理資料（地権者個別管理資料）
            if (fileItemsDictionary.TryGetValue(5, out var adminDocumentLandownerFiles))
            {
                // シートを作成する
                var sheetName = $"{adminDocumentLandownerFiles[0].ScreenName}（{adminDocumentLandownerFiles[0].CategoryName}）";
                var worksheet = workbook.Worksheets.Add(sheetName);
                // セルを追加する
                AddLandownerFilesData(worksheet, adminDocumentLandownerFiles, sheetName);
                // スタイルを設定する
                SetWorksheetStyle(worksheet);
            }

            // ファイルを保存する
            workbook.SaveAs(path);
        }

        private void AddWorkFilesData(IXLWorksheet worksheet, List<FileItemData> files, string sheetName)
        {
            int rowIndex = 1;
            // タイトル
            worksheet.Cell(rowIndex, 1).Value = sheetName;
            rowIndex++;
            // ヘッダー行
            worksheet.Cell(rowIndex, 1).Value = HeaderFileName;
            worksheet.Cell(rowIndex, 2).Value = HeaderLastWriteTime;
            worksheet.Cell(rowIndex, 3).Value = HeaderWorkId;
            worksheet.Cell(rowIndex, 4).Value = HeaderWorkName;
            worksheet.Cell(rowIndex, 5).Value = HeaderWorkButtonLabel;
            rowIndex++;
            // データ行
            foreach (var file in files)
            {
                worksheet.Cell(rowIndex, 1).Value = file.FileName;
                worksheet.Cell(rowIndex, 2).Value = file.LastWriteTime.ToString("yyyy/MM/dd HH:mm");
                worksheet.Cell(rowIndex, 3).Value = file.FormattedWorkId;
                worksheet.Cell(rowIndex, 4).Value = file.WorkName;
                worksheet.Cell(rowIndex, 5).Value = file.WorkButtonLabel;
                rowIndex++;
            }
            // 列の幅を設定する
            worksheet.Column(1).Width = 30;
            worksheet.Column(2).Width = 20;
            worksheet.Column(3).Width = 10;
            worksheet.Column(4).Width = 20;
            worksheet.Column(5).Width = 20;
        }

        private void AddLandownerFilesData(IXLWorksheet worksheet, List<FileItemData> files, string sheetName)
        {
            int rowIndex = 1;
            // タイトル
            worksheet.Cell(rowIndex, 1).Value = sheetName;
            rowIndex++;
            // ヘッダー行
            worksheet.Cell(rowIndex, 1).Value = HeaderFileName;
            worksheet.Cell(rowIndex, 2).Value = HeaderLastWriteTime;
            worksheet.Cell(rowIndex, 3).Value = HeaderWorkId;
            worksheet.Cell(rowIndex, 4).Value = HeaderWorkName;
            worksheet.Cell(rowIndex, 5).Value = HeaderLandownerId;
            worksheet.Cell(rowIndex, 6).Value = HeaderLandownerName;
            worksheet.Cell(rowIndex, 7).Value = HeaderLandownerButtonLabel;
            rowIndex++;
            // データ行
            foreach (var file in files)
            {
                worksheet.Cell(rowIndex, 1).Value = file.FileName;
                worksheet.Cell(rowIndex, 2).Value = file.LastWriteTime.ToString("yyyy/MM/dd HH:mm");
                worksheet.Cell(rowIndex, 3).Value = file.FormattedWorkId;
                worksheet.Cell(rowIndex, 4).Value = file.WorkName;
                worksheet.Cell(rowIndex, 5).Value = file.FormattedLandownerId;
                worksheet.Cell(rowIndex, 6).Value = file.LandownerName;
                worksheet.Cell(rowIndex, 7).Value = file.LandownerButtonLabel;
                rowIndex++;
            }
            // 列の幅を設定する
            worksheet.Column(1).Width = 30;
            worksheet.Column(2).Width = 20;
            worksheet.Column(3).Width = 10;
            worksheet.Column(4).Width = 20;
            worksheet.Column(5).Width = 10;
            worksheet.Column(6).Width = 20;
            worksheet.Column(7).Width = 20;
        }

        private void SetWorksheetStyle(IXLWorksheet worksheet)
        {
            var usedRange = worksheet.RangeUsed();
            if (usedRange == null) { return; }

            // フォントを指定する
            worksheet.Style.Font.FontName = "ＭＳ Ｐゴシック";
            worksheet.Style.Font.FontSize = 11;
            // テーブルに罫線を追加する
            if (usedRange.LastRow().RowNumber() >=  2)
            {
                var lastRow = usedRange.LastRow().RowNumber();
                var lastCol = usedRange.LastColumn().ColumnNumber();
                var tableRow = worksheet.Range(2,1,lastRow, lastCol);
                tableRow.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                tableRow.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }
            // ヘッダー行に背景色を設定する
            var headerRange = usedRange.Row(2);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightSkyBlue;
        }
    }
}
