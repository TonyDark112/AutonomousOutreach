using System;
using Postgrest.Attributes;
using Postgrest.Models;

namespace AutonomousOutreach.Modules
{
    // Map class này với tên bảng "PotentialLeads" trên Supabase
    [Table("PotentialLeads")]
    public class LeadModel : BaseModel
    {
        [PrimaryKey("id", false)] // Chỉ định khóa chính tự tăng
        public int Id { get; set; }

        [Column("score")]
        public int Score { get; set; }

        [Column("keywords")]
        public string Keywords { get; set; }

        [Column("content")]
        public string Content { get; set; }
    }
}