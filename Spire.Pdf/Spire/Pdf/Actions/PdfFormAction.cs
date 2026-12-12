using System;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents the form action base class.
	/// </summary>
	// Token: 0x02000F88 RID: 3976
	public class PdfFormAction : PdfAction
	{
		/// <summary>
		/// Gets or sets a value indicating whether fields contained in  
		/// collection will be included for resetting or submitting.
		/// </summary>
		/// <remarks>
		/// If Include property is true, only the fields in this collection will be reset or submitted.
		/// If Include property is false, the fields in this collection are not reset or submitted 
		/// and only the remaining form fields are reset or submitted.
		/// If the collection is null or empty, then all the form fields are reset 
		/// and the Include property is ignored.
		/// </remarks>
		/// <value><c>true</c> if include; otherwise, <c>false</c>.</value>
		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x0600756D RID: 30061 RVA: 0x005EF298 File Offset: 0x005EE298
		// (set) Token: 0x0600756E RID: 30062 RVA: 0x005EF2DC File Offset: 0x005EE2DC
		public virtual bool Include
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets the fields.
		/// </summary>
		/// <value>The fields.</value>
		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x0600756F RID: 30063 RVA: 0x005EF320 File Offset: 0x005EE320
		public PdfFieldCollection Fields
		{
			get
			{
				int num = 11;
				int num2 = 1;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 0:
						this.ᜁ = new PdfFieldCollection();
						base.Dictionary.ᜀ(PdfNamedAction.b("쾈\ue28a\ue88c\ue38e\uf590\ue092", num), this.ᜁ);
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_009A;
					}
					while (this.ᜁ == null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 0;
							goto IL_0013;
						}
					}
					break;
				}
				IL_009A:
				return this.ᜁ;
			}
		}

		// Token: 0x0400614A RID: 24906
		private bool ᜀ;

		// Token: 0x0400614B RID: 24907
		private string[] \u2593\u0083\u00AC\u008C;

		// Token: 0x0400614C RID: 24908
		private byte \u2609\u0086\u00AB\u0080;

		// Token: 0x0400614D RID: 24909
		private int \u2460\u008C\u0080\u0080;

		// Token: 0x0400614E RID: 24910
		private string \u2460\u009A\u0087\u00A5;

		// Token: 0x0400614F RID: 24911
		private byte[] \u2593\u008B\u009A\u008C;

		// Token: 0x04006150 RID: 24912
		private PdfFieldCollection ᜁ;
	}
}
