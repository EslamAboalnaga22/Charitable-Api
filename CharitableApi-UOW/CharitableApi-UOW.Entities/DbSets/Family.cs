using CharitableApi_Simple.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.Entities.DbSets
{
    public class Family
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<Member> Members { get; set; } = [];
    }
}
