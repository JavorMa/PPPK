using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrm.Migrations;

public class Migration
{
    public string Name { get; init; } = "";
    public string UpSql { get; init; } = "";
    public string DownSql { get; init; } = "";
}