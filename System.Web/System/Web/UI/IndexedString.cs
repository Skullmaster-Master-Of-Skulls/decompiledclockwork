using System;

namespace System.Web.UI
{
	/// <summary>Provides a utility string class that is used by the <see cref="T:System.Web.UI.ObjectStateFormatter" /> class to optimize object graph serialization. This class cannot be inherited.</summary>
	// Token: 0x020002AC RID: 684
	[Serializable]
	public sealed class IndexedString
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.IndexedString" /> class. </summary>
		/// <param name="s">The string.</param>
		/// <exception cref="T:System.ArgumentNullException">The string parameter passed to the constructor is <see langword="null" /> or <see cref="F:System.String.Empty" />.</exception>
		// Token: 0x06001FA2 RID: 8098 RVA: 0x00065403 File Offset: 0x00063603
		public IndexedString(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentNullException("s");
			}
			this._value = s;
		}

		/// <summary>Gets the string associated with the <see cref="T:System.Web.UI.IndexedString" /> object.</summary>
		/// <returns>An initialized string.</returns>
		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001FA3 RID: 8099 RVA: 0x00065425 File Offset: 0x00063625
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001AB4 RID: 6836
		private string _value;
	}
}
