using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebApplication1.Models
{
	public class Subscriber
	{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
     public int Subscriber_ID { get; set; }
	 [Required ]
	 [Display(Name = "Enter Your Name")]
	 public string Subsciber_Name { get; set; }
	 public string Subscriber_Email { get; set; }
	 [Required]
	 [Range (1,12)]
	 public int MonthsSubscribed { get; set; }
     public double SubscriptionFee { get; set; }
	 public Package Packages { get; set; }
     public int Package_ID { get; set; }

	public string GetPackage()
	{
			GreekFlixDBContext db = new GreekFlixDBContext();
			var Mfiswa = (from d in db.Packages
						  where d.Package_ID == Package_ID
						  select d.Package_Name).Single();
			return Mfiswa;
     }
		public double calcSubFee()
		{
			double Fee = 0;
			if(GetPackage() == "Standard" )
			{
				Fee = 80 * MonthsSubscribed;
			}
			else if (GetPackage() =="Premium")
			{
				Fee = 150 * MonthsSubscribed;
			}
			return Fee;
		}

    }
}