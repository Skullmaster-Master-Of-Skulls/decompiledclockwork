using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace System.Diagnostics
{
	/// <summary>Specifies an installer for the <see cref="T:System.Diagnostics.PerformanceCounter" /> component.</summary>
	// Token: 0x02000008 RID: 8
	public class PerformanceCounterInstaller : ComponentInstaller
	{
		/// <summary>Gets or sets the performance category name for the performance counter.</summary>
		/// <returns>The performance category name for the performance counter.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value is set to <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The value is not a valid category name.</exception>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002515 File Offset: 0x00000715
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000251D File Offset: 0x0000071D
		[DefaultValue("")]
		[ResDescription("PCCategoryName")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				PerformanceCounterInstaller.CheckValidCategory(value);
				this.categoryName = value;
			}
		}

		/// <summary>Gets or sets the descriptive message for the performance counter.</summary>
		/// <returns>The descriptive message for the performance counter.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value is set to <see langword="null" />.</exception>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000253A File Offset: 0x0000073A
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002542 File Offset: 0x00000742
		[DefaultValue("")]
		[ResDescription("PCI_CategoryHelp")]
		public string CategoryHelp
		{
			get
			{
				return this.categoryHelp;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.categoryHelp = value;
			}
		}

		/// <summary>Gets or sets the performance counter category type.</summary>
		/// <returns>One of the <see cref="T:System.Diagnostics.PerformanceCounterCategoryType" /> values.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value is not a <see cref="T:System.Diagnostics.PerformanceCounterCategoryType" />.</exception>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002559 File Offset: 0x00000759
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002561 File Offset: 0x00000761
		[DefaultValue(PerformanceCounterCategoryType.Unknown)]
		[ResDescription("PCI_IsMultiInstance")]
		[ComVisible(false)]
		public PerformanceCounterCategoryType CategoryType
		{
			get
			{
				return this.categoryType;
			}
			set
			{
				if (value < PerformanceCounterCategoryType.Unknown || value > PerformanceCounterCategoryType.MultiInstance)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PerformanceCounterCategoryType));
				}
				this.categoryType = value;
			}
		}

		/// <summary>Gets a collection of data that pertains to the counters to install.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.CounterCreationDataCollection" /> that contains the names, help messages, and types of the counters to install.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002588 File Offset: 0x00000788
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ResDescription("PCI_Counters")]
		public CounterCreationDataCollection Counters
		{
			get
			{
				return this.counters;
			}
		}

		/// <summary>Gets a value that indicates whether the performance counter should be removed at uninstall time.</summary>
		/// <returns>One of the <see cref="T:System.Configuration.Install.UninstallAction" /> values. The default is <see langword="Remove" />.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The value is not an <see cref="T:System.Configuration.Install.UninstallAction" />.</exception>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002598 File Offset: 0x00000798
		[DefaultValue(UninstallAction.Remove)]
		[ResDescription("PCI_UninstallAction")]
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

		/// <summary>Copies all the properties from the specified component that are required at install time for a performance counter.</summary>
		/// <param name="component">The component to copy from.</param>
		/// <exception cref="T:System.ArgumentException">The specified component is not a <see cref="T:System.Diagnostics.PerformanceCounter" />.  
		///  -or-  
		///  The specified <see cref="T:System.Diagnostics.PerformanceCounter" /> is incomplete.  
		///  -or-  
		///  Multiple counters in different categories are trying to be installed.</exception>
		// Token: 0x0600001E RID: 30 RVA: 0x000025D0 File Offset: 0x000007D0
		public override void CopyFromComponent(IComponent component)
		{
			if (!(component is PerformanceCounter))
			{
				throw new ArgumentException(Res.GetString("NotAPerformanceCounter"));
			}
			PerformanceCounter performanceCounter = (PerformanceCounter)component;
			if (performanceCounter.CategoryName == null || performanceCounter.CategoryName.Length == 0)
			{
				throw new ArgumentException(Res.GetString("IncompletePerformanceCounter"));
			}
			if (!this.CategoryName.Equals(performanceCounter.CategoryName) && !string.IsNullOrEmpty(this.CategoryName))
			{
				throw new ArgumentException(Res.GetString("NewCategory"));
			}
			PerformanceCounterType performanceCounterType = PerformanceCounterType.NumberOfItems32;
			string text = string.Empty;
			if (string.IsNullOrEmpty(this.CategoryName))
			{
				this.CategoryName = performanceCounter.CategoryName;
			}
			if (Environment.OSVersion.Platform == PlatformID.Win32NT)
			{
				string machineName = performanceCounter.MachineName;
				if (PerformanceCounterCategory.Exists(this.CategoryName, machineName))
				{
					string text2 = "SYSTEM\\CurrentControlSet\\Services\\" + this.CategoryName + "\\Performance";
					RegistryKey registryKey = null;
					try
					{
						if (machineName == "." || string.Compare(machineName, SystemInformation.ComputerName, StringComparison.OrdinalIgnoreCase) == 0)
						{
							registryKey = Registry.LocalMachine.OpenSubKey(text2);
						}
						else
						{
							RegistryKey registryKey2 = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, "\\\\" + machineName);
							registryKey = registryKey2.OpenSubKey(text2);
						}
						if (registryKey == null)
						{
							throw new ArgumentException(Res.GetString("NotCustomPerformanceCategory"));
						}
						object value = registryKey.GetValue("Library", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
						if (value == null || !(value is string) || (string.Compare((string)value, "netfxperf.dll", StringComparison.OrdinalIgnoreCase) != 0 && !((string)value).EndsWith("\\netfxperf.dll", StringComparison.OrdinalIgnoreCase)))
						{
							throw new ArgumentException(Res.GetString("NotCustomPerformanceCategory"));
						}
						PerformanceCounterCategory performanceCounterCategory = new PerformanceCounterCategory(this.CategoryName, machineName);
						this.CategoryHelp = performanceCounterCategory.CategoryHelp;
						if (performanceCounterCategory.CounterExists(performanceCounter.CounterName))
						{
							performanceCounterType = performanceCounter.CounterType;
							text = performanceCounter.CounterHelp;
						}
						this.CategoryType = performanceCounterCategory.CategoryType;
					}
					finally
					{
						if (registryKey != null)
						{
							registryKey.Close();
						}
					}
				}
			}
			CounterCreationData counterCreationData = new CounterCreationData(performanceCounter.CounterName, text, performanceCounterType);
			this.Counters.Add(counterCreationData);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002800 File Offset: 0x00000A00
		private void DoRollback(IDictionary state)
		{
			base.Context.LogMessage(Res.GetString("RestoringPerformanceCounter", new object[] { this.CategoryName }));
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", true))
			{
				RegistryKey registryKey2;
				if ((bool)state["categoryKeyExisted"])
				{
					registryKey2 = registryKey.OpenSubKey(this.CategoryName, true);
					if (registryKey2 == null)
					{
						registryKey2 = registryKey.CreateSubKey(this.CategoryName);
					}
					registryKey2.DeleteSubKeyTree("Performance");
					SerializableRegistryKey serializableRegistryKey = (SerializableRegistryKey)state["performanceKeyData"];
					if (serializableRegistryKey != null)
					{
						RegistryKey registryKey3 = registryKey2.CreateSubKey("Performance");
						serializableRegistryKey.CopyToRegistry(registryKey3);
						registryKey3.Close();
					}
					registryKey2.DeleteSubKeyTree("Linkage");
					SerializableRegistryKey serializableRegistryKey2 = (SerializableRegistryKey)state["linkageKeyData"];
					if (serializableRegistryKey2 != null)
					{
						RegistryKey registryKey4 = registryKey2.CreateSubKey("Linkage");
						serializableRegistryKey2.CopyToRegistry(registryKey4);
						registryKey4.Close();
					}
				}
				else
				{
					registryKey2 = registryKey.OpenSubKey(this.CategoryName);
					if (registryKey2 != null)
					{
						registryKey2.Close();
						registryKey2 = null;
						registryKey.DeleteSubKeyTree(this.CategoryName);
					}
				}
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
			}
		}

		/// <summary>Performs the installation.</summary>
		/// <param name="stateSaver">An <see cref="T:System.Collections.IDictionary" /> that is used to save the information needed to perform a commit, rollback, or uninstall operation.</param>
		// Token: 0x06000020 RID: 32 RVA: 0x00002938 File Offset: 0x00000B38
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			base.Context.LogMessage(Res.GetString("CreatingPerformanceCounter", new object[] { this.CategoryName }));
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", true);
			stateSaver["categoryKeyExisted"] = false;
			try
			{
				if (registryKey2 != null)
				{
					registryKey = registryKey2.OpenSubKey(this.CategoryName, true);
					if (registryKey != null)
					{
						stateSaver["categoryKeyExisted"] = true;
						RegistryKey registryKey3 = registryKey.OpenSubKey("Performance");
						if (registryKey3 != null)
						{
							stateSaver["performanceKeyData"] = new SerializableRegistryKey(registryKey3);
							registryKey3.Close();
							registryKey.DeleteSubKeyTree("Performance");
						}
						registryKey3 = registryKey.OpenSubKey("Linkage");
						if (registryKey3 != null)
						{
							stateSaver["linkageKeyData"] = new SerializableRegistryKey(registryKey3);
							registryKey3.Close();
							registryKey.DeleteSubKeyTree("Linkage");
						}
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
			if (PerformanceCounterCategory.Exists(this.CategoryName))
			{
				PerformanceCounterCategory.Delete(this.CategoryName);
			}
			PerformanceCounterCategory.Create(this.CategoryName, this.CategoryHelp, this.categoryType, this.Counters);
		}

		/// <summary>Restores the computer to the state it was in before the installation.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the pre-installation state of the computer.</param>
		// Token: 0x06000021 RID: 33 RVA: 0x00002A7C File Offset: 0x00000C7C
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
			this.DoRollback(savedState);
		}

		/// <summary>Removes an installation.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the post-installation state of the computer.</param>
		// Token: 0x06000022 RID: 34 RVA: 0x00002A8C File Offset: 0x00000C8C
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			if (this.UninstallAction == UninstallAction.Remove)
			{
				base.Context.LogMessage(Res.GetString("RemovingPerformanceCounter", new object[] { this.CategoryName }));
				PerformanceCounterCategory.Delete(this.CategoryName);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002ACC File Offset: 0x00000CCC
		internal static void CheckValidCategory(string categoryName)
		{
			if (categoryName == null)
			{
				throw new ArgumentNullException("categoryName");
			}
			if (!PerformanceCounterInstaller.CheckValidId(categoryName))
			{
				throw new ArgumentException(Res.GetString("PerfInvalidCategoryName", new object[] { 1, 253 }));
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B1C File Offset: 0x00000D1C
		internal static bool CheckValidId(string id)
		{
			if (id.Length == 0 || id.Length > 253)
			{
				return false;
			}
			for (int i = 0; i < id.Length; i++)
			{
				char c = id[i];
				if ((i == 0 || i == id.Length - 1) && c == ' ')
				{
					return false;
				}
				if (c == '"')
				{
					return false;
				}
				if (char.IsControl(c))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040000A3 RID: 163
		private const string ServicePath = "SYSTEM\\CurrentControlSet\\Services";

		// Token: 0x040000A4 RID: 164
		private const string PerfShimName = "netfxperf.dll";

		// Token: 0x040000A5 RID: 165
		private const string PerfShimFullNameSuffix = "\\netfxperf.dll";

		// Token: 0x040000A6 RID: 166
		private string categoryName = string.Empty;

		// Token: 0x040000A7 RID: 167
		private CounterCreationDataCollection counters = new CounterCreationDataCollection();

		// Token: 0x040000A8 RID: 168
		private string categoryHelp = string.Empty;

		// Token: 0x040000A9 RID: 169
		private UninstallAction uninstallAction;

		// Token: 0x040000AA RID: 170
		private PerformanceCounterCategoryType categoryType = PerformanceCounterCategoryType.Unknown;
	}
}
