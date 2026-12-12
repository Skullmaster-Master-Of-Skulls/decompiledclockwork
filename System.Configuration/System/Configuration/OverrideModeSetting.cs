using System;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000074 RID: 116
	internal struct OverrideModeSetting
	{
		// Token: 0x06000481 RID: 1153 RVA: 0x00018B74 File Offset: 0x00016D74
		static OverrideModeSetting()
		{
			OverrideModeSetting.SectionDefault._mode = 1;
			OverrideModeSetting.LocationDefault = default(OverrideModeSetting);
			OverrideModeSetting.LocationDefault._mode = 0;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00018BA4 File Offset: 0x00016DA4
		internal static OverrideModeSetting CreateFromXmlReadValue(bool allowOverride)
		{
			OverrideModeSetting overrideModeSetting = default(OverrideModeSetting);
			overrideModeSetting.SetMode(allowOverride ? OverrideMode.Inherit : OverrideMode.Deny);
			overrideModeSetting._mode |= 64;
			return overrideModeSetting;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00018BD8 File Offset: 0x00016DD8
		internal static OverrideModeSetting CreateFromXmlReadValue(OverrideMode mode)
		{
			OverrideModeSetting overrideModeSetting = default(OverrideModeSetting);
			overrideModeSetting.SetMode(mode);
			overrideModeSetting._mode |= 128;
			return overrideModeSetting;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00018C08 File Offset: 0x00016E08
		internal static OverrideMode ParseOverrideModeXmlValue(string value, XmlUtil xmlUtil)
		{
			if (value == "Inherit")
			{
				return OverrideMode.Inherit;
			}
			if (value == "Allow")
			{
				return OverrideMode.Allow;
			}
			if (!(value == "Deny"))
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_section_override_mode_attribute_invalid"), xmlUtil);
			}
			return OverrideMode.Deny;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00018C54 File Offset: 0x00016E54
		internal static bool CanUseSameLocationTag(OverrideModeSetting x, OverrideModeSetting y)
		{
			bool flag = x.OverrideMode == y.OverrideMode;
			if (flag)
			{
				if ((x._mode & 48) != 0)
				{
					flag = OverrideModeSetting.IsMatchingApiChangedLocationTag(x, y);
				}
				else if ((y._mode & 48) != 0)
				{
					flag = OverrideModeSetting.IsMatchingApiChangedLocationTag(y, x);
				}
				else
				{
					flag = ((x._mode & 192) == 0 && (y._mode & 192) == 0) || (x._mode & 192) == (y._mode & 192);
				}
			}
			return flag;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00018CE0 File Offset: 0x00016EE0
		private static bool IsMatchingApiChangedLocationTag(OverrideModeSetting x, OverrideModeSetting y)
		{
			bool flag = false;
			if ((y._mode & 48) != 0)
			{
				flag = (x._mode & 48) == (y._mode & 48);
			}
			else if ((y._mode & 192) != 0)
			{
				flag = ((x._mode & 16) != 0 && (y._mode & 64) != 0) || ((x._mode & 32) != 0 && (y._mode & 128) > 0);
			}
			return flag;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00018D58 File Offset: 0x00016F58
		internal bool IsDefaultForSection
		{
			get
			{
				OverrideMode overrideMode = this.OverrideMode;
				return overrideMode == OverrideMode.Allow || overrideMode == OverrideMode.Inherit;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00018D78 File Offset: 0x00016F78
		internal bool IsDefaultForLocationTag
		{
			get
			{
				OverrideModeSetting locationDefault = OverrideModeSetting.LocationDefault;
				return locationDefault.OverrideMode == this.OverrideMode && (this._mode & 48) == 0 && (this._mode & 192) == 0;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00018DB6 File Offset: 0x00016FB6
		internal bool IsLocked
		{
			get
			{
				return this.OverrideMode == OverrideMode.Deny;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00018DC4 File Offset: 0x00016FC4
		internal string LocationTagXmlString
		{
			get
			{
				string text = string.Empty;
				bool flag = false;
				bool flag2 = false;
				if ((this._mode & 48) != 0)
				{
					flag2 = (this._mode & 16) > 0;
					flag = true;
				}
				else if ((this._mode & 192) != 0)
				{
					flag2 = (this._mode & 64) > 0;
					flag = true;
				}
				if (flag)
				{
					string text2;
					string text3;
					if (flag2)
					{
						text2 = "allowOverride";
						text3 = (this.AllowOverride ? "true" : "false");
					}
					else
					{
						text2 = "overrideMode";
						text3 = this.OverrideModeXmlValue;
					}
					text = string.Format(CultureInfo.InvariantCulture, "{0}=\"{1}\"", new object[] { text2, text3 });
				}
				return text;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00018E6C File Offset: 0x0001706C
		internal string OverrideModeXmlValue
		{
			get
			{
				switch (this.OverrideMode)
				{
				case OverrideMode.Inherit:
					return "Inherit";
				case OverrideMode.Allow:
					return "Allow";
				case OverrideMode.Deny:
					return "Deny";
				default:
					return null;
				}
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00018EA7 File Offset: 0x000170A7
		internal void ChangeModeInternal(OverrideMode mode)
		{
			this.SetMode(mode);
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00018EB0 File Offset: 0x000170B0
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00018EBB File Offset: 0x000170BB
		internal OverrideMode OverrideMode
		{
			get
			{
				return (OverrideMode)(this._mode & 15);
			}
			set
			{
				this.VerifyConsistentChangeModel(32);
				this.SetMode(value);
				this._mode |= 32;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00018EDC File Offset: 0x000170DC
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00018F03 File Offset: 0x00017103
		internal bool AllowOverride
		{
			get
			{
				bool flag = true;
				OverrideMode overrideMode = this.OverrideMode;
				if (overrideMode > OverrideMode.Allow)
				{
					if (overrideMode == OverrideMode.Deny)
					{
						flag = false;
					}
				}
				else
				{
					flag = true;
				}
				return flag;
			}
			set
			{
				this.VerifyConsistentChangeModel(16);
				this.SetMode(value ? OverrideMode.Inherit : OverrideMode.Deny);
				this._mode |= 16;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00018F2A File Offset: 0x0001712A
		private void SetMode(OverrideMode mode)
		{
			this._mode = (byte)mode;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00018F34 File Offset: 0x00017134
		private void VerifyConsistentChangeModel(byte required)
		{
			byte b = this._mode & 48;
			if (b != 0 && b != required)
			{
				throw new ConfigurationErrorsException(SR.GetString("Cannot_change_both_AllowOverride_and_OverrideMode"));
			}
		}

		// Token: 0x040002B6 RID: 694
		private const byte ApiDefinedLegacy = 16;

		// Token: 0x040002B7 RID: 695
		private const byte ApiDefinedNewMode = 32;

		// Token: 0x040002B8 RID: 696
		private const byte ApiDefinedAny = 48;

		// Token: 0x040002B9 RID: 697
		private const byte XmlDefinedLegacy = 64;

		// Token: 0x040002BA RID: 698
		private const byte XmlDefinedNewMode = 128;

		// Token: 0x040002BB RID: 699
		private const byte XmlDefinedAny = 192;

		// Token: 0x040002BC RID: 700
		private const byte ModeMask = 15;

		// Token: 0x040002BD RID: 701
		private byte _mode;

		// Token: 0x040002BE RID: 702
		internal static OverrideModeSetting SectionDefault = default(OverrideModeSetting);

		// Token: 0x040002BF RID: 703
		internal static OverrideModeSetting LocationDefault;
	}
}
