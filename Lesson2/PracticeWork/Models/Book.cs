using System;
using System.Collections.Generic;

namespace PracticeWork.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int? AuthId { get; set; }

    public int Price { get; set; }

    public virtual Author? Auth { get; set; }
}
