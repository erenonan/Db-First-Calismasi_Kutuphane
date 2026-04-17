using System;
using System.Collections.Generic;

namespace Db_First_Calismasi.Models;

public partial class Kitaplar
{
    public int KitapId { get; set; }

    public string? KitapAdi { get; set; }

    public string? Isbn { get; set; }

    public string? YazarAdi { get; set; }

    public long? SayfaSayisi { get; set; }

    public string? Konu { get; set; }
}
