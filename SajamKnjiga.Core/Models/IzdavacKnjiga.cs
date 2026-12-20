using System.Globalization;
using SajamKnjiga.Core.Serialization;

namespace SajamKnjiga.Core.Models
{
    public class IzdavacKnjiga : ISerializable
    {
        public int IzdavacId { get; set; }
        public int KnjigaId { get; set; }

        public IzdavacKnjiga() { }

        public IzdavacKnjiga(int izdavacId, int knjigaId)
        {
            IzdavacId = izdavacId;
            KnjigaId = knjigaId;
        }

        public string[] ToCSV()
        {
            return new[]
            {
                IzdavacId.ToString(CultureInfo.InvariantCulture),
                KnjigaId.ToString(CultureInfo.InvariantCulture)
            };
        }

        public void FromCSV(string[] values)
        {
            IzdavacId = int.Parse(values[0], CultureInfo.InvariantCulture);
            KnjigaId = int.Parse(values[1], CultureInfo.InvariantCulture);
        }
    }
}