using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Data.Common
{
	/// <summary>Associates a security action with a custom security attribute.</summary>
	// Token: 0x020002EE RID: 750
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public abstract class DBDataPermissionAttribute : CodeAccessSecurityAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Common.DBDataPermissionAttribute" />.</summary>
		/// <param name="action">One of the security action values representing an action that can be performed by declarative security.</param>
		// Token: 0x06002FB8 RID: 12216 RVA: 0x0012DA1C File Offset: 0x0012CE1C
		protected DBDataPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		/// <summary>Gets or sets a value indicating whether a blank password is allowed.</summary>
		/// <returns>
		///   <see langword="true" /> if a blank password is allowed; otherwise <see langword="false" />.</returns>
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x0012DA30 File Offset: 0x0012CE30
		// (set) Token: 0x06002FBA RID: 12218 RVA: 0x0012DA44 File Offset: 0x0012CE44
		public bool AllowBlankPassword
		{
			get
			{
				return this._allowBlankPassword;
			}
			set
			{
				this._allowBlankPassword = value;
			}
		}

		/// <summary>Gets or sets a permitted connection string.</summary>
		/// <returns>A permitted connection string.</returns>
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x0012DA58 File Offset: 0x0012CE58
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x0012DA78 File Offset: 0x0012CE78
		public string ConnectionString
		{
			get
			{
				string connectionString = this._connectionString;
				if (connectionString == null)
				{
					return string.Empty;
				}
				return connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		/// <summary>Identifies whether the list of connection string parameters identified by the <see cref="P:System.Data.Common.DBDataPermissionAttribute.KeyRestrictions" /> property are the only connection string parameters allowed.</summary>
		/// <returns>One of the <see cref="T:System.Data.KeyRestrictionBehavior" /> values.</returns>
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x0012DA8C File Offset: 0x0012CE8C
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x0012DAA0 File Offset: 0x0012CEA0
		public KeyRestrictionBehavior KeyRestrictionBehavior
		{
			get
			{
				return this._behavior;
			}
			set
			{
				if (value <= KeyRestrictionBehavior.PreventUsage)
				{
					this._behavior = value;
					return;
				}
				throw ADP.InvalidKeyRestrictionBehavior(value);
			}
		}

		/// <summary>Gets or sets connection string parameters that are allowed or disallowed.</summary>
		/// <returns>One or more connection string parameters that are allowed or disallowed.</returns>
		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x0012DAC0 File Offset: 0x0012CEC0
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x0012DAE0 File Offset: 0x0012CEE0
		public string KeyRestrictions
		{
			get
			{
				string restrictions = this._restrictions;
				if (restrictions == null)
				{
					return ADP.StrEmpty;
				}
				return restrictions;
			}
			set
			{
				this._restrictions = value;
			}
		}

		/// <summary>Identifies whether the attribute should serialize the connection string.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute should serialize the connection string; otherwise <see langword="false" />.</returns>
		// Token: 0x06002FC1 RID: 12225 RVA: 0x0012DAF4 File Offset: 0x0012CEF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeConnectionString()
		{
			return this._connectionString != null;
		}

		/// <summary>Identifies whether the attribute should serialize the set of key restrictions.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute should serialize the set of key restrictions; otherwise <see langword="false" />.</returns>
		// Token: 0x06002FC2 RID: 12226 RVA: 0x0012DB0C File Offset: 0x0012CF0C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyRestrictions()
		{
			return this._restrictions != null;
		}

		// Token: 0x04001D28 RID: 7464
		private bool _allowBlankPassword;

		// Token: 0x04001D29 RID: 7465
		private string _connectionString;

		// Token: 0x04001D2A RID: 7466
		private string _restrictions;

		// Token: 0x04001D2B RID: 7467
		private KeyRestrictionBehavior _behavior;
	}
}
