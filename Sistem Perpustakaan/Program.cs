class Item
{
    public string judul { get; set; }
    public int tahun {  get; set; }

    public virtual void Deskripsi()
    {
        Console.WriteLine($"buku dengan judul {judul}, Diterbitkan pada tahun {tahun}.");
    }

    public void InfoItem()
    {
        Deskripsi();
    }
}

class Buku : Item
{
    public string penulis { get; set; }
    
    public void CekPenulis()
    {
        Console.WriteLine($"Buku dengan judul {judul}, ditulis oleh {penulis}.");
    }

    public override void Deskripsi() 
    {
        Console.WriteLine($"Buku dengan Judul {judul}, ditulis oleh {penulis}, dan diterbitkan pada tahun {tahun}.");   
    }

}

class Majalah : Item
{
    public int edisi;

    public void Infoedisi()
    {
        Console.WriteLine($"Majalah dengan Judul {judul}, diterbitkan pada tahun {tahun}, edisi ke-{edisi}");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Judul majalah ini adalah {judul}, Terbitan Tahun {tahun}, edisi ke-{edisi}");
    }

}

class Novel : Buku
{
    public void BacaSinopsis()
    {
        Console.WriteLine($"Sinopsis Novel judul : Novel {judul}, Karya milik {penulis} menceritakan tentang seorang bapak bapak....");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"judul Novel ini adalah {judul}, Terbitan Tahun {tahun}, Ditulis oleh {penulis}");
    }
}

class Komik : Buku
{
    public void TampilkanIlustrasi()
    {
        Console.WriteLine($"Menampilkan ilustrasi Komik {judul}...");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"judul komik ini adalah {judul}, Terbitan Tahun {tahun}, Ditulis oleh {penulis}");
    }
}

class MajalahAnak : Majalah
{
    public void KategoriAnak()
    {
        Console.WriteLine($"ini adalah majalah anak dengan judul {judul} edisi ke-{edisi} termasuk majalah anak dengan minimal 18 tahun ke atas");
    }
    public override void Deskripsi()
    {
        Console.WriteLine($"judul Majalah Anak ini adalah {judul}, Terbitan Tahun {tahun}, edisi ke-{edisi}.");
    }
}

class MajalahTeknologi : Majalah
{
    public void TopikTeknologi()
    {
        Console.WriteLine($"Menampilkan Topik Majalah {judul}...");
    }
    public override void Deskripsi()
    {
        Console.WriteLine($"Judul Majalah Teknologi ini adalah {judul}, Terbitan Tahun {tahun}, edisi ke-{edisi}");
    }
}

class Perpustakaan
{
    List<Item> Perpus = new List<Item>();

    public void TambahItem(Item item)
    {
        Perpus.Add(item);
        Console.WriteLine($"Item {item.judul} telah ditambahkan");
    }

    public void DaftarItem()
    {
        if (Perpus.Count == 0)
        {
            Console.WriteLine("Perpustakaan sedang tidak ada isinya, ayo kita isi buku, komik, novel dll, :D.");
            return;
        }
        foreach (Item item in Perpus)
        {
            item.InfoItem();
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        Perpustakaan perpus = new Perpustakaan();

        Novel novela = new Novel();
        novela.judul = "Puding Coklat Pak Hambali";
        novela.penulis = "Mr Rusdi";
        novela.tahun = 2023;

        Komik komika = new Komik();
        komika.penulis = "Bambang Nasution";
        komika.judul = "10 Dosa Besar Soeharto";
        komika.tahun = 2001;

        MajalahAnak MA = new MajalahAnak();
        MA.judul = "Ayah, Aku bisa pasang kopling supra";
        MA.edisi = 1;
        MA.tahun = 2045;
        
        MajalahTeknologi MT = new MajalahTeknologi();
        MT.judul = "Hitler Mati di Bandung";
        MT.edisi = 10;
        MT.tahun = 1945;
        
        Console.WriteLine();
        
        perpus.TambahItem(novela);
        perpus.TambahItem(komika);
        perpus.TambahItem(MA);
        perpus.TambahItem(MT);

        Console.WriteLine();

        List<Item> items = new List<Item> {novela, komika, MA, MT};
        foreach (Item item in items)
        {
            item.Deskripsi();
        }

        Console.WriteLine();

        novela.BacaSinopsis();
        novela.CekPenulis();

        komika.TampilkanIlustrasi();
        komika.CekPenulis();

        MA.Infoedisi();
        MA.KategoriAnak();

        MT.Infoedisi();
        MT.TopikTeknologi();
    }
    

}
