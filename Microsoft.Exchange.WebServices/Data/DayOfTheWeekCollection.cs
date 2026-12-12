using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of DayOfTheWeek values.
	/// </summary>
	// Token: 0x020000AD RID: 173
	public sealed class DayOfTheWeekCollection : ComplexProperty, IEnumerable<DayOfTheWeek>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DayOfTheWeekCollection" /> class.
		/// </summary>
		// Token: 0x060007B3 RID: 1971 RVA: 0x0001A5D4 File Offset: 0x000195D4
		internal DayOfTheWeekCollection()
		{
		}

		/// <summary>
		/// Convert to string.
		/// </summary>
		/// <param name="separator">The separator.</param>
		/// <returns>String representation of collection.</returns>
		// Token: 0x060007B4 RID: 1972 RVA: 0x0001A5E8 File Offset: 0x000195E8
		private string ToString(string separator)
		{
			if (this.Count == 0)
			{
				return string.Empty;
			}
			string[] array = new string[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = this[i].ToString();
			}
			return string.Join(separator, array);
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x060007B5 RID: 1973 RVA: 0x0001A63C File Offset: 0x0001963C
		internal override void LoadFromXml(EwsServiceXmlReader reader, string xmlElementName)
		{
			reader.EnsureCurrentNodeIsStartElement(XmlNamespace.Types, xmlElementName);
			EwsUtilities.ParseEnumValueList<DayOfTheWeek>(this.items, reader.ReadElementValue(), new char[] { ' ' });
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service"></param>
		// Token: 0x060007B6 RID: 1974 RVA: 0x0001A66F File Offset: 0x0001966F
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			throw new InvalidOperationException();
		}

		/// <summary>
		/// Loads from json value.
		/// </summary>
		/// <param name="jsonValue">The json value.</param>
		// Token: 0x060007B7 RID: 1975 RVA: 0x0001A678 File Offset: 0x00019678
		internal void LoadFromJsonValue(string jsonValue)
		{
			EwsUtilities.ParseEnumValueList<DayOfTheWeek>(this.items, jsonValue, new char[] { ' ' });
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x060007B8 RID: 1976 RVA: 0x0001A6A0 File Offset: 0x000196A0
		internal override void WriteToXml(EwsServiceXmlWriter writer, string xmlElementName)
		{
			string text = this.ToString(" ");
			if (!string.IsNullOrEmpty(text))
			{
				writer.WriteElementValue(XmlNamespace.Types, "DaysOfWeek", text);
			}
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x060007B9 RID: 1977 RVA: 0x0001A6CE File Offset: 0x000196CE
		internal override object InternalToJson(ExchangeService service)
		{
			return this.ToString(" ");
		}

		/// <summary>
		/// Builds string representation of the collection.
		/// </summary>
		/// <returns>A comma-delimited string representing the collection.</returns>
		// Token: 0x060007BA RID: 1978 RVA: 0x0001A6DB File Offset: 0x000196DB
		public override string ToString()
		{
			return this.ToString(",");
		}

		/// <summary>
		/// Adds a day to the collection if it is not already present.
		/// </summary>
		/// <param name="dayOfTheWeek">The day to add.</param>
		// Token: 0x060007BB RID: 1979 RVA: 0x0001A6E8 File Offset: 0x000196E8
		public void Add(DayOfTheWeek dayOfTheWeek)
		{
			if (!this.items.Contains(dayOfTheWeek))
			{
				this.items.Add(dayOfTheWeek);
				this.Changed();
			}
		}

		/// <summary>
		/// Adds multiple days to the collection if they are not already present.
		/// </summary>
		/// <param name="daysOfTheWeek">The days to add.</param>
		// Token: 0x060007BC RID: 1980 RVA: 0x0001A70C File Offset: 0x0001970C
		public void AddRange(IEnumerable<DayOfTheWeek> daysOfTheWeek)
		{
			foreach (DayOfTheWeek dayOfTheWeek in daysOfTheWeek)
			{
				this.Add(dayOfTheWeek);
			}
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x060007BD RID: 1981 RVA: 0x0001A754 File Offset: 0x00019754
		public void Clear()
		{
			if (this.Count > 0)
			{
				this.items.Clear();
				this.Changed();
			}
		}

		/// <summary>
		/// Remove a specific day from the collection.
		/// </summary>
		/// <param name="dayOfTheWeek">The day to remove.</param>
		/// <returns>True if the day was removed from the collection, false otherwise.</returns>
		// Token: 0x060007BE RID: 1982 RVA: 0x0001A770 File Offset: 0x00019770
		public bool Remove(DayOfTheWeek dayOfTheWeek)
		{
			bool flag = this.items.Remove(dayOfTheWeek);
			if (flag)
			{
				this.Changed();
			}
			return flag;
		}

		/// <summary>
		/// Removes the day at a specific index.
		/// </summary>
		/// <param name="index">The index of the day to remove.</param>
		// Token: 0x060007BF RID: 1983 RVA: 0x0001A794 File Offset: 0x00019794
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", Strings.IndexIsOutOfRange);
			}
			this.items.RemoveAt(index);
			this.Changed();
		}

		/// <summary>
		/// Gets the DayOfTheWeek at a specific index in the collection.
		/// </summary>
		/// <param name="index">Index</param>
		/// <returns>DayOfTheWeek at index</returns>
		// Token: 0x170001E0 RID: 480
		public DayOfTheWeek this[int index]
		{
			get
			{
				return this.items[index];
			}
		}

		/// <summary>
		/// Gets the number of days in the collection.
		/// </summary>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0001A7D8 File Offset: 0x000197D8
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x060007C2 RID: 1986 RVA: 0x0001A7E5 File Offset: 0x000197E5
		public IEnumerator<DayOfTheWeek> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x060007C3 RID: 1987 RVA: 0x0001A7F7 File Offset: 0x000197F7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04000290 RID: 656
		private List<DayOfTheWeek> items = new List<DayOfTheWeek>();
	}
}
