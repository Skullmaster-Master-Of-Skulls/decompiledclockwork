using System;

namespace System.Web.Caching
{
	/// <summary>Represents a single HTTP header that is included in a response from the output cache.</summary>
	// Token: 0x02000882 RID: 2178
	[Serializable]
	public sealed class HeaderElement
	{
		/// <summary>Gets the name of an HTTP header that is in the output cache.</summary>
		/// <returns>The name of the HTTP header. </returns>
		// Token: 0x17001CB2 RID: 7346
		// (get) Token: 0x0600668E RID: 26254 RVA: 0x0016937A File Offset: 0x0016757A
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>Gets the value of an HTTP header that is in the output cache.</summary>
		/// <returns>The value of the HTTP header.</returns>
		// Token: 0x17001CB3 RID: 7347
		// (get) Token: 0x0600668F RID: 26255 RVA: 0x00169382 File Offset: 0x00167582
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06006690 RID: 26256 RVA: 0x000030B5 File Offset: 0x000012B5
		private HeaderElement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.HeaderElement" /> class. </summary>
		/// <param name="name">The name of the HTTP header.</param>
		/// <param name="value">The value of the HTTP header.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="name" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="value" /> is <see langword="null" />. </exception>
		// Token: 0x06006691 RID: 26257 RVA: 0x0016938A File Offset: 0x0016758A
		public HeaderElement(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._name = name;
			this._value = value;
		}

		// Token: 0x040034E6 RID: 13542
		private string _name;

		// Token: 0x040034E7 RID: 13543
		private string _value;
	}
}
