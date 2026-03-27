using System;
using System.Collections.Generic;

namespace webfilm.Models;

public partial class Episode
{
    public int Id { get; set; }

    public int MovieId { get; set; }

    public string? Title { get; set; }

    public string VideoUrl { get; set; } = null!;

    public string? ServerName { get; set; }

    public int? OrderNum { get; set; }

    public virtual Movie Movie { get; set; } = null!;
}
