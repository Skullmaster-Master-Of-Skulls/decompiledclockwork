using System;
using System.Collections;
using System.ComponentModel;
using System.Text;

namespace System.Configuration.Install
{
	/// <summary>Provides the foundation for custom installations.</summary>
	// Token: 0x0200000E RID: 14
	[DefaultEvent("AfterInstall")]
	public class Installer : Component
	{
		/// <summary>Gets or sets information about the current installation.</summary>
		/// <returns>An <see cref="T:System.Configuration.Install.InstallContext" /> that contains information about the current installation.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003910 File Offset: 0x00001B10
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003918 File Offset: 0x00001B18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public InstallContext Context
		{
			get
			{
				return this.context;
			}
			set
			{
				this.context = value;
			}
		}

		/// <summary>Gets the help text for all the installers in the installer collection.</summary>
		/// <returns>The help text for all the installers in the installer collection, including the description of what the installer does and the command line options for the installation executable, such as the InstallUtil.exe utility, that can be passed to and understood by this installer.</returns>
		/// <exception cref="T:System.NullReferenceException">One of the installers in the installer collection specifies a null reference instead of help text. A likely cause for this exception is that a field to contain the help text is defined but not initialized.</exception>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003924 File Offset: 0x00001B24
		[ResDescription("Desc_Installer_HelpText")]
		public virtual string HelpText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.Installers.Count; i++)
				{
					string helpText = this.Installers[i].HelpText;
					if (helpText.Length > 0)
					{
						stringBuilder.Append("\r\n");
						stringBuilder.Append(helpText);
					}
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>Gets the collection of installers that this installer contains.</summary>
		/// <returns>An <see cref="T:System.Configuration.Install.InstallerCollection" /> containing the collection of installers associated with this installer.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003982 File Offset: 0x00001B82
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public InstallerCollection Installers
		{
			get
			{
				if (this.installers == null)
				{
					this.installers = new InstallerCollection(this);
				}
				return this.installers;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000039A0 File Offset: 0x00001BA0
		internal bool InstallerTreeContains(Installer target)
		{
			if (this.Installers.Contains(target))
			{
				return true;
			}
			foreach (object obj in this.Installers)
			{
				Installer installer = (Installer)obj;
				if (installer.InstallerTreeContains(target))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Gets or sets the installer containing the collection that this installer belongs to.</summary>
		/// <returns>An <see cref="T:System.Configuration.Install.Installer" /> containing the collection that this instance belongs to, or <see langword="null" /> if this instance does not belong to a collection.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003A14 File Offset: 0x00001C14
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003A1C File Offset: 0x00001C1C
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(InstallerParentConverter))]
		[ResDescription("Desc_Installer_Parent")]
		public Installer Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (value == this)
				{
					throw new InvalidOperationException(Res.GetString("InstallBadParent"));
				}
				if (value == this.parent)
				{
					return;
				}
				if (value != null && this.InstallerTreeContains(value))
				{
					throw new InvalidOperationException(Res.GetString("InstallRecursiveParent"));
				}
				if (this.parent != null)
				{
					int num = this.parent.Installers.IndexOf(this);
					if (num != -1)
					{
						this.parent.Installers.RemoveAt(num);
					}
				}
				this.parent = value;
				if (this.parent != null && !this.parent.Installers.Contains(this))
				{
					this.parent.Installers.Add(this);
				}
			}
		}

		/// <summary>Occurs after all the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property have committed their installations.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000051 RID: 81 RVA: 0x00003AC6 File Offset: 0x00001CC6
		// (remove) Token: 0x06000052 RID: 82 RVA: 0x00003ADF File Offset: 0x00001CDF
		public event InstallEventHandler Committed
		{
			add
			{
				this.afterCommitHandler = (InstallEventHandler)Delegate.Combine(this.afterCommitHandler, value);
			}
			remove
			{
				this.afterCommitHandler = (InstallEventHandler)Delegate.Remove(this.afterCommitHandler, value);
			}
		}

		/// <summary>Occurs after the <see cref="M:System.Configuration.Install.Installer.Install(System.Collections.IDictionary)" /> methods of all the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property have run.</summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000053 RID: 83 RVA: 0x00003AF8 File Offset: 0x00001CF8
		// (remove) Token: 0x06000054 RID: 84 RVA: 0x00003B11 File Offset: 0x00001D11
		public event InstallEventHandler AfterInstall
		{
			add
			{
				this.afterInstallHandler = (InstallEventHandler)Delegate.Combine(this.afterInstallHandler, value);
			}
			remove
			{
				this.afterInstallHandler = (InstallEventHandler)Delegate.Remove(this.afterInstallHandler, value);
			}
		}

		/// <summary>Occurs after the installations of all the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are rolled back.</summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000055 RID: 85 RVA: 0x00003B2A File Offset: 0x00001D2A
		// (remove) Token: 0x06000056 RID: 86 RVA: 0x00003B43 File Offset: 0x00001D43
		public event InstallEventHandler AfterRollback
		{
			add
			{
				this.afterRollbackHandler = (InstallEventHandler)Delegate.Combine(this.afterRollbackHandler, value);
			}
			remove
			{
				this.afterRollbackHandler = (InstallEventHandler)Delegate.Remove(this.afterRollbackHandler, value);
			}
		}

		/// <summary>Occurs after all the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property perform their uninstallation operations.</summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000057 RID: 87 RVA: 0x00003B5C File Offset: 0x00001D5C
		// (remove) Token: 0x06000058 RID: 88 RVA: 0x00003B75 File Offset: 0x00001D75
		public event InstallEventHandler AfterUninstall
		{
			add
			{
				this.afterUninstallHandler = (InstallEventHandler)Delegate.Combine(this.afterUninstallHandler, value);
			}
			remove
			{
				this.afterUninstallHandler = (InstallEventHandler)Delegate.Remove(this.afterUninstallHandler, value);
			}
		}

		/// <summary>Occurs before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property committ their installations.</summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000059 RID: 89 RVA: 0x00003B8E File Offset: 0x00001D8E
		// (remove) Token: 0x0600005A RID: 90 RVA: 0x00003BA7 File Offset: 0x00001DA7
		public event InstallEventHandler Committing
		{
			add
			{
				this.beforeCommitHandler = (InstallEventHandler)Delegate.Combine(this.beforeCommitHandler, value);
			}
			remove
			{
				this.beforeCommitHandler = (InstallEventHandler)Delegate.Remove(this.beforeCommitHandler, value);
			}
		}

		/// <summary>Occurs before the <see cref="M:System.Configuration.Install.Installer.Install(System.Collections.IDictionary)" /> method of each installer in the installer collection has run.</summary>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600005B RID: 91 RVA: 0x00003BC0 File Offset: 0x00001DC0
		// (remove) Token: 0x0600005C RID: 92 RVA: 0x00003BD9 File Offset: 0x00001DD9
		public event InstallEventHandler BeforeInstall
		{
			add
			{
				this.beforeInstallHandler = (InstallEventHandler)Delegate.Combine(this.beforeInstallHandler, value);
			}
			remove
			{
				this.beforeInstallHandler = (InstallEventHandler)Delegate.Remove(this.beforeInstallHandler, value);
			}
		}

		/// <summary>Occurs before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are rolled back.</summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600005D RID: 93 RVA: 0x00003BF2 File Offset: 0x00001DF2
		// (remove) Token: 0x0600005E RID: 94 RVA: 0x00003C0B File Offset: 0x00001E0B
		public event InstallEventHandler BeforeRollback
		{
			add
			{
				this.beforeRollbackHandler = (InstallEventHandler)Delegate.Combine(this.beforeRollbackHandler, value);
			}
			remove
			{
				this.beforeRollbackHandler = (InstallEventHandler)Delegate.Remove(this.beforeRollbackHandler, value);
			}
		}

		/// <summary>Occurs before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property perform their uninstall operations.</summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600005F RID: 95 RVA: 0x00003C24 File Offset: 0x00001E24
		// (remove) Token: 0x06000060 RID: 96 RVA: 0x00003C3D File Offset: 0x00001E3D
		public event InstallEventHandler BeforeUninstall
		{
			add
			{
				this.beforeUninstallHandler = (InstallEventHandler)Delegate.Combine(this.beforeUninstallHandler, value);
			}
			remove
			{
				this.beforeUninstallHandler = (InstallEventHandler)Delegate.Remove(this.beforeUninstallHandler, value);
			}
		}

		/// <summary>When overridden in a derived class, completes the install transaction.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after all the installers in the collection have run.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="savedState" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The saved-state <see cref="T:System.Collections.IDictionary" /> might have been corrupted.</exception>
		/// <exception cref="T:System.Configuration.Install.InstallException">An exception occurred during the <see cref="M:System.Configuration.Install.Installer.Commit(System.Collections.IDictionary)" /> phase of the installation. This exception is ignored and the installation continues. However, the application might not function correctly after the installation is complete.</exception>
		// Token: 0x06000061 RID: 97 RVA: 0x00003C58 File Offset: 0x00001E58
		public virtual void Commit(IDictionary savedState)
		{
			if (savedState == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[] { "savedState" }));
			}
			if (savedState["_reserved_lastInstallerAttempted"] == null || savedState["_reserved_nestedSavedStates"] == null)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryMissingValues", new object[] { "savedState" }));
			}
			Exception ex = null;
			try
			{
				this.OnCommitting(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnCommitting", ex2);
				this.Context.LogMessage(Res.GetString("InstallCommitException"));
				ex = ex2;
			}
			int num = (int)savedState["_reserved_lastInstallerAttempted"];
			IDictionary[] array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
			if (num + 1 != array.Length || num >= this.Installers.Count)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[] { "savedState" }));
			}
			for (int i = 0; i < this.Installers.Count; i++)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = 0; j <= num; j++)
			{
				try
				{
					this.Installers[j].Commit(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogCommitException", new object[] { this.Installers[j].ToString() }));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallCommitException"));
					}
					ex = ex3;
				}
			}
			savedState["_reserved_nestedSavedStates"] = array;
			savedState.Remove("_reserved_lastInstallerAttempted");
			try
			{
				this.OnCommitted(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnCommitted", ex4);
				this.Context.LogMessage(Res.GetString("InstallCommitException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallCommitException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		/// <summary>When overridden in a derived class, performs the installation.</summary>
		/// <param name="stateSaver">An <see cref="T:System.Collections.IDictionary" /> used to save information needed to perform a commit, rollback, or uninstall operation.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="stateSaver" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Exception">An exception occurred in the <see cref="E:System.Configuration.Install.Installer.BeforeInstall" /> event handler of one of the installers in the collection.  
		///  -or-  
		///  An exception occurred in the <see cref="E:System.Configuration.Install.Installer.AfterInstall" /> event handler of one of the installers in the collection.</exception>
		// Token: 0x06000062 RID: 98 RVA: 0x00003EC0 File Offset: 0x000020C0
		public virtual void Install(IDictionary stateSaver)
		{
			if (stateSaver == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[] { "stateSaver" }));
			}
			try
			{
				this.OnBeforeInstall(stateSaver);
			}
			catch (Exception ex)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityError"), "OnBeforeInstall", ex);
				throw new InvalidOperationException(Res.GetString("InstallEventException", new object[]
				{
					"OnBeforeInstall",
					base.GetType().FullName
				}), ex);
			}
			int num = -1;
			ArrayList arrayList = new ArrayList();
			try
			{
				for (int i = 0; i < this.Installers.Count; i++)
				{
					this.Installers[i].Context = this.Context;
				}
				for (int j = 0; j < this.Installers.Count; j++)
				{
					Installer installer = this.Installers[j];
					IDictionary dictionary = new Hashtable();
					try
					{
						num = j;
						installer.Install(dictionary);
					}
					finally
					{
						arrayList.Add(dictionary);
					}
				}
			}
			finally
			{
				stateSaver.Add("_reserved_lastInstallerAttempted", num);
				stateSaver.Add("_reserved_nestedSavedStates", arrayList.ToArray(typeof(IDictionary)));
			}
			try
			{
				this.OnAfterInstall(stateSaver);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityError"), "OnAfterInstall", ex2);
				throw new InvalidOperationException(Res.GetString("InstallEventException", new object[]
				{
					"OnAfterInstall",
					base.GetType().FullName
				}), ex2);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004070 File Offset: 0x00002270
		internal static void LogException(Exception e, InstallContext context)
		{
			bool flag = true;
			while (e != null)
			{
				if (flag)
				{
					context.LogMessage(e.GetType().FullName + ": " + e.Message);
					flag = false;
				}
				else
				{
					context.LogMessage(Res.GetString("InstallLogInner", new object[]
					{
						e.GetType().FullName,
						e.Message
					}));
				}
				if (context.IsParameterTrue("showcallstack"))
				{
					context.LogMessage(e.StackTrace);
				}
				e = e.InnerException;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000040FA File Offset: 0x000022FA
		private bool IsWrappedException(Exception e)
		{
			return e is InstallException && e.Source == "WrappedExceptionSource" && e.TargetSite.ReflectedType == typeof(Installer);
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.Committed" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after all the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property run.</param>
		// Token: 0x06000065 RID: 101 RVA: 0x00004132 File Offset: 0x00002332
		protected virtual void OnCommitted(IDictionary savedState)
		{
			if (this.afterCommitHandler != null)
			{
				this.afterCommitHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.AfterInstall" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after all the installers contained in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property have completed their installations.</param>
		// Token: 0x06000066 RID: 102 RVA: 0x0000414E File Offset: 0x0000234E
		protected virtual void OnAfterInstall(IDictionary savedState)
		{
			if (this.afterInstallHandler != null)
			{
				this.afterInstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.AfterRollback" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after the installers contained in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are rolled back.</param>
		// Token: 0x06000067 RID: 103 RVA: 0x0000416A File Offset: 0x0000236A
		protected virtual void OnAfterRollback(IDictionary savedState)
		{
			if (this.afterRollbackHandler != null)
			{
				this.afterRollbackHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.AfterUninstall" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after all the installers contained in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are uninstalled.</param>
		// Token: 0x06000068 RID: 104 RVA: 0x00004186 File Offset: 0x00002386
		protected virtual void OnAfterUninstall(IDictionary savedState)
		{
			if (this.afterUninstallHandler != null)
			{
				this.afterUninstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.Committing" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are committed.</param>
		// Token: 0x06000069 RID: 105 RVA: 0x000041A2 File Offset: 0x000023A2
		protected virtual void OnCommitting(IDictionary savedState)
		{
			if (this.beforeCommitHandler != null)
			{
				this.beforeCommitHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.BeforeInstall" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are installed. This <see cref="T:System.Collections.IDictionary" /> object should be empty at this point.</param>
		// Token: 0x0600006A RID: 106 RVA: 0x000041BE File Offset: 0x000023BE
		protected virtual void OnBeforeInstall(IDictionary savedState)
		{
			if (this.beforeInstallHandler != null)
			{
				this.beforeInstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.BeforeRollback" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property are rolled back.</param>
		// Token: 0x0600006B RID: 107 RVA: 0x000041DA File Offset: 0x000023DA
		protected virtual void OnBeforeRollback(IDictionary savedState)
		{
			if (this.beforeRollbackHandler != null)
			{
				this.beforeRollbackHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>Raises the <see cref="E:System.Configuration.Install.Installer.BeforeUninstall" /> event.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer before the installers in the <see cref="P:System.Configuration.Install.Installer.Installers" /> property uninstall their installations.</param>
		// Token: 0x0600006C RID: 108 RVA: 0x000041F6 File Offset: 0x000023F6
		protected virtual void OnBeforeUninstall(IDictionary savedState)
		{
			if (this.beforeUninstallHandler != null)
			{
				this.beforeUninstallHandler(this, new InstallEventArgs(savedState));
			}
		}

		/// <summary>When overridden in a derived class, restores the pre-installation state of the computer.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the pre-installation state of the computer.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="savedState" /> parameter is <see langword="null" />.  
		///  -or-  
		///  The saved-state <see cref="T:System.Collections.IDictionary" /> might have been corrupted.</exception>
		/// <exception cref="T:System.Configuration.Install.InstallException">An exception occurred during the <see cref="M:System.Configuration.Install.Installer.Rollback(System.Collections.IDictionary)" /> phase of the installation. This exception is ignored and the rollback continues. However, the computer might not be fully reverted to its initial state after the rollback completes.</exception>
		// Token: 0x0600006D RID: 109 RVA: 0x00004214 File Offset: 0x00002414
		public virtual void Rollback(IDictionary savedState)
		{
			if (savedState == null)
			{
				throw new ArgumentException(Res.GetString("InstallNullParameter", new object[] { "savedState" }));
			}
			if (savedState["_reserved_lastInstallerAttempted"] == null || savedState["_reserved_nestedSavedStates"] == null)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryMissingValues", new object[] { "savedState" }));
			}
			Exception ex = null;
			try
			{
				this.OnBeforeRollback(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnBeforeRollback", ex2);
				this.Context.LogMessage(Res.GetString("InstallRollbackException"));
				ex = ex2;
			}
			int num = (int)savedState["_reserved_lastInstallerAttempted"];
			IDictionary[] array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
			if (num + 1 != array.Length || num >= this.Installers.Count)
			{
				throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[] { "savedState" }));
			}
			for (int i = this.Installers.Count - 1; i >= 0; i--)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = num; j >= 0; j--)
			{
				try
				{
					this.Installers[j].Rollback(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogRollbackException", new object[] { this.Installers[j].ToString() }));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallRollbackException"));
					}
					ex = ex3;
				}
			}
			try
			{
				this.OnAfterRollback(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnAfterRollback", ex4);
				this.Context.LogMessage(Res.GetString("InstallRollbackException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallRollbackException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		/// <summary>When overridden in a derived class, removes an installation.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the state of the computer after the installation was complete.</param>
		/// <exception cref="T:System.ArgumentException">The saved-state <see cref="T:System.Collections.IDictionary" /> might have been corrupted.</exception>
		/// <exception cref="T:System.Configuration.Install.InstallException">An exception occurred while uninstalling. This exception is ignored and the uninstall continues. However, the application might not be fully uninstalled after the uninstallation completes.</exception>
		// Token: 0x0600006E RID: 110 RVA: 0x00004468 File Offset: 0x00002668
		public virtual void Uninstall(IDictionary savedState)
		{
			Exception ex = null;
			try
			{
				this.OnBeforeUninstall(savedState);
			}
			catch (Exception ex2)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnBeforeUninstall", ex2);
				this.Context.LogMessage(Res.GetString("InstallUninstallException"));
				ex = ex2;
			}
			IDictionary[] array;
			if (savedState != null)
			{
				array = (IDictionary[])savedState["_reserved_nestedSavedStates"];
				if (array == null || array.Length != this.Installers.Count)
				{
					throw new ArgumentException(Res.GetString("InstallDictionaryCorrupted", new object[] { "savedState" }));
				}
			}
			else
			{
				array = new IDictionary[this.Installers.Count];
			}
			for (int i = this.Installers.Count - 1; i >= 0; i--)
			{
				this.Installers[i].Context = this.Context;
			}
			for (int j = this.Installers.Count - 1; j >= 0; j--)
			{
				try
				{
					this.Installers[j].Uninstall(array[j]);
				}
				catch (Exception ex3)
				{
					if (!this.IsWrappedException(ex3))
					{
						this.Context.LogMessage(Res.GetString("InstallLogUninstallException", new object[] { this.Installers[j].ToString() }));
						Installer.LogException(ex3, this.Context);
						this.Context.LogMessage(Res.GetString("InstallUninstallException"));
					}
					ex = ex3;
				}
			}
			try
			{
				this.OnAfterUninstall(savedState);
			}
			catch (Exception ex4)
			{
				this.WriteEventHandlerError(Res.GetString("InstallSeverityWarning"), "OnAfterUninstall", ex4);
				this.Context.LogMessage(Res.GetString("InstallUninstallException"));
				ex = ex4;
			}
			if (ex != null)
			{
				Exception ex5 = ex;
				if (!this.IsWrappedException(ex))
				{
					ex5 = new InstallException(Res.GetString("InstallUninstallException"), ex);
					ex5.Source = "WrappedExceptionSource";
				}
				throw ex5;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004668 File Offset: 0x00002868
		private void WriteEventHandlerError(string severity, string eventName, Exception e)
		{
			this.Context.LogMessage(Res.GetString("InstallLogError", new object[]
			{
				severity,
				eventName,
				base.GetType().FullName
			}));
			Installer.LogException(e, this.Context);
		}

		// Token: 0x040000B6 RID: 182
		private InstallerCollection installers;

		// Token: 0x040000B7 RID: 183
		private InstallContext context;

		// Token: 0x040000B8 RID: 184
		internal Installer parent;

		// Token: 0x040000B9 RID: 185
		private InstallEventHandler afterCommitHandler;

		// Token: 0x040000BA RID: 186
		private InstallEventHandler afterInstallHandler;

		// Token: 0x040000BB RID: 187
		private InstallEventHandler afterRollbackHandler;

		// Token: 0x040000BC RID: 188
		private InstallEventHandler afterUninstallHandler;

		// Token: 0x040000BD RID: 189
		private InstallEventHandler beforeCommitHandler;

		// Token: 0x040000BE RID: 190
		private InstallEventHandler beforeInstallHandler;

		// Token: 0x040000BF RID: 191
		private InstallEventHandler beforeRollbackHandler;

		// Token: 0x040000C0 RID: 192
		private InstallEventHandler beforeUninstallHandler;

		// Token: 0x040000C1 RID: 193
		private const string wrappedExceptionSource = "WrappedExceptionSource";
	}
}
