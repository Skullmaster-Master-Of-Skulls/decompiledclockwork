using System;
using System.Security;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Provides a permission structure that allows methods or classes to access configuration files.</summary>
	// Token: 0x02000031 RID: 49
	[Serializable]
	public sealed class ConfigurationPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationPermission" /> class.</summary>
		/// <param name="state">The permission level to grant.</param>
		/// <exception cref="T:System.ArgumentException">The value of <paramref name="state" /> is neither <see cref="F:System.Security.Permissions.PermissionState.Unrestricted" /> nor <see cref="F:System.Security.Permissions.PermissionState.None" />.</exception>
		// Token: 0x06000246 RID: 582 RVA: 0x0001084C File Offset: 0x0000EA4C
		public ConfigurationPermission(PermissionState state)
		{
			if (state <= PermissionState.Unrestricted)
			{
				this._permissionState = state;
				return;
			}
			throw ExceptionUtil.ParameterInvalid("state");
		}

		/// <summary>Indicates whether the permission state for the <see cref="T:System.Configuration.ConfigurationPermission" /> object is the <see cref="F:System.Security.Permissions.PermissionState.Unrestricted" /> value of the <see cref="T:System.Security.Permissions.PermissionState" /> enumeration.</summary>
		/// <returns>
		///   <see langword="true" /> if the permission state for the <see cref="T:System.Configuration.ConfigurationPermission" /> is the <see cref="F:System.Security.Permissions.PermissionState.Unrestricted" /> value of <see cref="T:System.Security.Permissions.PermissionState" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000247 RID: 583 RVA: 0x0001086A File Offset: 0x0000EA6A
		public bool IsUnrestricted()
		{
			return this._permissionState == PermissionState.Unrestricted;
		}

		/// <summary>Returns a new <see cref="T:System.Configuration.ConfigurationPermission" /> object with the same permission level.</summary>
		/// <returns>A new <see cref="T:System.Configuration.ConfigurationPermission" /> with the same permission level.</returns>
		// Token: 0x06000248 RID: 584 RVA: 0x00010875 File Offset: 0x0000EA75
		public override IPermission Copy()
		{
			return new ConfigurationPermission(this._permissionState);
		}

		/// <summary>Returns the logical union of the <see cref="T:System.Configuration.ConfigurationPermission" /> object and an object that implements the <see cref="T:System.Security.IPermission" /> interface.</summary>
		/// <param name="target">The object to perform the union with.</param>
		/// <returns>The logical union of the <see cref="T:System.Configuration.ConfigurationPermission" /> and an object that implements <see cref="T:System.Security.IPermission" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="target" /> is not typed as <see cref="T:System.Configuration.ConfigurationPermission" />.</exception>
		// Token: 0x06000249 RID: 585 RVA: 0x00010884 File Offset: 0x0000EA84
		public override IPermission Union(IPermission target)
		{
			if (target == null)
			{
				return this.Copy();
			}
			if (target.GetType() != typeof(ConfigurationPermission))
			{
				throw ExceptionUtil.ParameterInvalid("target");
			}
			if (this._permissionState == PermissionState.Unrestricted)
			{
				return new ConfigurationPermission(PermissionState.Unrestricted);
			}
			ConfigurationPermission configurationPermission = (ConfigurationPermission)target;
			return new ConfigurationPermission(configurationPermission._permissionState);
		}

		/// <summary>Returns the logical intersection between the <see cref="T:System.Configuration.ConfigurationPermission" /> object and a given object that implements the <see cref="T:System.Security.IPermission" /> interface.</summary>
		/// <param name="target">The object containing the permissions to perform the intersection with.</param>
		/// <returns>The logical intersection between the <see cref="T:System.Configuration.ConfigurationPermission" /> and a given object that implements <see cref="T:System.Security.IPermission" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="target" /> is not typed as <see cref="T:System.Configuration.ConfigurationPermission" />.</exception>
		// Token: 0x0600024A RID: 586 RVA: 0x000108E0 File Offset: 0x0000EAE0
		public override IPermission Intersect(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			if (target.GetType() != typeof(ConfigurationPermission))
			{
				throw ExceptionUtil.ParameterInvalid("target");
			}
			if (this._permissionState == PermissionState.None)
			{
				return new ConfigurationPermission(PermissionState.None);
			}
			ConfigurationPermission configurationPermission = (ConfigurationPermission)target;
			return new ConfigurationPermission(configurationPermission._permissionState);
		}

		/// <summary>Compares the <see cref="T:System.Configuration.ConfigurationPermission" /> object with an object implementing the <see cref="T:System.Security.IPermission" /> interface.</summary>
		/// <param name="target">The object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if the permission state is equal; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="target" /> is not typed as <see cref="T:System.Configuration.ConfigurationPermission" />.</exception>
		// Token: 0x0600024B RID: 587 RVA: 0x00010938 File Offset: 0x0000EB38
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return this._permissionState == PermissionState.None;
			}
			if (target.GetType() != typeof(ConfigurationPermission))
			{
				throw ExceptionUtil.ParameterInvalid("target");
			}
			ConfigurationPermission configurationPermission = (ConfigurationPermission)target;
			return this._permissionState == PermissionState.None || configurationPermission._permissionState == PermissionState.Unrestricted;
		}

		/// <summary>Reads the value of the permission state from XML.</summary>
		/// <param name="securityElement">The configuration element from which the permission state is read.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="securityElement" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see langword="unrestricted" /> attribute for the given <paramref name="securityElement" /> is neither <see langword="true" /> nor <see langword="false" />.
		/// -or-
		/// The <see cref="P:System.Security.SecurityElement.Tag" /> for the given <paramref name="securityElement" /> does not equal "IPermission".
		/// -or-
		/// The <see langword="class" /> attribute of the given <paramref name="securityElement " /> is <see langword="null" /> or is not the type name for <see cref="T:System.Configuration.ConfigurationPermission" />.
		/// -or-
		/// The <see langword="version" /> attribute for the given <paramref name="securityElement" /> does not equal 1.</exception>
		// Token: 0x0600024C RID: 588 RVA: 0x00010990 File Offset: 0x0000EB90
		public override void FromXml(SecurityElement securityElement)
		{
			if (securityElement == null)
			{
				throw new ArgumentNullException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "securityElement" }));
			}
			if (!securityElement.Tag.Equals("IPermission"))
			{
				throw new ArgumentException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "securityElement" }));
			}
			string text = securityElement.Attribute("class");
			if (text == null)
			{
				throw new ArgumentException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "securityElement" }));
			}
			if (text.IndexOf(base.GetType().FullName, StringComparison.Ordinal) < 0)
			{
				throw new ArgumentException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "securityElement" }));
			}
			string text2 = securityElement.Attribute("version");
			if (text2 != "1")
			{
				throw new ArgumentException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "version" }));
			}
			string text3 = securityElement.Attribute("Unrestricted");
			if (text3 == null)
			{
				this._permissionState = PermissionState.None;
				return;
			}
			if (text3 == "true")
			{
				this._permissionState = PermissionState.Unrestricted;
				return;
			}
			if (!(text3 == "false"))
			{
				throw new ArgumentException(SR.GetString("ConfigurationPermissionBadXml", new object[] { "Unrestricted" }));
			}
			this._permissionState = PermissionState.None;
		}

		/// <summary>Returns a <see cref="T:System.Security.SecurityElement" /> object with attribute values based on the current <see cref="T:System.Configuration.ConfigurationPermission" /> object.</summary>
		/// <returns>A <see cref="T:System.Security.SecurityElement" /> with attribute values based on the current <see cref="T:System.Configuration.ConfigurationPermission" />.</returns>
		// Token: 0x0600024D RID: 589 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			securityElement.AddAttribute("class", base.GetType().FullName + ", " + base.GetType().Module.Assembly.FullName.Replace('"', '\''));
			securityElement.AddAttribute("version", "1");
			if (this.IsUnrestricted())
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			return securityElement;
		}

		// Token: 0x040001E0 RID: 480
		private PermissionState _permissionState;
	}
}
