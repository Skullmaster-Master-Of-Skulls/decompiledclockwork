using System;
using System.ComponentModel;

namespace System.Configuration.Install
{
	/// <summary>Specifies an installer that copies properties from a component to use at install time.</summary>
	// Token: 0x0200000B RID: 11
	public abstract class ComponentInstaller : Installer
	{
		/// <summary>When overridden in a derived class, copies all the properties that are required at install time from the specified component.</summary>
		/// <param name="component">The component to copy from.</param>
		// Token: 0x0600003F RID: 63
		public abstract void CopyFromComponent(IComponent component);

		/// <summary>Determines if the specified installer installs the same object as this installer.</summary>
		/// <param name="otherInstaller">The installer to compare.</param>
		/// <returns>
		///   <see langword="true" /> if this installer and the installer specified by the <paramref name="otherInstaller" /> parameter install the same object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000040 RID: 64 RVA: 0x000036AC File Offset: 0x000018AC
		public virtual bool IsEquivalentInstaller(ComponentInstaller otherInstaller)
		{
			return false;
		}
	}
}
