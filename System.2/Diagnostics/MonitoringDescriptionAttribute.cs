using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	/// <summary>Specifies a description for a property or event.</summary>
	// Token: 0x020004DA RID: 1242
	[AttributeUsage(AttributeTargets.All)]
	public class MonitoringDescriptionAttribute : DescriptionAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.MonitoringDescriptionAttribute" /> class, using the specified description.</summary>
		/// <param name="description">The application-defined description text.</param>
		// Token: 0x06002EDB RID: 11995 RVA: 0x000D276B File Offset: 0x000D096B
		public MonitoringDescriptionAttribute(string description)
			: base(description)
		{
		}

		/// <summary>Gets description text associated with the item monitored.</summary>
		/// <returns>An application-defined description.</returns>
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x000D2774 File Offset: 0x000D0974
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = SR.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04002787 RID: 10119
		private bool replaced;
	}
}
