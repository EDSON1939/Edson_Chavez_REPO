using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Model
{
    public class Payment
    {
        [Key]
        public Guid payment_id { get; set; }

        public Guid customer_id { get; set; }

        public string service_provider { get; set; } = default!;

        public decimal amount { get; set; }

        public string currency { get; set; } = "BOB";

        public string status { get; set; } 

        public DateTime created_at { get; set; } = DateTime.UtcNow;

    }
}
