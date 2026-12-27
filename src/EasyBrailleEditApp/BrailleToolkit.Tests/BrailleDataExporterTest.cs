using Xunit;

namespace BrailleToolkit.Tests
{
    public class BrailleDataExporterTest
    {
        [Fact]
        public void SaveBrailleFile_ShouldWriteBrailleCellsWithoutBom()
        {
            var doc = new BrailleDocument();
            var line = new BrailleLine();
            line.AddWord(new BrailleWord("a", "01"));
            doc.AddLine(line);
            var exporter = new BrailleDataExporter(doc, linesPerPage: 25, needPageFooter: false);

            string fileName = Path.GetTempFileName();
            try
            {
                exporter.SaveBrailleFile(fileName);

                Assert.Equal("a\r\n"u8.ToArray(), File.ReadAllBytes(fileName));
            }
            finally
            {
                File.Delete(fileName);
            }
        }
    }
}
