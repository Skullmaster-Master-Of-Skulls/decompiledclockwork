using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the permissions of a delegate user.
	/// </summary>
	// Token: 0x0200004C RID: 76
	public sealed class DelegatePermissions : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DelegatePermissions" /> class.
		/// </summary>
		// Token: 0x0600035D RID: 861 RVA: 0x0000CAC4 File Offset: 0x0000BAC4
		internal DelegatePermissions()
		{
			this.delegateFolderPermissions = new Dictionary<string, DelegatePermissions.DelegateFolderPermission>
			{
				{
					"CalendarFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				},
				{
					"TasksFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				},
				{
					"InboxFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				},
				{
					"ContactsFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				},
				{
					"NotesFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				},
				{
					"JournalFolderPermissionLevel",
					new DelegatePermissions.DelegateFolderPermission()
				}
			};
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's calendar.
		/// </summary>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000CB44 File Offset: 0x0000BB44
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000CB5B File Offset: 0x0000BB5B
		public DelegateFolderPermissionLevel CalendarFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["CalendarFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["CalendarFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's tasks folder.
		/// </summary>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000CB73 File Offset: 0x0000BB73
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000CB8A File Offset: 0x0000BB8A
		public DelegateFolderPermissionLevel TasksFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["TasksFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["TasksFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's inbox.
		/// </summary>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000CBA2 File Offset: 0x0000BBA2
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000CBB9 File Offset: 0x0000BBB9
		public DelegateFolderPermissionLevel InboxFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["InboxFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["InboxFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's contacts folder.
		/// </summary>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000CBD1 File Offset: 0x0000BBD1
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000CBE8 File Offset: 0x0000BBE8
		public DelegateFolderPermissionLevel ContactsFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["ContactsFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["ContactsFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's notes folder.
		/// </summary>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000CC00 File Offset: 0x0000BC00
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000CC17 File Offset: 0x0000BC17
		public DelegateFolderPermissionLevel NotesFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["NotesFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["NotesFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Gets or sets the delegate user's permission on the principal's journal folder.
		/// </summary>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000CC2F File Offset: 0x0000BC2F
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000CC46 File Offset: 0x0000BC46
		public DelegateFolderPermissionLevel JournalFolderPermissionLevel
		{
			get
			{
				return this.delegateFolderPermissions["JournalFolderPermissionLevel"].PermissionLevel;
			}
			set
			{
				this.delegateFolderPermissions["JournalFolderPermissionLevel"].PermissionLevel = value;
			}
		}

		/// <summary>
		/// Resets this instance.
		/// </summary>
		// Token: 0x0600036A RID: 874 RVA: 0x0000CC60 File Offset: 0x0000BC60
		internal void Reset()
		{
			foreach (DelegatePermissions.DelegateFolderPermission delegateFolderPermission in this.delegateFolderPermissions.Values)
			{
				delegateFolderPermission.Reset();
			}
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Returns true if element was read.</returns>
		// Token: 0x0600036B RID: 875 RVA: 0x0000CCB8 File Offset: 0x0000BCB8
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			DelegatePermissions.DelegateFolderPermission delegateFolderPermission = null;
			if (this.delegateFolderPermissions.TryGetValue(reader.LocalName, out delegateFolderPermission))
			{
				delegateFolderPermission.Initialize(reader.ReadElementValue<DelegateFolderPermissionLevel>());
			}
			return delegateFolderPermission != null;
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service"></param>
		// Token: 0x0600036C RID: 876 RVA: 0x0000CCF0 File Offset: 0x0000BCF0
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			foreach (string text in jsonProperty.Keys)
			{
				DelegatePermissions.DelegateFolderPermission delegateFolderPermission = null;
				if (this.delegateFolderPermissions.TryGetValue(text, out delegateFolderPermission))
				{
					delegateFolderPermission.Initialize(jsonProperty.ReadEnumValue<DelegateFolderPermissionLevel>(text));
				}
			}
		}

		/// <summary>
		/// Writes elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x0600036D RID: 877 RVA: 0x0000CD5C File Offset: 0x0000BD5C
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.WritePermissionToXml(writer, "CalendarFolderPermissionLevel");
			this.WritePermissionToXml(writer, "TasksFolderPermissionLevel");
			this.WritePermissionToXml(writer, "InboxFolderPermissionLevel");
			this.WritePermissionToXml(writer, "ContactsFolderPermissionLevel");
			this.WritePermissionToXml(writer, "NotesFolderPermissionLevel");
			this.WritePermissionToXml(writer, "JournalFolderPermissionLevel");
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service"></param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x0600036E RID: 878 RVA: 0x0000CDB4 File Offset: 0x0000BDB4
		internal override object InternalToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			this.WritePermissionToJson(jsonObject, "CalendarFolderPermissionLevel");
			this.WritePermissionToJson(jsonObject, "TasksFolderPermissionLevel");
			this.WritePermissionToJson(jsonObject, "InboxFolderPermissionLevel");
			this.WritePermissionToJson(jsonObject, "ContactsFolderPermissionLevel");
			this.WritePermissionToJson(jsonObject, "NotesFolderPermissionLevel");
			this.WritePermissionToJson(jsonObject, "JournalFolderPermissionLevel");
			return jsonObject;
		}

		/// <summary>
		/// Writes the permission to json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="elementName">Name of the element.</param>
		// Token: 0x0600036F RID: 879 RVA: 0x0000CE10 File Offset: 0x0000BE10
		private void WritePermissionToJson(JsonObject jsonProperty, string elementName)
		{
			DelegateFolderPermissionLevel permissionLevel = this.delegateFolderPermissions[elementName].PermissionLevel;
			if (permissionLevel != DelegateFolderPermissionLevel.Custom)
			{
				jsonProperty.Add(elementName, permissionLevel);
			}
		}

		/// <summary>
		/// Write permission to Xml.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="xmlElementName">The element name.</param>
		// Token: 0x06000370 RID: 880 RVA: 0x0000CE40 File Offset: 0x0000BE40
		private void WritePermissionToXml(EwsServiceXmlWriter writer, string xmlElementName)
		{
			DelegateFolderPermissionLevel permissionLevel = this.delegateFolderPermissions[xmlElementName].PermissionLevel;
			if (permissionLevel != DelegateFolderPermissionLevel.Custom)
			{
				writer.WriteElementValue(XmlNamespace.Types, xmlElementName, permissionLevel);
			}
		}

		/// <summary>
		/// Validates this instance for AddDelegate.
		/// </summary>
		// Token: 0x06000371 RID: 881 RVA: 0x0000CE82 File Offset: 0x0000BE82
		internal void ValidateAddDelegate()
		{
			if (this.delegateFolderPermissions.Any<KeyValuePair<string, DelegatePermissions.DelegateFolderPermission>>((KeyValuePair<string, DelegatePermissions.DelegateFolderPermission> kvp) => kvp.Value.PermissionLevel == DelegateFolderPermissionLevel.Custom))
			{
				throw new ServiceValidationException(Strings.CannotSetDelegateFolderPermissionLevelToCustom);
			}
		}

		/// <summary>
		/// Validates this instance for UpdateDelegate.
		/// </summary>
		// Token: 0x06000372 RID: 882 RVA: 0x0000CEE0 File Offset: 0x0000BEE0
		internal void ValidateUpdateDelegate()
		{
			if (this.delegateFolderPermissions.Any<KeyValuePair<string, DelegatePermissions.DelegateFolderPermission>>((KeyValuePair<string, DelegatePermissions.DelegateFolderPermission> kvp) => kvp.Value.PermissionLevel == DelegateFolderPermissionLevel.Custom && !kvp.Value.IsExistingPermissionLevelCustom))
			{
				throw new ServiceValidationException(Strings.CannotSetDelegateFolderPermissionLevelToCustom);
			}
		}

		// Token: 0x04000170 RID: 368
		private Dictionary<string, DelegatePermissions.DelegateFolderPermission> delegateFolderPermissions;

		/// <summary>
		/// Represents a folder's DelegateFolderPermissionLevel
		/// </summary>
		// Token: 0x0200004D RID: 77
		private class DelegateFolderPermission
		{
			/// <summary>
			/// Intializes this DelegateFolderPermission.
			/// </summary>
			/// <param name="permissionLevel">The DelegateFolderPermissionLevel</param>
			// Token: 0x06000375 RID: 885 RVA: 0x0000CF1C File Offset: 0x0000BF1C
			internal void Initialize(DelegateFolderPermissionLevel permissionLevel)
			{
				this.PermissionLevel = permissionLevel;
				this.IsExistingPermissionLevelCustom = permissionLevel == DelegateFolderPermissionLevel.Custom;
			}

			/// <summary>
			/// Resets this DelegateFolderPermission.
			/// </summary>
			// Token: 0x06000376 RID: 886 RVA: 0x0000CF2F File Offset: 0x0000BF2F
			internal void Reset()
			{
				this.Initialize(DelegateFolderPermissionLevel.None);
			}

			/// <summary>
			/// Gets or sets the delegate user's permission on a principal's folder.
			/// </summary>
			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000377 RID: 887 RVA: 0x0000CF38 File Offset: 0x0000BF38
			// (set) Token: 0x06000378 RID: 888 RVA: 0x0000CF40 File Offset: 0x0000BF40
			internal DelegateFolderPermissionLevel PermissionLevel { get; set; }

			/// <summary>
			/// Gets IsExistingPermissionLevelCustom.
			/// </summary>
			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000379 RID: 889 RVA: 0x0000CF49 File Offset: 0x0000BF49
			// (set) Token: 0x0600037A RID: 890 RVA: 0x0000CF51 File Offset: 0x0000BF51
			internal bool IsExistingPermissionLevelCustom { get; private set; }
		}
	}
}
