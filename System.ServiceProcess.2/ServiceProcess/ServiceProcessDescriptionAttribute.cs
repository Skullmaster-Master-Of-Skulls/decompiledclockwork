using System;
using System.ComponentModel;

namespace System.ServiceProcess
{
	/// <summary>Specifies a description for a property or event.</summary>
	// Token: 0x02000018 RID: 24
	[AttributeUsage(AttributeTargets.All)]
	public class ServiceProcessDescriptionAttribute : DescriptionAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceProcessDescriptionAttribute" /> class, using the specified description.</summary>
		/// <param name="description">The application-defined description text.</param>
		// Token: 0x060000C6 RID: 198 RVA: 0x000058C5 File Offset: 0x00003AC5
		public ServiceProcessDescriptionAttribute(string description)
			: base(description)
		{
		}

		/// <summary>Gets description text associated with the service process.</summary>
		/// <returns>An application-defined description.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000058CE File Offset: 0x00003ACE
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = Res.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x040001A0 RID: 416
		private bool replaced;
	}
}
