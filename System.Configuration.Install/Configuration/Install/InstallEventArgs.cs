using System;
using System.Collections;

namespace System.Configuration.Install
{
	/// <summary>Provides data for the events: <see cref="E:System.Configuration.Install.Installer.BeforeInstall" />, <see cref="E:System.Configuration.Install.Installer.AfterInstall" />, <see cref="E:System.Configuration.Install.Installer.Committing" />, <see cref="E:System.Configuration.Install.Installer.Committed" />, <see cref="E:System.Configuration.Install.Installer.BeforeRollback" />, <see cref="E:System.Configuration.Install.Installer.AfterRollback" />, <see cref="E:System.Configuration.Install.Installer.BeforeUninstall" />, <see cref="E:System.Configuration.Install.Installer.AfterUninstall" />.</summary>
	// Token: 0x02000011 RID: 17
	public class InstallEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Install.InstallEventArgs" /> class, and leaves the <see cref="P:System.Configuration.Install.InstallEventArgs.SavedState" /> property empty.</summary>
		// Token: 0x06000081 RID: 129 RVA: 0x000048AE File Offset: 0x00002AAE
		public InstallEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.Install.InstallEventArgs" /> class, and specifies the value for the <see cref="P:System.Configuration.Install.InstallEventArgs.SavedState" /> property.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that represents the current state of the installation.</param>
		// Token: 0x06000082 RID: 130 RVA: 0x000048B6 File Offset: 0x00002AB6
		public InstallEventArgs(IDictionary savedState)
		{
			this.savedState = savedState;
		}

		/// <summary>Gets an <see cref="T:System.Collections.IDictionary" /> that represents the current state of the installation.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> that represents the current state of the installation.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000048C5 File Offset: 0x00002AC5
		public IDictionary SavedState
		{
			get
			{
				return this.savedState;
			}
		}

		// Token: 0x040000C3 RID: 195
		private IDictionary savedState;
	}
}
