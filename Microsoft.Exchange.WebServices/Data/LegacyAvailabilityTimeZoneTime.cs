using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a custom time zone time change. 
	/// </summary>
	// Token: 0x020002AC RID: 684
	internal sealed class LegacyAvailabilityTimeZoneTime : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.LegacyAvailabilityTimeZoneTime" /> class.
		/// </summary>
		// Token: 0x06001854 RID: 6228 RVA: 0x000428E1 File Offset: 0x000418E1
		internal LegacyAvailabilityTimeZoneTime()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.LegacyAvailabilityTimeZoneTime" /> class.
		/// </summary>
		/// <param name="transitionTime">The transition time used to initialize this instance.</param>
		/// <param name="delta">The offset used to initialize this instance.</param>
		// Token: 0x06001855 RID: 6229 RVA: 0x000428EC File Offset: 0x000418EC
		internal LegacyAvailabilityTimeZoneTime(TimeZoneInfo.TransitionTime transitionTime, TimeSpan delta)
			: this()
		{
			this.delta = delta;
			if (transitionTime.IsFixedDateRule)
			{
				this.year = DateTime.Today.Year;
				this.month = transitionTime.Month;
				this.dayOrder = transitionTime.Day;
				this.timeOfDay = transitionTime.TimeOfDay.TimeOfDay;
				return;
			}
			this.year = 0;
			this.month = transitionTime.Month;
			this.dayOfTheWeek = EwsUtilities.SystemToEwsDayOfTheWeek(transitionTime.DayOfWeek);
			this.dayOrder = transitionTime.Week;
			this.timeOfDay = transitionTime.TimeOfDay.TimeOfDay;
		}

		/// <summary>
		/// Converts this instance to TimeZoneInfo.TransitionTime.
		/// </summary>
		/// <returns>A TimeZoneInfo.TransitionTime</returns>
		// Token: 0x06001856 RID: 6230 RVA: 0x0004299C File Offset: 0x0004199C
		internal TimeZoneInfo.TransitionTime ToTransitionTime()
		{
			if (this.year == 0)
			{
				return TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day, this.timeOfDay.Hours, this.timeOfDay.Minutes, this.timeOfDay.Seconds), this.month, this.dayOrder, EwsUtilities.EwsToSystemDayOfWeek(this.dayOfTheWeek));
			}
			return TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(this.timeOfDay.Ticks), this.month, this.dayOrder);
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x06001857 RID: 6231 RVA: 0x00042A3C File Offset: 0x00041A3C
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			string localName;
			switch (localName = reader.LocalName)
			{
			case "Bias":
				this.delta = TimeSpan.FromMinutes((double)reader.ReadElementValue<int>());
				return true;
			case "Time":
				this.timeOfDay = TimeSpan.Parse(reader.ReadElementValue());
				return true;
			case "DayOrder":
				this.dayOrder = reader.ReadElementValue<int>();
				return true;
			case "DayOfWeek":
				this.dayOfTheWeek = reader.ReadElementValue<DayOfTheWeek>();
				return true;
			case "Month":
				this.month = reader.ReadElementValue<int>();
				return true;
			case "Year":
				this.year = reader.ReadElementValue<int>();
				return true;
			}
			return false;
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service"></param>
		// Token: 0x06001858 RID: 6232 RVA: 0x00042B48 File Offset: 0x00041B48
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			foreach (string text in jsonProperty.Keys)
			{
				string text2;
				switch (text2 = text)
				{
				case "Bias":
					this.delta = TimeSpan.FromMinutes((double)jsonProperty.ReadAsInt(text));
					break;
				case "Time":
					this.timeOfDay = TimeSpan.Parse(jsonProperty.ReadAsString(text));
					break;
				case "DayOrder":
					this.dayOrder = jsonProperty.ReadAsInt(text);
					break;
				case "DayOfWeek":
					this.dayOfTheWeek = jsonProperty.ReadEnumValue<DayOfTheWeek>(text);
					break;
				case "Month":
					this.month = jsonProperty.ReadAsInt(text);
					break;
				case "Year":
					this.year = jsonProperty.ReadAsInt(text);
					break;
				}
			}
		}

		/// <summary>
		/// Writes the elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001859 RID: 6233 RVA: 0x00042CA4 File Offset: 0x00041CA4
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteElementValue(XmlNamespace.Types, "Bias", (int)this.delta.TotalMinutes);
			writer.WriteElementValue(XmlNamespace.Types, "Time", EwsUtilities.TimeSpanToXSTime(this.timeOfDay));
			writer.WriteElementValue(XmlNamespace.Types, "DayOrder", this.dayOrder);
			writer.WriteElementValue(XmlNamespace.Types, "Month", this.month);
			if (this.Year == 0)
			{
				writer.WriteElementValue(XmlNamespace.Types, "DayOfWeek", this.dayOfTheWeek);
			}
			if (this.Year != 0)
			{
				writer.WriteElementValue(XmlNamespace.Types, "Year", this.Year);
			}
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service"></param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x0600185A RID: 6234 RVA: 0x00042D54 File Offset: 0x00041D54
		internal override object InternalToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("Bias", (int)this.delta.TotalMinutes);
			jsonObject.Add("Time", EwsUtilities.TimeSpanToXSTime(this.timeOfDay));
			jsonObject.Add("DayOrder", this.dayOrder);
			jsonObject.Add("Month", this.month);
			if (this.Year == 0)
			{
				jsonObject.Add("DayOfWeek", this.dayOfTheWeek);
			}
			if (this.Year != 0)
			{
				jsonObject.Add("Year", this.Year);
			}
			return jsonObject;
		}

		/// <summary>
		/// Gets if current time presents DST transition time
		/// </summary>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x00042DEE File Offset: 0x00041DEE
		internal bool HasTransitionTime
		{
			get
			{
				return this.month >= 1 && this.month <= 12;
			}
		}

		/// <summary>
		/// Gets or sets the delta.
		/// </summary>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x00042E08 File Offset: 0x00041E08
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x00042E10 File Offset: 0x00041E10
		internal TimeSpan Delta
		{
			get
			{
				return this.delta;
			}
			set
			{
				this.delta = value;
			}
		}

		/// <summary>
		/// Gets or sets the time of day.
		/// </summary>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x00042E19 File Offset: 0x00041E19
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x00042E21 File Offset: 0x00041E21
		internal TimeSpan TimeOfDay
		{
			get
			{
				return this.timeOfDay;
			}
			set
			{
				this.timeOfDay = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that represents:
		/// - The day of the month when Year is non zero,
		/// - The index of the week in the month if Year is equal to zero.
		/// </summary>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x00042E2A File Offset: 0x00041E2A
		// (set) Token: 0x06001861 RID: 6241 RVA: 0x00042E32 File Offset: 0x00041E32
		internal int DayOrder
		{
			get
			{
				return this.dayOrder;
			}
			set
			{
				this.dayOrder = value;
			}
		}

		/// <summary>
		/// Gets or sets the month.
		/// </summary>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x00042E3B File Offset: 0x00041E3B
		// (set) Token: 0x06001863 RID: 6243 RVA: 0x00042E43 File Offset: 0x00041E43
		internal int Month
		{
			get
			{
				return this.month;
			}
			set
			{
				this.month = value;
			}
		}

		/// <summary>
		/// Gets or sets the day of the week.
		/// </summary>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x00042E4C File Offset: 0x00041E4C
		// (set) Token: 0x06001865 RID: 6245 RVA: 0x00042E54 File Offset: 0x00041E54
		internal DayOfTheWeek DayOfTheWeek
		{
			get
			{
				return this.dayOfTheWeek;
			}
			set
			{
				this.dayOfTheWeek = value;
			}
		}

		/// <summary>
		/// Gets or sets the year. If Year is 0, the time change occurs every year according to a recurring pattern;
		/// otherwise, the time change occurs at the date specified by Day, Month, Year.
		/// </summary>
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x00042E5D File Offset: 0x00041E5D
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x00042E65 File Offset: 0x00041E65
		internal int Year
		{
			get
			{
				return this.year;
			}
			set
			{
				this.year = value;
			}
		}

		// Token: 0x040013B6 RID: 5046
		private TimeSpan delta;

		// Token: 0x040013B7 RID: 5047
		private int year;

		// Token: 0x040013B8 RID: 5048
		private int month;

		// Token: 0x040013B9 RID: 5049
		private int dayOrder;

		// Token: 0x040013BA RID: 5050
		private DayOfTheWeek dayOfTheWeek;

		// Token: 0x040013BB RID: 5051
		private TimeSpan timeOfDay;
	}
}
