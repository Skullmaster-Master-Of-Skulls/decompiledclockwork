using System;

namespace System.Web.Services.Description
{
	/// <summary>Describes how abstract content is mapped into a concrete format.</summary>
	// Token: 0x02000058 RID: 88
	public abstract class MessageBinding : NamedItem
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000AAE5 File Offset: 0x00008CE5
		internal void SetParent(OperationBinding parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.OperationBinding" /> of which the current <see cref="T:System.Web.Services.Description.MessageBinding" /> is a member.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.OperationBinding" /> of which the current <see cref="T:System.Web.Services.Description.MessageBinding" /> is a member.</returns>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000AAEE File Offset: 0x00008CEE
		public OperationBinding OperationBinding
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x040002C3 RID: 707
		private OperationBinding parent;
	}
}
