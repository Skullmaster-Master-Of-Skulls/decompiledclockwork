using System;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information related to the <see langword="ValidationEventHandler" />.</summary>
	// Token: 0x02000263 RID: 611
	public class ValidationEventArgs : EventArgs
	{
		// Token: 0x0600248D RID: 9357 RVA: 0x000C8461 File Offset: 0x000C6661
		internal ValidationEventArgs(XmlSchemaException ex)
		{
			this.ex = ex;
			this.severity = XmlSeverityType.Error;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000C8477 File Offset: 0x000C6677
		internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
		{
			this.ex = ex;
			this.severity = severity;
		}

		/// <summary>Gets the severity of the validation event.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSeverityType" /> value representing the severity of the validation event.</returns>
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x000C848D File Offset: 0x000C668D
		public XmlSeverityType Severity
		{
			get
			{
				return this.severity;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaException" /> associated with the validation event.</summary>
		/// <returns>The <see langword="XmlSchemaException" /> associated with the validation event.</returns>
		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x000C8495 File Offset: 0x000C6695
		public XmlSchemaException Exception
		{
			get
			{
				return this.ex;
			}
		}

		/// <summary>Gets the text description corresponding to the validation event.</summary>
		/// <returns>The text description.</returns>
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x000C849D File Offset: 0x000C669D
		public string Message
		{
			get
			{
				return this.ex.Message;
			}
		}

		// Token: 0x04000FE2 RID: 4066
		private XmlSchemaException ex;

		// Token: 0x04000FE3 RID: 4067
		private XmlSeverityType severity;
	}
}
