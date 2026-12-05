
namespace ulangan11
{
   public class Karyawan
    {
        public string Nama {  get; set; }
        public string Alamat {  get; set; }
        public string Email { get; set; }

    public Karyawan(string nama, string alamat, string email)
        {
            Nama = nama;
            Alamat = alamat;
            Email = email;
        }
    }
}
