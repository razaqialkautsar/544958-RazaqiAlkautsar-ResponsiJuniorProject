namespace ResponsiJunpro
{
    // ABSTRAKSI: abstract class tidak bisa dibuat objeknya langsung
    public abstract class Orang
    {
        // ENKAPSULASI: field private, diakses lewat property
        private string _nama;

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidOperationException("Nama wajib diisi");
                _nama = value;
            }
        }

        public Orang(string nama)
        { 
            Nama = nama;
        }

        public abstract string Peran();

        public virtual string Info()
        {
            return Nama;
        }
    }

    // INHERITANCE: Developer mewarisi Orang
    public class Developer : Orang
    {
        private int _fitur;

        public int Fitur
        {
            get { return _fitur; }
            set
            {
                if (value < 0)
                    throw new InvalidOperationException("Fitur selesai tidak boleh negatif");
                _fitur = value;
            }
        }

        // constructor memanggil constructor class induk (base)
        public Developer(string nama, int fitur) : base(nama)
        {
            Fitur = fitur;
        }

        // POLIMORFISME: override method dari class induk
        public override string Peran()
        {
            return "Developer";
        }

        public override string Info()
        {
            return Peran() + ": " + Nama + " - " + Fitur + " fitur";
        }
    }
}
