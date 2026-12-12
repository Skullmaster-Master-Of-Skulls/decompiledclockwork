using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents recurrence range with no end date.
	/// </summary>
	// Token: 0x020000BC RID: 188
	internal sealed class NoEndRecurrenceRange : RecurrenceRange
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.NoEndRecurrenceRange" /> class.
		/// </summary>
		// Token: 0x06000848 RID: 2120 RVA: 0x0001BC1F File Offset: 0x0001AC1F
		public NoEndRecurrenceRange()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.NoEndRecurrenceRange" /> class.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		// Token: 0x06000849 RID: 2121 RVA: 0x0001BC27 File Offset: 0x0001AC27
		public NoEndRecurrenceRange(DateTime startDate)
			: base(startDate)
		{
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <value>The name of the XML element.</value>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x0001BC30 File Offset: 0x0001AC30
		internal override string XmlElementName
		{
			get
			{
				return "NoEndRecurrence";
			}
		}

		/// <summary>
		/// Setups the recurrence.
		/// </summary>
		/// <param name="recurrence">The recurrence.</param>
		// Token: 0x0600084B RID: 2123 RVA: 0x0001BC37 File Offset: 0x0001AC37
		internal override void SetupRecurrence(Recurrence recurrence)
		{
			base.SetupRecurrence(recurrence);
			recurrence.NeverEnds();
		}
	}
}
