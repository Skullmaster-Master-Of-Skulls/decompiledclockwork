using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a set of query parameters that can be passed to a personalization provider using the various get and find methods. This class cannot be inherited.</summary>
	// Token: 0x02000560 RID: 1376
	[Serializable]
	public sealed class PersonalizationStateQuery
	{
		// Token: 0x060045DF RID: 17887 RVA: 0x000E6348 File Offset: 0x000E4548
		static PersonalizationStateQuery()
		{
			PersonalizationStateQuery._knownPropertyTypeMappings["PathToMatch"] = typeof(string);
			PersonalizationStateQuery._knownPropertyTypeMappings["UserInactiveSinceDate"] = typeof(DateTime);
			PersonalizationStateQuery._knownPropertyTypeMappings["UsernameToMatch"] = typeof(string);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> class. </summary>
		// Token: 0x060045E0 RID: 17888 RVA: 0x000E63AF File Offset: 0x000E45AF
		public PersonalizationStateQuery()
		{
			this._data = new HybridDictionary(true);
			this._data["UserInactiveSinceDate"] = PersonalizationAdministration.DefaultInactiveSinceDate;
		}

		/// <summary>Gets or sets the path to be used for a query.</summary>
		/// <returns>The path to be used for a query.</returns>
		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060045E1 RID: 17889 RVA: 0x000E63DD File Offset: 0x000E45DD
		// (set) Token: 0x060045E2 RID: 17890 RVA: 0x000E63EF File Offset: 0x000E45EF
		public string PathToMatch
		{
			get
			{
				return (string)this["PathToMatch"];
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				this._data["PathToMatch"] = value;
			}
		}

		/// <summary>Gets or sets the last active date used in a query.</summary>
		/// <returns>The last active date to be used in a query.</returns>
		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x060045E3 RID: 17891 RVA: 0x000E6410 File Offset: 0x000E4610
		// (set) Token: 0x060045E4 RID: 17892 RVA: 0x000E642F File Offset: 0x000E462F
		public DateTime UserInactiveSinceDate
		{
			get
			{
				object obj = this["UserInactiveSinceDate"];
				return (DateTime)obj;
			}
			set
			{
				this._data["UserInactiveSinceDate"] = value;
			}
		}

		/// <summary>Gets or sets the user name in a query.</summary>
		/// <returns>The user name to be used in a query.</returns>
		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x000E6447 File Offset: 0x000E4647
		// (set) Token: 0x060045E6 RID: 17894 RVA: 0x000E6459 File Offset: 0x000E4659
		public string UsernameToMatch
		{
			get
			{
				return (string)this["UsernameToMatch"];
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				this._data["UsernameToMatch"] = value;
			}
		}

		/// <summary>Gets or sets the value of the query parameter.</summary>
		/// <param name="queryKey">A case-insensitive query string. The value should be one of the following: "PathToMatch", "UserInactiveSinceDate", or "UsernameToMatch".</param>
		/// <returns>The value of the query parameter indicated by the <paramref name="queryKey" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="queryKey" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="queryKey" /> is an empty string ("").- or -When trimmed, <paramref name="queryKey" /> results in an empty string. - or -A value provided for one of the three properties on <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationStateQuery" /> was of the wrong type.</exception>
		// Token: 0x17001499 RID: 5273
		public object this[string queryKey]
		{
			get
			{
				queryKey = StringUtil.CheckAndTrimString(queryKey, "queryKey");
				return this._data[queryKey];
			}
			set
			{
				queryKey = StringUtil.CheckAndTrimString(queryKey, "queryKey");
				if (PersonalizationStateQuery._knownPropertyTypeMappings.ContainsKey(queryKey))
				{
					Type type = PersonalizationStateQuery._knownPropertyTypeMappings[queryKey];
					if ((value == null && type.IsValueType) || (value != null && !type.IsAssignableFrom(value.GetType())))
					{
						throw new ArgumentException(SR.GetString("PersonalizationStateQuery_IncorrectValueType", new object[] { queryKey, type.FullName }));
					}
				}
				this._data[queryKey] = value;
			}
		}

		// Token: 0x04002681 RID: 9857
		private static readonly Dictionary<string, Type> _knownPropertyTypeMappings = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002682 RID: 9858
		private HybridDictionary _data;
	}
}
