#region EXCEL CREATOR

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using Row = DocumentFormat.OpenXml.Spreadsheet.Row;

namespace NeedForSpeed.Admin.Classes;

public class ExcelCreator : IDisposable
{
    private string? _excellTitle { get; set; }
    public MemoryStream _mem { get; set; }

    private SpreadsheetDocument _document;
    private SheetData _sheetData;
    private Row _row;
    private Workbook _workbook;
    private WorksheetPart _worksheetPart;
    private UInt32Value _headerStyleId;
    private UInt32Value _grayHeaderStyleId;
    private int _cellNumber = 1;

    private int _currentRowIndex = 1;
    private int _maxColumnCount;
    private List<string> _headers = new();
    private uint _tableId = 1;

    public ExcelCreator()
    {
    }

    /// <summary>
    /// inizializza un nuovo documento
    /// </summary>
    public void Create(MemoryStream mem)
    {
        mem.Position = 0;
        _document = SpreadsheetDocument.Create(mem, SpreadsheetDocumentType.Workbook);

        _sheetData = new();
        _row = new();

        var workbookPart = _document.AddWorkbookPart();
        _workbook = workbookPart.Workbook = new Workbook
        {
            Sheets = new Sheets()
        };
    }

    // Metodo utilizzato in caso si voglia dare uno stile all'excel
    // In questo caso viene solo creato uno stile per gli header
    public void StyleExcel()
    {
        var stylesPart = _document.WorkbookPart.AddNewPart<WorkbookStylesPart>();

        // Creo un nuovo style
        stylesPart.Stylesheet = new Stylesheet();

        // Creazione della lista "Fonts"
        stylesPart.Stylesheet.Fonts = new Fonts();

        // Creo un font
        Font fontHeader = new Font();

        // Aggiungo il grassetto al font appena creato
        fontHeader.Append(new Bold());

        // TODO: da fare il testo bianco
        //Color white = new Color() { Rgb = "#FFFFFF" };
        //fontHeader.Append(white);

        // Aggiungo i font alla lista "Fonts" e imposto il Count a 2
        // l'id di un font è stabilito dalla sua posizione nell'array "Fonts"
        stylesPart.Stylesheet.Fonts.AppendChild(new Font());
        stylesPart.Stylesheet.Fonts.AppendChild(fontHeader); // Bold gets fontid = 1
        stylesPart.Stylesheet.Fonts.Count = 2;

        // Creazione della lista "Fills"
        stylesPart.Stylesheet.Fills = new Fills();

        // Creo un "PatternFill" impostando il colore dello sfondo da associare poi ad un "Fill"
        var formatGreen = new PatternFill() { PatternType = PatternValues.Solid };
        formatGreen.ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue() { Value = "008F39" } }; // green fill
        formatGreen.BackgroundColor = new BackgroundColor { Indexed = 64 };

