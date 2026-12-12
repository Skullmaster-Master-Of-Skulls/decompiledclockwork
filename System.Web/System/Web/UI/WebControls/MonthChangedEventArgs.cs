using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Calendar.VisibleMonthChanged" /> event of a <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
	// Token: 0x0200047E RID: 1150
	public class MonthChangedEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.MonthChangedEventArgs" /> class.</summary>
		/// <param name="newDate">The date that determines the month currently displayed by the <see cref="T:System.Web.UI.WebControls.Calendar" />. </param>
		/// <param name="previousDate">The date that determines the month previously displayed by the <see cref="T:System.Web.UI.WebControls.Calendar" />. </param>
		// Token: 0x06003911 RID: 14609 RVA: 0x000B9A68 File Offset: 0x000B7C68
		public MonthChangedEventArgs(DateTime newDate, DateTime previousDate)
		{
			this.newDate = newDate;
			this.previousDate = previousDate;
		}

		/// <summary>Gets the date that determines the currently displayed month in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>The date that determines the month currently displayed by the <see cref="T:System.Web.UI.WebControls.Calendar" />.</returns>
		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x000B9A7E File Offset: 0x000B7C7E
		public DateTime NewDate
		{
			get
			{
				return this.newDate;
			}
		}

		/// <summary>Gets the date that determines the previously displayed month in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>The date that determines the month previously displayed by the <see cref="T:System.Web.UI.WebControls.Calendar" />.</returns>
		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06003913 RID: 14611 RVA: 0x000B9A86 File Offset: 0x000B7C86
		public DateTime PreviousDate
		{
			get
			{
				return this.previousDate;
			}
		}

		// Token: 0x040022A2 RID: 8866
		private DateTime newDate;

		// Token: 0x040022A3 RID: 8867
		private DateTime previousDate;
	}
}
