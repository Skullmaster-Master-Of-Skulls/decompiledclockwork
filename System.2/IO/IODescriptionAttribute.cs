using System;
using System.ComponentModel;

namespace System.IO
{
	/// <summary>Sets the description visual designers can display when referencing an event, extender, or property.</summary>
	// Token: 0x02000401 RID: 1025
	[AttributeUsage(AttributeTargets.All)]
	public class IODescriptionAttribute : DescriptionAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.IODescriptionAttribute" /> class.</summary>
		/// <param name="description">The description to use.</param>
		// Token: 0x0600268A RID: 9866 RVA: 0x000B17F6 File Offset: 0x000AF9F6
		public IODescriptionAttribute(string description)
			: base(description)
		{
		}

		/// <summary>Gets the description.</summary>
		/// <returns>The description for the event, extender, or property.</returns>
		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x000B17FF File Offset: 0x000AF9FF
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

		// Token: 0x040020C7 RID: 8391
		private bool replaced;
	}
}