        // Creo un nuovo PatternFill per lo stile grigio
        var formatGray = new PatternFill() { PatternType = PatternValues.Solid };
        formatGray.ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue() { Value = "D3D3D3" } }; // light gray fill
        formatGray.BackgroundColor = new BackgroundColor { Indexed = 64 };

        // Aggiungo alla lista "Fills" dei nuovi "Fill"
        // IMPORTANTE, richiesto da Excel
        stylesPart.Stylesheet.Fills.AppendChild(new Fill { PatternFill = new PatternFill { PatternType = PatternValues.None } });

        // IMPORTANTE, richiesto da Excel
        stylesPart.Stylesheet.Fills.AppendChild(new Fill { PatternFill = new PatternFill { PatternType = PatternValues.Gray125 } });

        // Creo un Fill con il "PatternFill" al quale ho impostato lo sfondo verde
        stylesPart.Stylesheet.Fills.AppendChild(new Fill { PatternFill = formatGreen });

        // Creo un Fill con il "PatternFill" al quale ho impostato lo sfondo grigio
        stylesPart.Stylesheet.Fills.AppendChild(new Fill { PatternFill = formatGray }); // Gray gets fillid = 3
        stylesPart.Stylesheet.Fills.Count = 4;

        // Creo una nuova lista di "Borders"
        stylesPart.Stylesheet.Borders = new Borders();

        // Creo solo il Bordo inferiore sottile
        BottomBorder bottomThin = new BottomBorder() { Style = BorderStyleValues.Thin };

        // Creo quindi un "Border" al quale vanno aggiunti i vari "BottomBorder ecc ecc"
        Border borderThin = new Border();
        borderThin.Append(bottomThin);

        // Aggiungo i "Border" alla lista "Borders"
        stylesPart.Stylesheet.Borders.AppendChild(new Border());
        stylesPart.Stylesheet.Borders.AppendChild(borderThin); // Id del bordo inferiore sottile = 1
        stylesPart.Stylesheet.Borders.Count = 2;

        // Creo la lista "CellStyleFormats"
        stylesPart.Stylesheet.CellStyleFormats = new CellStyleFormats();

        // Aggiungo un "CellFormat" vuoto, in quanto non voglio modificare nulla
        stylesPart.Stylesheet.CellStyleFormats.AppendChild(new CellFormat());

        // Imposto comunque il count a 1
        stylesPart.Stylesheet.CellStyleFormats.Count = 1;

        // Creo una lista di "CellFormats"
        stylesPart.Stylesheet.CellFormats = new CellFormats();
        // È obbligatorio avere uno "CellFormat" vuoto all'index 0
        stylesPart.Stylesheet.CellFormats.AppendChild(new CellFormat());

        // Aggiungo un "CellFormat" il quale contiene gli Id di tutti gli elementi creati in precedenza
        // Anche "CellFormat" avrà poi un Id che andrà associato alla cella al quale si vuole applicare lo stile
        stylesPart.Stylesheet.CellFormats.AppendChild(new CellFormat { FormatId = 0, FontId = 1, BorderId = 1, FillId = 2, ApplyFill = true }).AppendChild(new DocumentFormat.OpenXml.Spreadsheet.Alignment { Horizontal = DocumentFormat.OpenXml.Spreadsheet.HorizontalAlignmentValues.Center });

        // Aggiungo un nuovo "CellFormat" per lo stile grigio con bold
        stylesPart.Stylesheet.CellFormats.AppendChild(new CellFormat { FormatId = 0, FontId = 1, BorderId = 0, FillId = 3, ApplyFill = true }).AppendChild(new DocumentFormat.OpenXml.Spreadsheet.Alignment { Horizontal = DocumentFormat.OpenXml.Spreadsheet.HorizontalAlignmentValues.Left });

        // Imposto il count dei "CellFormats" a 3
        stylesPart.Stylesheet.CellFormats.Count = 3;

        // Salvo lo stile
        stylesPart.Stylesheet.Save();

        // la variabile verrà passata quando verranno creati gli header per specificare l'id dello stile
        _headerStyleId = 1;
        _grayHeaderStyleId = 2; // stile grigio per le righe di riepilogo
    }

    /// <summary>
    /// aggiunge una scheda all'Excel
    /// </summary>
    public void AddSheet(string sheetName)
    {
        _worksheetPart = _document.WorkbookPart.AddNewPart<WorksheetPart>();

        _sheetData = new SheetData();

        _worksheetPart.Worksheet = new Worksheet(_sheetData);

        var sheets = _document.WorkbookPart.Workbook.GetFirstChild<Sheets>();

        // Id della relazione tra il Sheet e Sheets
        string idParte = _document.WorkbookPart.GetIdOfPart(_worksheetPart);

        // Id del foglio
        uint sheetId = 1;
        if (sheets.Elements<Sheet>().Any())
        {
            // Se ci sono già delle schede, prende l'id dell'ultimo e avanza di uno
            sheetId = sheets.Elements<Sheet>().Select(s => s.SheetId.Value).Max() + 1;
        }

        // Creo la scheda, {Id = Id del gruppo di schede al quale si attaccherà la scheda, SheetId = Id della scheda (UNIVOCO), Name = Nome della scheda}
        var sheet = new Sheet() { Id = idParte, SheetId = sheetId, Name = sheetName };

        // Aggiungo la scheda al gruppo delle schede
        sheets.Append(sheet);
    }

    public void AddTable(
    string tableName = "ExcelTable",
    string tableStyle = "TableStyleMedium2")
    {
        if (_worksheetPart == null)
            throw new InvalidOperationException("Nessun foglio Excel creato.");

        if (_headers == null || _headers.Count == 0)
            throw new InvalidOperationException("Devi creare prima l'header della tabella.");

        if (_maxColumnCount == 0)
            throw new InvalidOperationException("La tabella non contiene dati.");

        uint firstRow = 1;
        uint lastRow = (uint)(_currentRowIndex - 1);

        string lastColumn = GetExcelColumnName(_headers.Count);
        string tableReference = $"A{firstRow}:{lastColumn}{lastRow}";

        TableDefinitionPart tableDefinitionPart =
            _worksheetPart.AddNewPart<TableDefinitionPart>();

        string relationshipId =
            _worksheetPart.GetIdOfPart(tableDefinitionPart);

        string validTableName = NormalizeTableName(tableName);

        var table = new Table
        {
            Id = _tableId++,
            Name = validTableName,
            DisplayName = validTableName,
            Reference = tableReference,
            HeaderRowCount = 1,
            TotalsRowShown = false
        };

        table.AutoFilter = new AutoFilter
        {
            Reference = tableReference
        };

        var tableColumns = new TableColumns
        {
            Count = (uint)_headers.Count
        };

        for (uint i = 0; i < _headers.Count; i++)
        {
            tableColumns.Append(
                new TableColumn
                {
                    Id = i + 1,
                    Name = MakeUniqueColumnName(_headers, (int)i)
                });
        }

        table.Append(tableColumns);

        table.Append(
            new TableStyleInfo
            {
                Name = tableStyle,
                ShowFirstColumn = false,
                ShowLastColumn = false,
                ShowRowStripes = true,
                ShowColumnStripes = false
            });

        tableDefinitionPart.Table = table;

        TableParts tableParts =
            _worksheetPart.Worksheet.Elements<TableParts>().FirstOrDefault();

        if (tableParts == null)
        {
            tableParts = new TableParts();
            _worksheetPart.Worksheet.Append(tableParts);
        }

        tableParts.Append(
            new TablePart
            {
                Id = relationshipId
            });

        tableParts.Count = (uint)tableParts.ChildElements.Count;

        _worksheetPart.Worksheet.Save();
    }

    private static string NormalizeTableName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            name = "ExcelTable";

        string result = new string(
            name
                .Where(c => char.IsLetterOrDigit(c) || c == '_')
                .ToArray());

        if (string.IsNullOrWhiteSpace(result))
            result = "ExcelTable";

        if (char.IsDigit(result[0]))
            result = $"Table_{result}";

        return result;
    }

    private static string MakeUniqueColumnName(
        List<string> headers,
        int index)
    {
        string originalName = headers[index];

        string name = string.IsNullOrWhiteSpace(originalName)
            ? $"Column{index + 1}"
            : originalName.Trim();

        int occurrence = headers
            .Take(index)
            .Count(x => string.Equals(
                x,
                originalName,
                StringComparison.OrdinalIgnoreCase));

        return occurrence == 0
            ? name
            : $"{name}_{occurrence + 1}";
    }

    /// <summary>
    /// Specificare il tipo, per far ricavare le colonne da creare
    /// </summary>
    /// <param name="type"></param>
    public void AddHeader(Type type)
    {
        NewRow();

        //Aggiungo le colonne
        foreach (var property in type?.GetRuntimeProperties())
        {
            AddCell(property.Name, _headerStyleId);
        }

        AddRow();
    }

    /// <summary>
    /// Crea gli header in base alla lista di stringhe fornita
    /// </summary>
    /// <param name="headers"></param>
    public void AddHeaderFromList(List<string> headers)
    {
        _headers = headers
        .Select((header, index) =>
            string.IsNullOrWhiteSpace(header)
                ? $"Column{index + 1}"
                : header.Trim())
        .ToList();

        NewRow();

        foreach (string column in _headers)
        {
            AddCell(column, _headerStyleId);
        }

        AddRow();
    }

    // Ridimensionamento automatico delle colonne
    public void ApplyAutoWidth()
    {
        Columns columns = AutoSize(_sheetData);

        _worksheetPart.Worksheet.InsertBefore(columns, _sheetData);
    }

    // Ritorna una lista di colonne con la "width" calcolata in base al valore più lungo nella colonna
    private Columns AutoSize(SheetData sheetData)
    {
        //Lista di colonne con la lunghezza maggiore "Dictionary[NumeroColonna,ParolaConPiùCaratteri]"
        var maxColWidth = GetMaxCharacterWidth(sheetData);

        Columns columns = new Columns();

        // Massima grandezza del font
        // Nel nostro caso "Calibri - Font Size: 11px"
        double maxWidth = 7;

        // Per ogni colonna calcola la width
        foreach (var item in maxColWidth)
        {
            // Formula per calcolare la width
            //width = Truncate([{Number of Characters} * {Maximum Digit Width} + {5 pixel padding}]/{Maximum Digit Width}*256)/256
            double width = Math.Truncate((item.Value * maxWidth + 10) / maxWidth * 256) / 256;

            Column col = new Column() { BestFit = true, Min = (UInt32)(item.Key + 1), Max = (UInt32)(item.Key + 1), CustomWidth = true, Width = (DoubleValue)width };

            //Aggiungo la colonna alla lista di colonne
            columns.Append(col);
        }

        return columns;
    }

    private Dictionary<int, int> GetMaxCharacterWidth(SheetData sheetData)
    {
        System.Collections.Generic.Dictionary<int, int> maxColWidth = new Dictionary<int, int>();
        var rows = sheetData.Elements<Row>();

        // Inserire gli Id degli stili che sono Bold
        UInt32[] boldStyles = new UInt32[] { 1 };

        //Per ogni riga controlla la lunghezza dei caratteri
        foreach (var row in rows)
        {
            var cells = row.Elements<Cell>().ToArray();

            // Viene utilizzato "i" come index delle colonne
            for (int i = 0; i < cells.Length; i++)
            {
                var cell = cells[i];
                var cellValue = cell.CellValue == null ? string.Empty : cell.CellValue.InnerText;
                var cellTextLength = cellValue.Length;

                // Controllo se la cella ha uno stile che comprenda i caratteri in bold
                if (cell.StyleIndex != null && boldStyles.Contains(cell.StyleIndex))
                {
                    //Aumento la width per i caratteri in grassetto
                    cellTextLength += 2;
                }

                // Se contiene almeno un carattere maiuscolo aumento la grandezza del width tornato
                if (cellValue.Any(char.IsUpper))
                {
                    cellTextLength += 3;
                }

                if (maxColWidth.ContainsKey(i))
                {
                    var current = maxColWidth[i];
                    if (cellTextLength > current)
                    {
                        maxColWidth[i] = cellTextLength;
                    }
                }
                else
                {
                    maxColWidth.Add(i, cellTextLength);
                }
            }
        }

        return maxColWidth;
    }

    #region CellMethods

    /// <summary>
    /// aggiunge, ad una riga, una cella di tipo Stringa
    /// </summary>
    /// <param name="value"></param>
    public string AddCell(string value, UInt32Value styleId = null)
    {
        var cell = NewCell(CellValues.String);
        cell.CellValue = new CellValue(value);
        if (styleId != null)
            cell.StyleIndex = styleId;
        return CellColumn(cell);
    }

    // Crea una cella in base ai diversi tipi che gli vengono passati
    private Cell NewCell(CellValues type)
    {
        var cell = new Cell
        {
            DataType = type
        };
        return cell;
    }

    // Decide in quale colonna inserire la cella
    private string CellColumn(Cell cell)
    {
        string columnName = GetExcelColumnName(_cellNumber);

        cell.CellReference = $"{columnName}{_currentRowIndex}";

        _row.AppendChild(cell);

        _cellNumber++;

        return columnName;
    }

    private static string GetExcelColumnName(int columnNumber)
    {
        string columnName = string.Empty;

        while (columnNumber > 0)
        {
            int modulo = (columnNumber - 1) % 26;

            columnName = Convert.ToChar('A' + modulo) + columnName;

            columnNumber = (columnNumber - modulo) / 26 - 1;
        }

        return columnName;
    }

    #endregion CellMethods

    #region RowMethods

    /// <summary>
    /// Crea una nuova riga ma NON la aggiunge al Sheet
    /// </summary>
    /// <returns></returns>
    public void NewRow()
    {
        _row = new Row
        {
            RowIndex = (uint)_currentRowIndex
        };

        _cellNumber = 1;
    }

    /// <summary>
    /// aggiunge una nuova riga al Sheet
    /// </summary>
    public void AddRow()
    {
        if (_row == null)
            return;

        _sheetData.AppendChild(_row);

        _maxColumnCount = Math.Max(_maxColumnCount, _cellNumber - 1);

        _row = null;
        _currentRowIndex++;
    }

    #endregion RowMethods

    public void Dispose()
    {
        if (_document != null)
            _document.Dispose();
    }
}
#endregion
