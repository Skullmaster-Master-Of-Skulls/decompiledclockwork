using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a date in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
	// Token: 0x0200038D RID: 909
	public class CalendarDay
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.CalendarDay" /> class.</summary>
		/// <param name="date">A <see cref="T:System.DateTime" /> object that contains the date represented by an instance of this class. </param>
		/// <param name="isWeekend">
		///       <see langword="true" /> to indicate that the date represented by an instance of this class is either a Saturday or a Sunday; otherwise, <see langword="false" />. </param>
		/// <param name="isToday">
		///       <see langword="true" /> to indicate that the date represented by an instance of this class is the current date; otherwise, <see langword="false" />. </param>
		/// <param name="isSelected">
		///       <see langword="true" /> to indicate that the date represented by an instance of this class is selected on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control; otherwise, <see langword="false" />. </param>
		/// <param name="isOtherMonth">
		///       <see langword="true" /> to indicate that the date represented by an instance of this class is in a month other than the displayed month on the <see cref="T:System.Web.UI.WebControls.Calendar" /> control; otherwise, <see langword="false" />. </param>
		/// <param name="dayNumberText">The day number for the date represented by this class. </param>
		// Token: 0x06002A94 RID: 10900 RVA: 0x0008AB11 File Offset: 0x00088D11
		public CalendarDay(DateTime date, bool isWeekend, bool isToday, bool isSelected, bool isOtherMonth, string dayNumberText)
		{
			this.date = date;
			this.isWeekend = isWeekend;
			this.isToday = isToday;
			this.isOtherMonth = isOtherMonth;
			this.isSelected = isSelected;
			this.dayNumberText = dayNumberText;
		}

		/// <summary>Gets the date represented by an instance of this class. This property is read-only.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object that contains the date represented by an instance of this class. This allows you to programmatically control the appearance or behavior of the day, based on this value.</returns>
		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x0008AB46 File Offset: 0x00088D46
		public DateTime Date
		{
			get
			{
				return this.date;
			}
		}

		/// <summary>Gets the string equivalent of the day number for the date represented by an instance of the <see cref="T:System.Web.UI.WebControls.CalendarDay" /> class. This property is read-only.</summary>
		/// <returns>The string equivalent of the day number for the date represented by an instance of this class.</returns>
		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x0008AB4E File Offset: 0x00088D4E
		public string DayNumberText
		{
			get
			{
				return this.dayNumberText;
			}
		}

		/// <summary>Gets a value that indicates whether the date represented by an instance of this class is in a month other than the month displayed in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control. This property is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the date represented by an instance of this class is in a month other than the month displayed in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x0008AB56 File Offset: 0x00088D56
		public bool IsOtherMonth
		{
			get
			{
				return this.isOtherMonth;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the date represented by an instance of this class can be selected in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the date can be selected; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x0008AB5E File Offset: 0x00088D5E
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x0008AB66 File Offset: 0x00088D66
		public bool IsSelectable
		{
			get
			{
				return this.isSelectable;
			}
			set
			{
				this.isSelectable = value;
			}
		}

		/// <summary>Gets a value that indicates whether the date represented by an instance of this class is selected in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control. This property is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the date represented by an instance of this class is selected in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x0008AB6F File Offset: 0x00088D6F
		public bool IsSelected
		{
			get
			{
				return this.isSelected;
			}
		}

		/// <summary>Gets a value that indicates whether the date represented by an instance of this class is the same date specified by the <see cref="P:System.Web.UI.WebControls.Calendar.TodaysDate" /> property of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control. This property is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the date represented by an instance of this class is the same date specified by the <see cref="P:System.Web.UI.WebControls.Calendar.TodaysDate" /> property of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0008AB77 File Offset: 0x00088D77
		public bool IsToday
		{
			get
			{
				return this.isToday;
			}
		}

		/// <summary>Gets a value that indicates whether the date represented by an instance of this class is a either Saturday or Sunday. This property is read-only.</summary>
		/// <returns>
		///     <see langword="true" /> if the date represented by an instance of this class is either a Saturday or a Sunday; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x0008AB7F File Offset: 0x00088D7F
		public bool IsWeekend
		{
			get
			{
				return this.isWeekend;
			}
		}

		// Token: 0x04001EBB RID: 7867
		private DateTime date;

		// Token: 0x04001EBC RID: 7868
		private bool isSelectable;

		// Token: 0x04001EBD RID: 7869
		private bool isToday;

		// Token: 0x04001EBE RID: 7870
		private bool isWeekend;

		// Token: 0x04001EBF RID: 7871
		private bool isOtherMonth;

		// Token: 0x04001EC0 RID: 7872
		private bool isSelected;

		// Token: 0x04001EC1 RID: 7873
		private string dayNumberText;
	}
}
