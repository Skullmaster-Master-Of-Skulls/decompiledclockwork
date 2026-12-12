using System;
using System.Configuration;
using System.Globalization;
using System.Security.Principal;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.AuthorizationRule" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006A1 RID: 1697
	[ConfigurationCollection(typeof(AuthorizationRule), AddItemName = "allow,deny", CollectionType = ConfigurationElementCollectionType.BasicMapAlternate)]
	public sealed class AuthorizationRuleCollection : ConfigurationElementCollection
	{
		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x0600518A RID: 20874 RVA: 0x001187D0 File Offset: 0x001169D0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthorizationRuleCollection._properties;
			}
		}

		/// <summary>Gets or sets an item in this collection.</summary>
		/// <param name="index">
		///       <see cref="T:System.Web.Configuration.AuthorizationRule" /> collection index</param>
		/// <returns>The <see cref="T:System.Web.Configuration.AuthorizationRule" /> at the specified index.</returns>
		// Token: 0x17001766 RID: 5990
		public AuthorizationRule this[int index]
		{
			get
			{
				return (AuthorizationRule)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x001187E5 File Offset: 0x001169E5
		protected override ConfigurationElement CreateNewElement()
		{
			return new AuthorizationRule();
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x001187EC File Offset: 0x001169EC
		protected override ConfigurationElement CreateNewElement(string elementName)
		{
			AuthorizationRule authorizationRule = new AuthorizationRule();
			string text = elementName.ToLower(CultureInfo.InvariantCulture);
			if (!(text == "allow"))
			{
				if (text == "deny")
				{
					authorizationRule.Action = AuthorizationRuleAction.Deny;
				}
			}
			else
			{
				authorizationRule.Action = AuthorizationRuleAction.Allow;
			}
			return authorizationRule;
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x00118838 File Offset: 0x00116A38
		protected override object GetElementKey(ConfigurationElement element)
		{
			AuthorizationRule authorizationRule = (AuthorizationRule)element;
			return authorizationRule._ActionString;
		}

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x06005190 RID: 20880 RVA: 0x0002871A File Offset: 0x0002691A
		protected override string ElementName
		{
			get
			{
				return string.Empty;
			}
		}

		/// <summary>Gets the type of this <see cref="T:System.Web.Configuration.AuthorizationRuleCollection" />.</summary>
		/// <returns>A value from the <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> enumeration representing the type of this collection.</returns>
		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06005191 RID: 20881 RVA: 0x00118852 File Offset: 0x00116A52
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMapAlternate;
			}
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x00118858 File Offset: 0x00116A58
		protected override bool IsElementName(string elementname)
		{
			bool flag = false;
			string text = elementname.ToLower(CultureInfo.InvariantCulture);
			if (text == "allow" || text == "deny")
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x00118890 File Offset: 0x00116A90
		internal bool IsUserAllowed(IPrincipal user, string verb)
		{
			if (user == null)
			{
				return false;
			}
			if (!this._fCheckForCommonCasesDone)
			{
				this.DoCheckForCommonCases();
				this._fCheckForCommonCasesDone = true;
			}
			if (!user.Identity.IsAuthenticated && this._iAnonymousAllowed != 0)
			{
				return this._iAnonymousAllowed > 0;
			}
			if (this._iAllUsersAllowed != 0)
			{
				return this._iAllUsersAllowed > 0;
			}
			foreach (object obj in this)
			{
				AuthorizationRule authorizationRule = (AuthorizationRule)obj;
				int num = authorizationRule.IsUserAllowed(user, verb);
				if (num != 0)
				{
					return num > 0;
				}
			}
			return false;
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x00118944 File Offset: 0x00116B44
		private void DoCheckForCommonCases()
		{
			bool flag = true;
			bool flag2 = false;
			bool flag3 = false;
			foreach (object obj in this)
			{
				AuthorizationRule authorizationRule = (AuthorizationRule)obj;
				if (authorizationRule.Everyone)
				{
					if (!flag2 && authorizationRule.Action == AuthorizationRuleAction.Deny)
					{
						this._iAllUsersAllowed = -1;
					}
					if (!flag3 && authorizationRule.Action == AuthorizationRuleAction.Allow)
					{
						this._iAllUsersAllowed = 1;
					}
					break;
				}
				if (flag && authorizationRule.IncludesAnonymous)
				{
					if (!flag2 && authorizationRule.Action == AuthorizationRuleAction.Deny)
					{
						this._iAnonymousAllowed = -1;
					}
					if (!flag3 && authorizationRule.Action == AuthorizationRuleAction.Allow)
					{
						this._iAnonymousAllowed = 1;
					}
					flag = false;
				}
				if (!flag2 && authorizationRule.Action == AuthorizationRuleAction.Allow)
				{
					flag2 = true;
				}
				if (!flag3 && authorizationRule.Action == AuthorizationRuleAction.Deny)
				{
					flag3 = true;
				}
				if (!flag && flag2 && flag3)
				{
					break;
				}
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.AuthorizationRule" /> object to the collection.</summary>
		/// <param name="rule">The <see cref="T:System.Web.Configuration.AuthorizationRule" /> object to add to the collection. </param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The <see cref="T:System.Web.Configuration.AuthorizationRule" /> object already exists in the collection, or the collection is read-only.</exception>
		// Token: 0x06005195 RID: 20885 RVA: 0x00118A34 File Offset: 0x00116C34
		public void Add(AuthorizationRule rule)
		{
			this.BaseAdd(-1, rule);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.AuthorizationRule" /> objects from the collection.</summary>
		// Token: 0x06005196 RID: 20886 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.AuthorizationRule" /> at the specified index.</summary>
		/// <param name="index">The <see cref="T:System.Web.Configuration.AuthorizationRule" /> index. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.AuthorizationRule" /> at the specified index.</returns>
		// Token: 0x06005197 RID: 20887 RVA: 0x001187D7 File Offset: 0x001169D7
		public AuthorizationRule Get(int index)
		{
			return (AuthorizationRule)base.BaseGet(index);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.AuthorizationRule" /> object from the collection at the specified index.</summary>
		/// <param name="index">The index location of the <see cref="T:System.Web.Configuration.AuthorizationRule" /> to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">There is no <see cref="T:System.Web.Configuration.AuthorizationRule" /> object with the specified index in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x06005198 RID: 20888 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.AuthorizationRule" /> object to the collection at the specified index.</summary>
		/// <param name="index">The index location at which to add the specified <see cref="T:System.Web.Configuration.AuthorizationRuleCollection" /> object. </param>
		/// <param name="rule">The <see cref="T:System.Web.Configuration.AuthorizationRule" /> object to be added.</param>
		// Token: 0x06005199 RID: 20889 RVA: 0x00118A3E File Offset: 0x00116C3E
		public void Set(int index, AuthorizationRule rule)
		{
			this.BaseAdd(index, rule);
		}

		/// <summary>Gets the collection index of the specified <see cref="T:System.Web.Configuration.AuthorizationRule" /> object.</summary>
		/// <param name="rule">The <see cref="T:System.Web.Configuration.AuthorizationRule" /> object whose index is returned.</param>
		/// <returns>The index of the specified <see cref="T:System.Web.Configuration.AuthorizationRule" /> object.</returns>
		// Token: 0x0600519A RID: 20890 RVA: 0x00118A48 File Offset: 0x00116C48
		public int IndexOf(AuthorizationRule rule)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (object.Equals(this.Get(i), rule))
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.AuthorizationRule" /> object from the collection.</summary>
		/// <param name="rule">The <see cref="T:System.Web.Configuration.AuthorizationRule" />  object to remove.</param>
		/// <exception cref="T:System.Configuration.ConfigurationException">The passed <see cref="T:System.Web.Configuration.AuthorizationRule" /> object does not exist in the collection, the element has already been removed, or the collection is read-only.</exception>
		// Token: 0x0600519B RID: 20891 RVA: 0x00118A78 File Offset: 0x00116C78
		public void Remove(AuthorizationRule rule)
		{
			int num = this.IndexOf(rule);
			if (num >= 0)
			{
				base.BaseRemoveAt(num);
			}
		}

		// Token: 0x04002B26 RID: 11046
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002B27 RID: 11047
		private int _iAllUsersAllowed;

		// Token: 0x04002B28 RID: 11048
		private int _iAnonymousAllowed;

		// Token: 0x04002B29 RID: 11049
		private bool _fCheckForCommonCasesDone;
	}
}
