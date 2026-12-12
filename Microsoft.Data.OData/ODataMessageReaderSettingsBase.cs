using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base Configuration settings for OData message readers.
	/// </summary>
	// Token: 0x02000134 RID: 308
	public abstract class ODataMessageReaderSettingsBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ODataMessageReaderSettingsBase" /> class.
		/// </summary>
		// Token: 0x0600080C RID: 2060 RVA: 0x0001A8B8 File Offset: 0x00018AB8
		protected ODataMessageReaderSettingsBase()
		{
			this.checkCharacters = false;
			this.enableAtomMetadataReading = false;
		}

		/// <summary>
		/// Copy constructor.
		/// </summary>
		/// <param name="other">The instance to copy.</param>
		// Token: 0x0600080D RID: 2061 RVA: 0x0001A8D0 File Offset: 0x00018AD0
		protected ODataMessageReaderSettingsBase(ODataMessageReaderSettingsBase other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettingsBase>(other, "other");
			this.checkCharacters = other.checkCharacters;
			this.enableAtomMetadataReading = other.enableAtomMetadataReading;
			this.messageQuotas = new ODataMessageQuotas(other.MessageQuotas);
			this.shouldIncludeAnnotation = other.shouldIncludeAnnotation;
		}

		/// <summary>
		/// Flag to control whether the reader should check for valid Xml characters or not.
		/// </summary>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001A923 File Offset: 0x00018B23
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0001A92B File Offset: 0x00018B2B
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
		/// Flag to control whether ATOM metadata is read in ATOM payloads.
		/// </summary>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0001A934 File Offset: 0x00018B34
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x0001A93C File Offset: 0x00018B3C
		public virtual bool EnableAtomMetadataReading
		{
			get
			{
				return this.enableAtomMetadataReading;
			}
			set
			{
				this.enableAtomMetadataReading = value;
			}
		}

		/// <summary>
		/// Quotas to use for limiting resource consumption when reading an OData message.
		/// </summary>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0001A945 File Offset: 0x00018B45
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x0001A960 File Offset: 0x00018B60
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

		/// <summary>
		/// Func to evaluate whether an annotation should be read or skipped by the reader. The func should return true if the annotation should
		/// be read and false if the annotation should be skipped. A null value indicates that all annotations should be skipped.
		/// </summary>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0001A969 File Offset: 0x00018B69
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0001A971 File Offset: 0x00018B71
		public virtual Func<string, bool> ShouldIncludeAnnotation
		{
			get
			{
				return this.shouldIncludeAnnotation;
			}
			set
			{
				this.shouldIncludeAnnotation = value;
			}
		}

		/// <summary> Quotas to use for limiting resource consumption when reading an OData message. </summary>
		// Token: 0x0400030E RID: 782
		private ODataMessageQuotas messageQuotas;

		/// <summary> The check characters. </summary>
		// Token: 0x0400030F RID: 783
		private bool checkCharacters;

		/// <summary> The enable atom metadata reading. </summary>
		// Token: 0x04000310 RID: 784
		private bool enableAtomMetadataReading;

		/// <summary> The annotation filter. </summary>
		// Token: 0x04000311 RID: 785
		private Func<string, bool> shouldIncludeAnnotation;
	}
}
