using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace WebApplication1.Models
{
	public class GreekFlixDBContext:DbContext
	{
		public GreekFlixDBContext(): base("GreekFlix")
		{
		
		}
		public DbSet<Subscriber> Subscribers { get; set; }
		public DbSet<Package> Packages { get; set; }
	}
}