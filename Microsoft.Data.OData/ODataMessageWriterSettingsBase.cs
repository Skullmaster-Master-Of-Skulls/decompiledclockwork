using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base Configuration settings for OData message writers.
	/// </summary>
	// Token: 0x02000135 RID: 309
	public abstract class ODataMessageWriterSettingsBase
	{
		/// <summary>
		/// Constructor to create default settings for OData writers.
		/// </summary>
		// Token: 0x06000816 RID: 2070 RVA: 0x0001A97A File Offset: 0x00018B7A
		protected ODataMessageWriterSettingsBase()
		{
			this.checkCharacters = false;
		}

		/// <summary>
		/// Copy constructor to create a copy of the settings for OData writers.
		/// </summary>
		/// <param name="other">Settings to create a copy from.</param>
		// Token: 0x06000817 RID: 2071 RVA: 0x0001A989 File Offset: 0x00018B89
		protected ODataMessageWriterSettingsBase(ODataMessageWriterSettingsBase other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettingsBase>(other, "other");
			this.checkCharacters = other.checkCharacters;
			this.indent = other.indent;
			this.messageQuotas = new ODataMessageQuotas(other.MessageQuotas);
		}

		/// <summary>
		/// Flag to control whether the writer should use indentation or not.
		/// </summary>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0001A9C5 File Offset: 0x00018BC5
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0001A9CD File Offset: 0x00018BCD
		public virtual bool Indent
		{
			get
			{
				return this.indent;
			}
			set
			{
				this.indent = value;
			}
		}

		/// <summary>
		/// Flag to control whether the writer should check for valid Xml characters or not.
		/// </summary>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0001A9D6 File Offset: 0x00018BD6
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0001A9DE File Offset: 0x00018BDE
		public virtual bool CheckCharacters
		{
			get
			{
				return this.checkCharacters;
			}
			set
			{
				this.checkCharacters = value;
			}
		}

		/// <summary>
		/// Quotas to use for limiting resource consumption when writing an OData message.
		/// </summary>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0001A9E7 File Offset: 0x00018BE7
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x0001AA02 File Offset: 0x00018C02
		public virtual ODataMessageQuotas MessageQuotas
		{
			get
			{
				if (this.messageQuotas == null)
				{
					this.messageQuotas = new ODataMessageQuotas();
				}
				return this.messageQuotas;
			}
			set
			{
				this.messageQuotas = value;
			}
		}

		/// <summary>Quotas to use for limiting resource consumption when writing an OData message.</summary>
		// Token: 0x04000312 RID: 786
		private ODataMessageQuotas messageQuotas;

		/// <summary> The check characters. </summary>
		// Token: 0x04000313 RID: 787
		private bool checkCharacters;

		/// <summary> The indent. </summary>
		// Token: 0x04000314 RID: 788
		private bool indent;
	}
}
