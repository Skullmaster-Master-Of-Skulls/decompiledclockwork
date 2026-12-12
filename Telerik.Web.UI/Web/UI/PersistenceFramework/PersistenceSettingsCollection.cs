using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI.PersistenceFramework
{
	/// <summary>
	/// Collection of RadStatePersisterManager settings
	/// </summary>
	// Token: 0x02000493 RID: 1171
	[ParseChildren(true)]
	[PersistChildren(false)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class PersistenceSettingsCollection : CollectionBase
	{
		/// <summary>
		/// PersistenceSetting indexer
		/// </summary>
		/// <param name="index">Index of the PersistenceSetting in the collection</param>
		/// <returns></returns>
		// Token: 0x17000D66 RID: 3430
		public PersistenceSetting this[int index]
		{
			get
			{
				return base.List[index] as PersistenceSetting;
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>
		/// Adds a PersistenceSetting to the end of the PersistenceSettingsCollection
		/// </summary>
		/// <param name="setting">PersistenceSetting object</param>
		/// <returns>PersistenceSetting index at which the PersistenceSetting has been added</returns>
		// Token: 0x06002977 RID: 10615 RVA: 0x00085892 File Offset: 0x00083A92
		public int Add(PersistenceSetting setting)
		{
			return base.List.Add(setting);
		}

		/// <summary>
		/// Removes the first occurrence of a specific PersistenceSetting from the PersistenceSettingsCollection
		/// </summary>
		/// <param name="setting">PersistenceSetting object</param>
		// Token: 0x06002978 RID: 10616 RVA: 0x000858A0 File Offset: 0x00083AA0
		public void Remove(PersistenceSetting setting)
		{
			base.List.Remove(setting);
		}

		/// <summary>
		/// Determines whether the PersistenceSettingsCollection contains a specific PersistenceSetting
		/// </summary>
		/// <param name="setting">PersistenceSetting object</param>
		/// <returns>Returns true if the PersistenceSettingsCollection contains the specified PersistenceSetting; otherwise, false</returns>
		// Token: 0x06002979 RID: 10617 RVA: 0x000858AE File Offset: 0x00083AAE
		public bool Contains(PersistenceSetting setting)
		{
			return base.List.Contains(setting);
		}

		/// <summary>
		/// Searches for the specified PersistenceSetting and returns the zero-based index of the first occurrence within the entire PersistenceSettingsCollection
		/// </summary>
		/// <param name="setting">PersistenceSetting object</param>
		/// <returns>The zero-based index of the first occurrence of PersistenceSetting within the entire PersistenceSettingsCollection, if found; otherwise, -1</returns>
		// Token: 0x0600297A RID: 10618 RVA: 0x000858BC File Offset: 0x00083ABC
		public int IndexOf(PersistenceSetting setting)
		{
			return base.List.IndexOf(setting);
		}

		/// <summary>
		/// Inserts a PersistenceSetting into the PersistenceSettingsCollection at the specified index
		/// </summary>
		/// <param name="index">The zero-based index at which the PersistenceSetting should be inserted</param>
		/// <param name="setting">PersistenceSetting object</param>
		// Token: 0x0600297B RID: 10619 RVA: 0x000858CA File Offset: 0x00083ACA
		public void Insert(int index, PersistenceSetting setting)
		{
			base.List.Insert(index, setting);
		}

		/// <summary>
		/// Adds a PersistenceSetting to the end of the PersistenceSettingsCollection
		/// </summary>
		/// <param name="controlToPersist">Type of the control to persist</param>
		// Token: 0x0600297C RID: 10620 RVA: 0x000858DC File Offset: 0x00083ADC
		public void AddSetting(Control controlToPersist)
		{
			PersistenceSetting persistenceSetting = new PersistenceSetting();
			persistenceSetting.SettingType = PersistenceSettingType.ControlInstance;
			persistenceSetting.ControlInstance = controlToPersist;
			base.List.Add(persistenceSetting);
		}

		/// <summary>
		/// Adds a PersistenceSetting to the end of the PersistenceSettingsCollection
		/// </summary>
		/// <param name="controlID">The ID of the control to persist</param>
		// Token: 0x0600297D RID: 10621 RVA: 0x0008590C File Offset: 0x00083B0C
		public void AddSetting(string controlID)
		{
			PersistenceSetting persistenceSetting = new PersistenceSetting();
			persistenceSetting.SettingType = PersistenceSettingType.ControlID;
			persistenceSetting.ControlID = controlID;
			base.List.Add(persistenceSetting);
		}

		/// <summary>
		/// Adds a PersistenceSetting to the end of the PersistenceSettingsCollection
		/// </summary>
		/// <param name="controlType">Type of the controls to persist</param>
		// Token: 0x0600297E RID: 10622 RVA: 0x0008593C File Offset: 0x00083B3C
		public void AddSetting(Type controlType)
		{
			PersistenceSetting persistenceSetting = new PersistenceSetting();
			persistenceSetting.SettingType = PersistenceSettingType.ControlType;
			persistenceSetting.ControlType = controlType;
			base.List.Add(persistenceSetting);
		}
	}
}
