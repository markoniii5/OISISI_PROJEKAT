using SajamKnjiga.Core.Serialization;

namespace SajamKnjiga.Core.Models
{
    public class PosjetilacZelja : ISerializable
    {
        public int PosjetilacId { get; set; }
        public int KnjigaId { get; set; }

        public PosjetilacZelja() { }

        public PosjetilacZelja(int posjetilacId, int knjigaId)
        {
            PosjetilacId = posjetilacId;
            KnjigaId = knjigaId;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                PosjetilacId.ToString(),
                KnjigaId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            PosjetilacId = int.Parse(values[0]);
            KnjigaId = int.Parse(values[1]);
        }
    }
}