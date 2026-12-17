namespace NPC_Generator
{
    class Export
    {
        public static void Export_NPC_Info()
        {
            string filePath = Options.export_file_path;
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            Options.export_fileExtension = extension;

            if (Options.export_fileExtension == ".json")
            {
                var npcInfo = new
                {
                    Name = NPC_Options.name,
                    Race = NPC_Options.race,
                    Class = NPC_Options.classe,
                    Apparence = NPC_Options.apparence,
                    Perssonnality = NPC_Options.perssonnality,
                    Motivtion = NPC_Options.motivtion,
                    Intro = NPC_Options.intro
                };

                string jsonContent = System.Text.Json.JsonSerializer.Serialize(npcInfo, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                System.IO.File.WriteAllText(filePath, jsonContent);
            }
            else if (Options.export_fileExtension == ".txt")
            {
                string textContent = "Informations sur le PNJ\n----------------------------------------\n" +
                                     "Nom : " + NPC_Options.name +
                                     "\nRace : " + NPC_Options.race +
                                     "\nClasse : " + NPC_Options.classe +
                                     "\nApparence : " + NPC_Options.apparence +
                                     "\nPersonnalité : " + NPC_Options.perssonnality +
                                     "\nMotivation : " + NPC_Options.motivtion +
                                     "\nIntroduction : " + NPC_Options.intro;

                System.IO.File.WriteAllText(filePath, textContent);
            }
            else if (Options.export_fileExtension == ".pdf")
            {
                WritePdf(filePath);
            }
            else
            {
                Console.WriteLine("Erreur : extension non prise en charge. Utilisez .json, .txt ou .pdf.");
            }

            
        }

        private static void WritePdf(string filePath)
        {
            PdfTheme theme = JsonFileReader.ReadPdfTheme();
            var lines = new List<string>
            {
                "Informations sur le PNJ",
                "",
                "Nom : " + NPC_Options.name,
                "Race : " + NPC_Options.race,
                "Classe : " + NPC_Options.classe
            };

            AddWrappedField(lines, "Apparence", NPC_Options.apparence);
            AddWrappedField(lines, "Personnalité", NPC_Options.perssonnality);
            AddWrappedField(lines, "Motivation", NPC_Options.motivtion);
            AddWrappedField(lines, "Introduction", NPC_Options.intro);

            const int firstLinePerPage = 32;
            const int linePerPage = 38;
            var pages = new List<List<string>>();

            for (int i = 0; i < lines.Count;)
            {
                int pageCapacity = pages.Count == 0 ? firstLinePerPage : linePerPage;
                int count = Math.Min(pageCapacity, lines.Count - i);
                pages.Add(lines.GetRange(i, count));
                i += count;
            }

            if (pages.Count == 0)
            {
                pages.Add(new List<string>());
            }

            var objects = new Dictionary<int, byte[]>();
            var pageObjectIds = new List<int>();

            objects[1] = System.Text.Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>");
            objects[3] = System.Text.Encoding.ASCII.GetBytes(
                "<< /Type /Font /Subtype /Type1 /BaseFont /Courier-Bold /Encoding /WinAnsiEncoding >>");
            objects[4] = System.Text.Encoding.ASCII.GetBytes(
                "<< /Type /Font /Subtype /Type1 /BaseFont /Courier /Encoding /WinAnsiEncoding >>");

            for (int i = 0; i < pages.Count; i++)
            {
                int pageId = 5 + i * 2;
                int contentId = pageId + 1;
                pageObjectIds.Add(pageId);

                string content = BuildPageContent(pages[i], i == 0, theme);
                byte[] contentBytes = System.Text.Encoding.Latin1.GetBytes(content);
                objects[contentId] = contentBytes;

                string pageObject =
                    "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] " +
                    "/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> " +
                    $"/Contents {contentId} 0 R >>";
                objects[pageId] = System.Text.Encoding.ASCII.GetBytes(pageObject);
            }

            string kids = string.Join(" ", pageObjectIds.Select(id => id + " 0 R"));
            objects[2] = System.Text.Encoding.ASCII.GetBytes(
                $"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>");

            WritePdfFile(filePath, objects);
        }

        private static void AddWrappedField(List<string> lines, string label, string value)
        {
            lines.Add("");

            const int maxLength = 55;
            string text = label + ": " + value;
            for (int start = 0; start < text.Length;)
            {
                int length = Math.Min(maxLength, text.Length - start);
                if (start + length < text.Length)
                {
                    int breakAt = text.LastIndexOf(' ', start + length - 1, length);
                    if (breakAt > start)
                    {
                        length = breakAt - start;
                    }
                }

                lines.Add(text.Substring(start, length).TrimEnd());
                start += length;
                if (start < text.Length && char.IsWhiteSpace(text[start]))
                {
                    start++;
                }
            }
        }

        private static string BuildPageContent(List<string> lines, bool firstPage, PdfTheme theme)
        {
            var content = new System.Text.StringBuilder();
            content.Append($"{ToPdfColor(theme.BackgroundColor)} rg\n");
            content.Append("0 0 612 792 re f\n");
            content.Append($"{ToPdfColor(theme.BorderColor)} RG\n");
            content.Append("2 w\n");
            content.Append("32 32 548 728 re S\n");
            content.Append($"{ToPdfColor(theme.BorderColor)} RG\n");
            content.Append("0.8 w\n");
            content.Append("40 40 532 712 re S\n");
            content.Append($"{ToPdfColor(theme.TextColor)} rg\n");

            if (firstPage)
            {
                const string title = "FICHE DE PNJ";
                double titleWidth = title.Length * 9.6;
                double titleX = (612 - titleWidth) / 2;
                content.Append("BT\n");
                content.Append("/F1 18 Tf\n");
                content.Append($"1 0 0 1 {titleX.ToString(System.Globalization.CultureInfo.InvariantCulture)} 714 Tm\n");
                content.Append($"({title}) Tj\n");
                content.Append("ET\n");
                content.Append($"{ToPdfColor(theme.BorderColor)} RG\n");
                content.Append("52 692 m\n560 692 l\nS\n");
            }

            double y = firstPage ? 664 : 730;
            bool titleLineSkipped = false;
            foreach (string line in lines)
            {
                if (firstPage && !titleLineSkipped && line == "Informations sur le PNJ")
                {
                    titleLineSkipped = true;
                    y -= 8;
                    continue;
                }

                string escaped = EscapePdfText(line);
                bool isLabel = line.StartsWith("Nom :", StringComparison.Ordinal) ||
                               line.StartsWith("Race :", StringComparison.Ordinal) ||
                               line.StartsWith("Classe :", StringComparison.Ordinal) ||
                               line.StartsWith("Apparence:", StringComparison.Ordinal) ||
                               line.StartsWith("Personnalité:", StringComparison.Ordinal) ||
                               line.StartsWith("Motivation:", StringComparison.Ordinal) ||
                               line.StartsWith("Introduction:", StringComparison.Ordinal);
                double size = isLabel ? 11 : 10;
                content.Append("BT\n");
                content.Append(isLabel ? "/F1 " : "/F2 ");
                content.Append($"{size.ToString(System.Globalization.CultureInfo.InvariantCulture)} Tf\n");
                double textX = 50;
                content.Append($"1 0 0 1 {textX.ToString(System.Globalization.CultureInfo.InvariantCulture)} {y.ToString(System.Globalization.CultureInfo.InvariantCulture)} Tm\n");
                content.Append($"({escaped}) Tj\n");
                content.Append("ET\n");
                y -= line.Length == 0 ? 8 : 18;
            }

            return content.ToString();
        }

        private static string ToPdfColor(ThemeColor color)
        {
            const double scale = 1.0 / 255;
            return $"{(color.Red * scale).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)} " +
                   $"{(color.Green * scale).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)} " +
                   $"{(color.Blue * scale).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)}";
        }

        private static string EscapePdfText(string text)
        {
            var escaped = new System.Text.StringBuilder(text.Length);
            foreach (char character in text)
            {
                char safeCharacter = character <= 255 ? character : '?';
                if (safeCharacter == '\\' || safeCharacter == '(' || safeCharacter == ')')
                {
                    escaped.Append('\\');
                }
                escaped.Append(safeCharacter);
            }
            return escaped.ToString();
        }

        private static void WritePdfFile(string filePath, Dictionary<int, byte[]> objects)
        {
            using var output = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            byte[] header = System.Text.Encoding.ASCII.GetBytes("%PDF-1.4\n");
            output.Write(header, 0, header.Length);
            output.WriteByte((byte)37);
            output.WriteByte((byte)226);
            output.WriteByte((byte)227);
            output.WriteByte((byte)227);
            output.WriteByte((byte)10);

            int objectCount = objects.Keys.Max() + 1;
            var offsets = new Dictionary<int, long>();

            foreach (int objectId in Enumerable.Range(1, objectCount - 1).Where(objects.ContainsKey))
            {
                offsets[objectId] = output.Position;
                byte[] objectHeader = System.Text.Encoding.ASCII.GetBytes($"{objectId} 0 obj\n");
                output.Write(objectHeader, 0, objectHeader.Length);

                if (objects[objectId].Length > 0 && objectId >= 6 && objectId % 2 == 0)
                {
                    byte[] streamHeader = System.Text.Encoding.ASCII.GetBytes(
                        $"<< /Length {objects[objectId].Length} >>\nstream\n");
                    output.Write(streamHeader, 0, streamHeader.Length);
                    output.Write(objects[objectId], 0, objects[objectId].Length);
                    output.Write(System.Text.Encoding.ASCII.GetBytes("\nendstream\n"), 0, 11);
                }
                else
                {
                    output.Write(objects[objectId], 0, objects[objectId].Length);
                    output.WriteByte((byte)10);
                }

                byte[] objectFooter = System.Text.Encoding.ASCII.GetBytes("endobj\n");
                output.Write(objectFooter, 0, objectFooter.Length);
            }

            long xrefOffset = output.Position;
            var xref = new System.Text.StringBuilder();
            xref.Append($"xref\n0 {objectCount}\n");
            xref.Append("0000000000 65535 f \n");
            for (int objectId = 1; objectId < objectCount; objectId++)
            {
                if (offsets.TryGetValue(objectId, out long offset))
                {
                    xref.Append(offset.ToString("D10", System.Globalization.CultureInfo.InvariantCulture));
                    xref.Append(" 00000 n \n");
                }
                else
                {
                    xref.Append("0000000000 00000 f \n");
                }
            }

            byte[] xrefBytes = System.Text.Encoding.ASCII.GetBytes(xref.ToString());
            output.Write(xrefBytes, 0, xrefBytes.Length);

            string trailer =
                $"trailer\n<< /Size {objectCount} /Root 1 0 R >>\n" +
                $"startxref\n{xrefOffset}\n%%EOF\n";
            byte[] trailerBytes = System.Text.Encoding.ASCII.GetBytes(trailer);
            output.Write(trailerBytes, 0, trailerBytes.Length);
        }
    }
}