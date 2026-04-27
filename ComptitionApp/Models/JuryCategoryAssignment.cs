namespace ComptitionApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JuryCategoryAssignment")]
    public partial class JuryCategoryAssignment
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

        public virtual User User { get; set; }
    }
}
