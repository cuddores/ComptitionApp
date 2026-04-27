namespace ComptitionApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserActivityAssignment")]
    public partial class UserActivityAssignment
    {
        public int Id { get; set; }

        public int ActivityId { get; set; }

        public int UserId { get; set; }

        public virtual Activity Activity { get; set; }

        public virtual User User { get; set; }
    }
}
