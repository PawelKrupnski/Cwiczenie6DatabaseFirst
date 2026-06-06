using System.Security.Cryptography.Pkcs;

namespace Apbd6.DTOs
{
    public class RoomDto
    {
        public string Id { get; set; }
        public bool HasTv { get; set; }
        public WardDto Ward {  get; set; }
    }
}
