using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	/// <summary>Allows you to install and configure an event log that your application reads from or writes to when running.</summary>
	// Token: 0x02000007 RID: 7
	public class EventLogInstaller : ComponentInstaller
	{
		/// <summary>Gets or sets the path of the resource file that contains category strings for the source.</summary>
		/// <returns>The path of the category resource file. The default is an empty string ("").</returns>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x0000205D File Offset: 0x0000025D
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_CategoryResourceFile")]
		public string CategoryResourceFile
		{
			get
			{
				return this.sourceData.CategoryResourceFile;
			}
			set
			{
				this.sourceData.CategoryResourceFile = value;
			}
		}

		/// <summary>Gets or sets the number of categories in the category resource file.</summary>
		/// <returns>The number of categories in the category resource file. The default value is zero.</returns>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206B File Offset: 0x0000026B
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002078 File Offset: 0x00000278
		[ComVisible(false)]
		[ResDescription("Desc_CategoryCount")]
		public int CategoryCount
		{
			get
			{
				return this.sourceData.CategoryCount;
			}
			set
			{
				this.sourceData.CategoryCount = value;
			}
		}

		/// <summary>Gets or sets the name of the log to set the source to.</summary>
		/// <returns>The name of the log. This can be Application, System, or a custom log name. The default is an empty string ("").</returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002088 File Offset: 0x00000288
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020DA File Offset: 0x000002DA
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("Desc_Log")]
		public string Log
		{
			get
			{
				if (this.sourceData.LogName == null && this.sourceData.Source != null)
				{
					this.sourceData.LogName = EventLog.LogNameFromSourceName(this.sourceData.Source, ".");
				}
				return this.sourceData.LogName;
			}
			set
			{
				this.sourceData.LogName = value;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains message formatting strings for the source.</summary>
		/// <returns>The path of the message resource file. The default is an empty string ("").</returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020F5 File Offset: 0x000002F5
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_MessageResourceFile")]
		public string MessageResourceFile
		{
			get
			{
				return this.sourceData.MessageResourceFile;
			}
			set
			{
				this.sourceData.MessageResourceFile = value;
			}
		}

		/// <summary>Gets or sets the path of the resource file that contains message parameter strings for the source.</summary>
		/// <returns>The path of the message parameter resource file. The default is an empty string ("").</returns>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002103 File Offset: 0x00000303
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002110 File Offset: 0x00000310
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_ParameterResourceFile")]
		public string ParameterResourceFile
		{
			get
			{
				return this.sourceData.ParameterResourceFile;
			}
			set
			{
				this.sourceData.ParameterResourceFile = value;
			}
		}

		/// <summary>Gets or sets the source name to register with the log.</summary>
		/// <returns>The name to register with the event log as a source of entries. The default is an empty string ("").</returns>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000211E File Offset: 0x0000031E
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000212B File Offset: 0x0000032B
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("Desc_Source")]
		public string Source
		{
			get
			{
				return this.sourceData.Source;
			}
			set
			{
				this.sourceData.Source = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the Installutil.exe (Installer Tool) should remove the event log or leave it in its installed state at uninstall time.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.Install.UninstallAction" /> values that indicates what state to leave the event log in when the <see cref="T:System.Diagnostics.EventLog" /> is uninstalled. The default is <see langword="Remove" />.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">
		///   <see cref="P:System.Diagnostics.EventLogInstaller.UninstallAction" /> contains an invalid value. The only valid values for this property are <see langword="Remove" /> and <see langword="NoAction" />.</exception>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002139 File Offset: 0x00000339
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002141 File Offset: 0x00000341
		[DefaultValue(UninstallAction.Remove)]
		[ResDescription("Desc_UninstallAction")]
		public UninstallAction UninstallAction
		{
			get
			{
				return this.uninstallAction;
			}
			set
			{
				if (!Enum.IsDefined(typeof(UninstallAction), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(UninstallAction));
				}
				this.uninstallAction = value;
			}
		}

		/// <summary>Copies the property values of an <see cref="T:System.Diagnostics.EventLog" /> component that are required at installation time for an event log.</summary>
		/// <param name="component">An <see cref="T:System.ComponentModel.IComponent" /> to use as a template for the <see cref="T:System.Diagnostics.EventLogInstaller" />.</param>
		/// <exception cref="T:System.ArgumentException">The specified component is not an <see cref="T:System.Diagnostics.EventLog" />.  
		///  -or-  
		///  The <see cref="P:System.Diagnostics.EventLog.Log" /> or <see cref="P:System.Diagnostics.EventLog.Source" /> property of the specified component is either <see langword="null" /> or empty.</exception>
		// Token: 0x0600000F RID: 15 RVA: 0x00002178 File Offset: 0x00000378
		public override void CopyFromComponent(IComponent component)
		{
			EventLog eventLog = component as EventLog;
			if (eventLog == null)
			{
				throw new ArgumentException(Res.GetString("NotAnEventLog"));
			}
			if (eventLog.Log == null || eventLog.Log == string.Empty || eventLog.Source == null || eventLog.Source == string.Empty)
			{
				throw new ArgumentException(Res.GetString("IncompleteEventLog"));
			}
			this.Log = eventLog.Log;
			this.Source = eventLog.Source;
		}

		/// <summary>Performs the installation and writes event log information to the registry.</summary>
		/// <param name="stateSaver">An <see cref="T:System.Collections.IDictionary" /> used to save information needed to perform a rollback or uninstall operation.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The platform the installer is trying to use is not Windows NT 4.0 or later.</exception>
		/// <exception cref="T:System.ArgumentException">The name specified in the <see cref="P:System.Diagnostics.EventLogInstaller.Source" /> property is already registered for a different event log.</exception>
		// Token: 0x06000010 RID: 16 RVA: 0x000021FC File Offset: 0x000003FC
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			base.Context.LogMessage(Res.GetString("CreatingEventLog", new object[] { this.Source, this.Log }));
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(Res.GetString("WinNTRequired"));
			}
			stateSaver["baseInstalledAndPlatformOK"] = true;
			bool flag = EventLog.Exists(this.Log, ".");
			stateSaver["logExists"] = flag;
			bool flag2 = EventLog.SourceExists(this.Source, ".");
			stateSaver["alreadyRegistered"] = flag2;
			if (flag2)
			{
				string text = EventLog.LogNameFromSourceName(this.Source, ".");
				if (text == this.Log)
				{
					return;
				}
			}
			EventLog.CreateEventSource(this.sourceData);
		}

		/// <summary>Determines whether an installer and another specified installer refer to the same source.</summary>
		/// <param name="otherInstaller">The installer to compare.</param>
		/// <returns>
		///   <see langword="true" /> if this installer and the installer specified by the <paramref name="otherInstaller" /> parameter would install or uninstall the same source; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000011 RID: 17 RVA: 0x000022E0 File Offset: 0x000004E0
		public override bool IsEquivalentInstaller(ComponentInstaller otherInstaller)
		{
			EventLogInstaller eventLogInstaller = otherInstaller as EventLogInstaller;
			return eventLogInstaller != null && eventLogInstaller.Source == this.Source;
		}

		/// <summary>Restores the computer to the state it was in before the installation by rolling back the event log information that the installation procedure wrote to the registry.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the pre-installation state of the computer.</param>
		// Token: 0x06000012 RID: 18 RVA: 0x0000230C File Offset: 0x0000050C
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
			base.Context.LogMessage(Res.GetString("RestoringEventLog", new object[] { this.Source }));
			if (savedState["baseInstalledAndPlatformOK"] != null)
			{
				if (!(bool)savedState["logExists"])
				{
					EventLog.Delete(this.Log, ".");
					return;
				}
				object obj = savedState["alreadyRegistered"];
				bool flag = obj != null && (bool)obj;
				if (!flag && EventLog.SourceExists(this.Source, "."))
				{
					EventLog.DeleteEventSource(this.Source, ".");
				}
			}
		}

		/// <summary>Removes an installation by removing event log information from the registry.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the pre-installation state of the computer.</param>
		// Token: 0x06000013 RID: 19 RVA: 0x000023B8 File Offset: 0x000005B8
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			if (this.UninstallAction == UninstallAction.Remove)
			{
				base.Context.LogMessage(Res.GetString("RemovingEventLog", new object[] { this.Source }));
				if (EventLog.SourceExists(this.Source, "."))
				{
					if (string.Compare(this.Log, this.Source, StringComparison.OrdinalIgnoreCase) != 0)
					{
						EventLog.DeleteEventSource(this.Source, ".");
					}
				}
				else
				{
					base.Context.LogMessage(Res.GetString("LocalSourceNotRegisteredWarning", new object[] { this.Source }));
				}
				RegistryKey registryKey = Registry.LocalMachine;
				RegistryKey registryKey2 = null;
				try
				{
					registryKey = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\EventLog", false);
					if (registryKey != null)
					{
						registryKey2 = registryKey.OpenSubKey(this.Log, false);
					}
					if (registryKey2 != null)
					{
						string[] subKeyNames = registryKey2.GetSubKeyNames();
						if (subKeyNames == null || subKeyNames.Length == 0 || (subKeyNames.Length == 1 && string.Compare(subKeyNames[0], this.Log, StringComparison.OrdinalIgnoreCase) == 0))
						{
							base.Context.LogMessage(Res.GetString("DeletingEventLog", new object[] { this.Log }));
							EventLog.Delete(this.Log, ".");
						}
					}
				}
				finally
				{
					if (registryKey != null)
					{
						registryKey.Close();
					}
					if (registryKey2 != null)
					{
						registryKey2.Close();
					}
				}
			}
		}

		// Token: 0x040000A1 RID: 161
		private EventSourceCreationData sourceData = new EventSourceCreationData(null, null);

		// Token: 0x040000A2 RID: 162
		private UninstallAction uninstallAction;
	}
}
