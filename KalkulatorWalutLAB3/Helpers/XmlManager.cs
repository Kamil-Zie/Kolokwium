using System.Xml.Serialization;

namespace KalkulatorWalutLAB3.Helpers
{
    public static class XmlManager
    {
        private static readonly string LocalXmlPath =
            Path.Combine(FileSystem.AppDataDirectory, "LastA.xml");
        private static readonly string DateFilePath =
            Path.Combine(FileSystem.AppDataDirectory, "last_update.txt");

        public static T DeserializujXML<T>(string xml)
        {
            var serializer = new XmlSerializer(typeof(T));
            using var reader = new StringReader(xml);
            return (T)serializer.Deserialize(reader)!;
        }

        public static void ZapiszDateAktualizacji(DateTime data)
        {
            File.WriteAllText(DateFilePath, data.ToString("yyyy-MM-dd"));
        }

        public static DateTime? OdczytajDateAktualizacji()
        {
            if (!File.Exists(DateFilePath)) return null;
            var tekst = File.ReadAllText(DateFilePath).Trim();
            if (DateTime.TryParse(tekst, out var data)) return data;
            return null;
        }

        public static void ZapiszXmlLokalnie(string xml)
        {
            File.WriteAllText(LocalXmlPath, xml);
        }

        public static string? OdczytajXmlLokalny()
        {
            if (!File.Exists(LocalXmlPath)) return null;
            return File.ReadAllText(LocalXmlPath);
        }

        public static bool CzyDaneZDzisiaj()
        {
            var data = OdczytajDateAktualizacji();
            return data.HasValue && data.Value.Date == DateTime.Today;
        }
    }
}