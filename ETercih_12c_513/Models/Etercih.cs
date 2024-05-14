using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace ETercih_12c_513.Models;

public partial class Etercih
{
    public int EtercihId { get; set; }
    [DisplayName("Kullanıcı Numarası")]
    public int? KullaniciId { get; set; }
    [DisplayName("Seçenek Numarası")]
    public int? SecenekId { get; set; }

    public DateTime? Zaman { get; set; }
    [DisplayName("Açıklama")]
    public string Aciklama { get; set; } = null!;
}
