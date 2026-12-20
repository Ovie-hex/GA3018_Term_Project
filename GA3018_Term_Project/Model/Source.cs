using System;
using System.Collections.Generic;
using System.Text;

public enum SourceType
{
    None,
    FrontEnd,
    BackEnd,
    DataManage,
    GameManage
}

namespace GA3018_Term_Project.Model
{
    public sealed record Source(
        int Id,
        string Name,
        SourceType Type,
        string Description,
        string? ImageUrl
    );
}
