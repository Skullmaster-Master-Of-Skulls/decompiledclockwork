using System;
using System.Collections.Specialized;
using System.Text;

namespace System.Configuration
{
	/// <summary>Represents a collection of string elements separated by commas. This class cannot be inherited.</summary>
	// Token: 0x0200008F RID: 143
	public sealed class CommaDelimitedStringCollection : StringCollection
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> class.</summary>
		// Token: 0x060005D6 RID: 1494 RVA: 0x0001C5FE File Offset: 0x0001A7FE
		public CommaDelimitedStringCollection()
		{
			this._ReadOnly = false;
			this._Modified = false;
			this._OriginalString = this.ToString();
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001C620 File Offset: 0x0001A820
		internal void FromString(string list)
		{
			char[] array = new char[] { ',' };
			if (list != null)
			{
				string[] array2 = list.Split(array);
				foreach (string text in array2)
				{
					string text2 = text.Trim();
					if (text2.Length != 0)
					{
						this.Add(text.Trim());
					}
				}
			}
			this._OriginalString = this.ToString();
			this._ReadOnly = false;
			this._Modified = false;
		}

		/// <summary>Returns a string representation of the object.</summary>
		/// <returns>A string representation of the object.</returns>
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001C694 File Offset: 0x0001A894
		public override string ToString()
		{
			string text = null;
			if (base.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text2 in this)
				{
					this.ThrowIfContainsDelimiter(text2);
					stringBuilder.Append(text2.Trim());
					stringBuilder.Append(',');
				}
				text = stringBuilder.ToString();
				if (text.Length > 0)
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (text.Length == 0)
				{
					text = null;
				}
			}
			return text;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001C738 File Offset: 0x0001A938
		private void ThrowIfReadOnly()
		{
			if (this.IsReadOnly)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_read_only"));
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0001C752 File Offset: 0x0001A952
		private void ThrowIfContainsDelimiter(string value)
		{
			if (value.Contains(","))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_value_cannot_contain", new object[] { "," }));
			}
		}

		/// <summary>Sets the collection object to read-only.</summary>
		// Token: 0x060005DB RID: 1499 RVA: 0x0001C77F File Offset: 0x0001A97F
		public void SetReadOnly()
		{
			this._ReadOnly = true;
		}

		/// <summary>Gets a value that specifies whether the collection has been modified.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> has been modified; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001C788 File Offset: 0x0001A988
		public bool IsModified
		{
			get
			{
				return this._Modified || this.ToString() != this._OriginalString;
			}
		}

		/// <summary>Gets a value indicating whether the collection object is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the specified string element in the <see cref="T:System.Configuration.CommaDelimitedStringCollection" /> is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001C7A5 File Offset: 0x0001A9A5
		public new bool IsReadOnly
		{
			get
			{
				return this._ReadOnly;
			}
		}

		/// <summary>Gets or sets a string element in the collection based on the index.</summary>
		/// <param name="index">The index of the string element in the collection.</param>
		/// <returns>A string element in the collection.</returns>
		// Token: 0x170001E1 RID: 481
		public new string this[int index]
		{
			get
			{
				return base[index];
			}
			set
			{
				this.ThrowIfReadOnly();
				this.ThrowIfContainsDelimiter(value);
				this._Modified = true;
				base[index] = value.Trim();
			}
		}

		/// <summary>Adds a string to the comma-delimited collection.</summary>
		/// <param name="value">A string value.</param>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001C7D9 File Offset: 0x0001A9D9
		public new void Add(string value)
		{
			this.ThrowIfReadOnly();
			this.ThrowIfContainsDelimiter(value);
			this._Modified = true;
			base.Add(value.Trim());
		}

		/// <summary>Adds all the strings in a string array to the collection.</summary>
		/// <param name="range">An array of strings to add to the collection.</param>
		// Token: 0x060005E1 RID: 1505 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public new void AddRange(string[] range)
		{
			this.ThrowIfReadOnly();
			this._Modified = true;
			foreach (string text in range)
			{
				this.ThrowIfContainsDelimiter(text);
				base.Add(text.Trim());
			}
		}

		/// <summary>Clears the collection.</summary>
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001C83E File Offset: 0x0001AA3E
		public new void Clear()
		{
			this.ThrowIfReadOnly();
			this._Modified = true;
			base.Clear();
		}

		/// <summary>Adds a string element to the collection at the specified index.</summary>
		/// <param name="index">The index in the collection at which the new element will be added.</param>
		/// <param name="value">The value of the new element to add to the collection.</param>
		// Token: 0x060005E3 RID: 1507 RVA: 0x0001C853 File Offset: 0x0001AA53
		public new void Insert(int index, string value)
		{
			this.ThrowIfReadOnly();
			this.ThrowIfContainsDelimiter(value);
			this._Modified = true;
			base.Insert(index, value.Trim());
		}

		/// <summary>Removes a string element from the collection.</summary>
		/// <param name="value">The string to remove.</param>
		// Token: 0x060005E4 RID: 1508 RVA: 0x0001C876 File Offset: 0x0001AA76
		public new void Remove(string value)
		{
			this.ThrowIfReadOnly();
			this.ThrowIfContainsDelimiter(value);
			this._Modified = true;
			base.Remove(value.Trim());
		}

		/// <summary>Creates a copy of the collection.</summary>
		/// <returns>A copy of the <see cref="T:System.Configuration.CommaDelimitedStringCollection" />.</returns>
		// Token: 0x060005E5 RID: 1509 RVA: 0x0001C898 File Offset: 0x0001AA98
		public CommaDelimitedStringCollection Clone()
		{
			CommaDelimitedStringCollection commaDelimitedStringCollection = new CommaDelimitedStringCollection();
			foreach (string text in this)
			{
				commaDelimitedStringCollection.Add(text);
			}
			commaDelimitedStringCollection._Modified = false;
			commaDelimitedStringCollection._ReadOnly = this._ReadOnly;
			commaDelimitedStringCollection._OriginalString = this._OriginalString;
			return commaDelimitedStringCollection;
		}

		// Token: 0x04000348 RID: 840
		private bool _Modified;

		// Token: 0x04000349 RID: 841
		private bool _ReadOnly;

		// Token: 0x0400034A RID: 842
		private string _OriginalString;
	}
}
