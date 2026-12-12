using System;
using System.Collections;
using System.Drawing;
using Spire.DataExport.CollectionEditors;

namespace Spire.DataExport.Utils
{
	/// <summary>Class represents a name-value pairs similar to an information file(INI).</summary>
	/// <remarks>Provides PropertyGrid support and
	/// support for sub-setings.</remarks>
	// Token: 0x02000232 RID: 562
	public class IniSetting : CollectionBase
	{
		/// <summary>
		/// Parent object is set with the Add method.
		/// </summary>
		/// <value>Parent object</value>
		/// <remarks>Could be a IniSection ,IniSetting or IniSettings</remarks>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x000B65E8 File Offset: 0x000B55E8
		public object Parent
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜆ;
			}
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <remarks>Every Setting object should have a name.</remarks>
		/// <param name="settingName">The name of the setting.</param>
		// Token: 0x060010DF RID: 4319 RVA: 0x000B662C File Offset: 0x000B562C
		public IniSetting(string settingName)
		{
			int num = 14;
			this.ᜁ = "";
			this.ᜂ = "";
			this.ᜃ = "";
			this.ᜄ = HyperlinksCollectionEditor.b("漩䄫席䐯䬱", num);
			this.ᜈ = true;
			base..ctor();
			this.ᜁ = settingName;
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <remarks>Default constructor is required for the propertyBrowser 
		/// collection editor to add an item.</remarks>
		// Token: 0x060010E0 RID: 4320 RVA: 0x000B668C File Offset: 0x000B568C
		public IniSetting()
		{
			int num = 4;
			this.ᜁ = "";
			this.ᜂ = "";
			this.ᜃ = "";
			this.ᜄ = HyperlinksCollectionEditor.b("攟伡吣別儧", num);
			this.ᜈ = true;
			base..ctor();
			this.ᜁ = HyperlinksCollectionEditor.b("攟伡吣別儧", num);
			this.Value = HyperlinksCollectionEditor.b("攟伡吣別儧", num);
		}

		/// <summary>
		/// Sets or returns the value of the setting
		/// </summary>	
		/// <remarks>The setting type is determined when the value is set. 
		/// This should be the only way we set a value.</remarks>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x000B6778 File Offset: 0x000B5778
		// (set) Token: 0x060010E1 RID: 4321 RVA: 0x000B670C File Offset: 0x000B570C
		public object Value
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜀ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜅ = value.GetType();
				this.ᜄ = value.GetType().Name;
				this.ᜀ = value;
				this.ᜉ.ᜄ = true;
			}
		}

		/// <summary>
		/// The Setting name.
		/// </summary>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x000B67BC File Offset: 0x000B57BC
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x000B6800 File Offset: 0x000B5800
		public string Name
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Extra string information associated with the setting.
		/// </summary>
		/// <remarks>Used internally to save controls tag data.</remarks>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000B6844 File Offset: 0x000B5844
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x000B6888 File Offset: 0x000B5888
		public string Tag
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜂ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// An optional description of the setting.
		/// </summary>
		/// <remarks>Will be displayed in PropertyGrid.</remarks>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x000B68CC File Offset: 0x000B58CC
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x000B6910 File Offset: 0x000B5910
		public string Description
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜃ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Sets or returns the visibility in the PropertyGrid control.
		/// </summary>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x000B6954 File Offset: 0x000B5954
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x000B6998 File Offset: 0x000B5998
		public bool DisplayInPG
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜈ;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Can we change a setting in the Property Grid or not.
		/// </summary>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x000B69DC File Offset: 0x000B59DC
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x000B6A20 File Offset: 0x000B5A20
		public bool ReadonlyInPG
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜇ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>Read-only. Returns a string type name.</summary>
		/// <remarks>Used internally to track the object type.</remarks>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x000B6A64 File Offset: 0x000B5A64
		public string TypeName
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜄ;
			}
		}

		/// <summary>Read-only. Returns the value type.</summary>
		/// <remarks>Used internally</remarks>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x000B6AA8 File Offset: 0x000B5AA8
		public Type OriginalType
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
			}
		}

		/// <summary>
		/// Conversion to IniSettings collection.
		/// A setting can act as a DataSource if it is a IniSettings collection.
		/// </summary>
		// Token: 0x060010EF RID: 4335 RVA: 0x000B6AEC File Offset: 0x000B5AEC
		public IniSettings ToDataSource()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this;
		}

		/// <summary>
		/// Access to Setting in a sub-IniSettings by index.
		/// </summary>
		// Token: 0x1700026E RID: 622
		public IniSetting this[int itemNumber]
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return ((IniSettings)this.ᜀ)[itemNumber];
			}
		}

		/// <summary>
		/// Access to Setting in a sub-IniSettings by name.
		/// </summary>
		// Token: 0x1700026F RID: 623
		public IniSetting this[string itemName]
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return ((IniSettings)this.ᜀ)[itemName];
			}
		}

		/// <summary>
		/// Implicit conversion to IniSettings collection.
		/// A setting can act as a section to contain a collection of more settings.
		/// </summary>
		/// <exception cref="T:System.ApplicationException">Thrown when something
		/// unexpected happens.</exception>
		// Token: 0x060010F2 RID: 4338 RVA: 0x000B6BC8 File Offset: 0x000B5BC8
		public static implicit operator IniSettings(IniSetting v)
		{
			int num = 14;
			if (v.ᜄ != HyperlinksCollectionEditor.b("挩䈫䜭振圱䀳䈵儷吹嬻䴽", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("搩䌫อ匯崱娳䀵崷䠹伻圽⼿ⱁ摃⁅㩇╉⅋湍", num) + v.ᜄ + HyperlinksCollectionEditor.b("\u0a29堫䄭\u102f笱娳張欷弹䠻䨽⤿ⱁ⍃㕅晇", num));
				}
			}
			if (true)
			{
			}
			return (IniSettings)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to IniSection.
		/// A setting can be a sub-section to contain a collection of more settings.
		/// </summary>
		/// <exception cref="T:System.ApplicationException">Thrown when something
		/// unexpected happens.</exception>
		// Token: 0x060010F3 RID: 4339 RVA: 0x000B6C64 File Offset: 0x000B5C64
		public static implicit operator IniSection(IniSetting v)
		{
			int num = 4;
			if (v.ᜄ != HyperlinksCollectionEditor.b("椟䰡䴣甥䴧䤩堫䜭弯就", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("渟䴡У䔥䜧䐩娫䬭䈯䄱崳夵嘷ᨹ娻䰽⼿⽁摃", num) + v.ᜄ + HyperlinksCollectionEditor.b("\u001f嘡䬣إ愧䐩䔫紭唯儱䀳張圷吹ሻ", num));
				}
			}
			return (IniSection)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to bool.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F4 RID: 4340 RVA: 0x000B6D00 File Offset: 0x000B5D00
		public static implicit operator bool(IniSetting v)
		{
			int num = 17;
			if (v.ᜄ != HyperlinksCollectionEditor.b("漬䀮帰弲倴嘶圸", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("挬䀮ᄰ倲娴夶伸帺似䰾⡀ⱂ⭄杆⽈㥊≌≎煐", num) + v.ᜄ + HyperlinksCollectionEditor.b("ബ嬮帰ጲ圴堶嘸场ጼ", num));
				}
			}
			return (bool)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to byte.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F5 RID: 4341 RVA: 0x000B6D9C File Offset: 0x000B5D9C
		public static implicit operator byte(IniSetting v)
		{
			int num = 18;
			if (v.ᜄ != HyperlinksCollectionEditor.b("氭䤯䘱儳", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("怭弯ሱ圳夵嘷䰹夻䰽㌿⭁⭃⡅桇ⱉ㹋⅍㵏牑", num) + v.ᜄ + HyperlinksCollectionEditor.b("อ䐯崱ᐳ吵䄷丹夻\u103d", num));
				}
			}
			return (byte)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to char.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F6 RID: 4342 RVA: 0x000B6E38 File Offset: 0x000B5E38
		public static implicit operator char(IniSetting v)
		{
			int num = 9;
			if (true)
			{
			}
			if (v.ᜄ != HyperlinksCollectionEditor.b("昤伦䠨太", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("欤䠦न䠪䈬䄮䜰嘲䜴䐶倸吺匼Ἶ❀ㅂ⩄⩆楈", num) + v.ᜄ + HyperlinksCollectionEditor.b("Ԥ匦䘨ପ丬䜮倰䄲\u1b34", num));
				}
			}
			return (char)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to DateTime.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F7 RID: 4343 RVA: 0x000B6ED4 File Offset: 0x000B5ED4
		public static implicit operator DateTime(IniSetting v)
		{
			int num = 13;
			if (v.ᜄ != HyperlinksCollectionEditor.b("洨䨪夬䨮攰娲場制", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("木䐪ബ䰮帰崲䌴制䬸䠺吼倾⽀捂⍄㕆♈♊浌", num) + v.ᜄ + HyperlinksCollectionEditor.b("न弪䈬༮田刲䄴制洸刺值娾潀", num));
				}
			}
			return (DateTime)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Decimal.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F8 RID: 4344 RVA: 0x000B6F70 File Offset: 0x000B5F70
		public static implicit operator decimal(IniSetting v)
		{
			int num = 9;
			if (v.ᜄ != HyperlinksCollectionEditor.b("愤䈦䨨䈪䀬丮崰", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("欤䠦न䠪䈬䄮䜰嘲䜴䐶倸吺匼Ἶ❀ㅂ⩄⩆楈", num) + v.ᜄ + HyperlinksCollectionEditor.b("Ԥ匦䘨ପ椬䨮到娲場嘶唸ᔺ", num));
				}
			}
			if (true)
			{
			}
			return (decimal)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to double.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010F9 RID: 4345 RVA: 0x000B700C File Offset: 0x000B600C
		public static implicit operator double(IniSetting v)
		{
			int num = 19;
			if (v.ᜄ != HyperlinksCollectionEditor.b("欮帰䘲圴嬶尸", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("愮帰ጲ嘴堶圸䴺堼䴾㉀⩂⩄⥆楈ⵊ㽌⁎㱐獒", num) + v.ᜄ + HyperlinksCollectionEditor.b("༮䔰尲ᔴ猶嘸为弼匾⑀浂", num));
				}
			}
			if (true)
			{
			}
			return (double)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Int16.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FA RID: 4346 RVA: 0x000B70A8 File Offset: 0x000B60A8
		public static implicit operator short(IniSetting v)
		{
			int num = 8;
			if (v.ᜄ != HyperlinksCollectionEditor.b("洣䠥尧ᬩᨫ", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("樣䤥\u0827䤩䌫䀭䘯圱䘳䔵儷唹刻ḽ☿ぁ⭃⭅桇", num) + v.ᜄ + HyperlinksCollectionEditor.b("У別䜧\u0a29攫䀭䐯\u0331ȳᠵ", num));
				}
			}
			return (short)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Int32.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FB RID: 4347 RVA: 0x000B7144 File Offset: 0x000B6144
		public static implicit operator int(IniSetting v)
		{
			int num = 5;
			if (v.ᜄ != HyperlinksCollectionEditor.b("栠䴢儤ᐦᬨ", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("漠䰢Ԥ䐦䘨䔪嬬䨮䌰䀲尴堶圸\u1b3a嬼䴾⹀⹂敄", num) + v.ᜄ + HyperlinksCollectionEditor.b("Ġ圢䨤ܦ怨䔪夬\u1c2e\u0330ᴲ", num));
				}
			}
			return (int)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Int64.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FC RID: 4348 RVA: 0x000B71E0 File Offset: 0x000B61E0
		public static implicit operator long(IniSetting v)
		{
			int num = 9;
			if (v.ᜄ != HyperlinksCollectionEditor.b("氤䤦崨ᴪ\u192c", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("欤䠦न䠪䈬䄮䜰嘲䜴䐶倸吺匼Ἶ❀ㅂ⩄⩆楈", num) + v.ᜄ + HyperlinksCollectionEditor.b("Ԥ匦䘨ପ搬䄮䔰ԲĴ\u1936", num));
				}
			}
			return (long)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Single.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FD RID: 4349 RVA: 0x000B727C File Offset: 0x000B627C
		public static implicit operator float(IniSetting v)
		{
			int num = 12;
			if (v.ᜄ != HyperlinksCollectionEditor.b("笧䌩䈫䤭尯圱", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("昧䔩ఫ䴭弯就䈳匵䨷䤹唻儽⸿扁≃㑅❇❉汋", num) + v.ᜄ + HyperlinksCollectionEditor.b("\u0827帩䌫อ振嬱娳儵吷弹ሻ", num));
				}
			}
			return (float)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to UInt16.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FE RID: 4350 RVA: 0x000B7318 File Offset: 0x000B6318
		public static implicit operator ushort(IniSetting v)
		{
			int num = 1;
			if (true)
			{
			}
			if (v.ᜄ != HyperlinksCollectionEditor.b("䠜嘞传圢ᐤᄦ", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("匜瀞Ġ䀢䨤䤦弨个弬尮堰尲嬴᜶弸䤺刼刾慀", num) + v.ᜄ + HyperlinksCollectionEditor.b("㴜欞丠\u0322瀤渦䜨弪\u1c2c\u192eἰ", num));
				}
			}
			return (ushort)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to UInt32.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x060010FF RID: 4351 RVA: 0x000B73B4 File Offset: 0x000B63B4
		public static implicit operator uint(IniSetting v)
		{
			int num = 6;
			if (v.ᜄ != HyperlinksCollectionEditor.b("眡洣䠥尧\u1929ḫ", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("氡䬣إ䬧䔩䈫堭唯䀱䜳張圷吹᰻堽㈿ⵁ⥃晅", num) + v.ᜄ + HyperlinksCollectionEditor.b("ȡ倣䤥\u0827缩攫䀭䐯ıسᠵ", num));
				}
			}
			return (uint)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to UInt64.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001100 RID: 4352 RVA: 0x000B7450 File Offset: 0x000B6450
		public static implicit operator ulong(IniSetting v)
		{
			int num = 6;
			if (v.ᜄ != HyperlinksCollectionEditor.b("眡洣䠥尧\u1c29ᠫ", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("氡䬣إ䬧䔩䈫堭唯䀱䜳張圷吹᰻堽㈿ⵁ⥃晅", num) + v.ᜄ + HyperlinksCollectionEditor.b("ȡ倣䤥\u0827缩攫䀭䐯б3ᠵ", num));
				}
			}
			return (ulong)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to string.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001101 RID: 4353 RVA: 0x000B74EC File Offset: 0x000B64EC
		public static implicit operator string(IniSetting v)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return v.ᜀ.ToString();
		}

		/// <summary>
		/// Implicit conversion to ArrayList.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001102 RID: 4354 RVA: 0x000B7534 File Offset: 0x000B6534
		public static implicit operator ArrayList(IniSetting v)
		{
			int num = 14;
			if (v.ᜄ != HyperlinksCollectionEditor.b("欩師尭儯䬱砳張䬷丹", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("搩䌫อ匯崱娳䀵崷䠹伻圽⼿ⱁ摃⁅㩇╉⅋湍", num) + v.ᜄ + HyperlinksCollectionEditor.b("\u0a29堫䄭\u102f猱䘳䐵夷䌹瀻圽㌿㙁橃", num));
				}
			}
			return (ArrayList)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Color.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001103 RID: 4355 RVA: 0x000B75D0 File Offset: 0x000B65D0
		public static implicit operator Color(IniSetting v)
		{
			int num = 19;
			if (v.ᜄ != HyperlinksCollectionEditor.b("氮帰弲娴䔶", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("愮帰ጲ嘴堶圸䴺堼䴾㉀⩂⩄⥆楈ⵊ㽌⁎㱐獒", num) + v.ᜄ + HyperlinksCollectionEditor.b("༮䔰尲ᔴ琶嘸场刼䴾潀", num));
				}
			}
			return (Color)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Font.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001104 RID: 4356 RVA: 0x000B766C File Offset: 0x000B666C
		public static implicit operator Font(IniSetting v)
		{
			int num = 6;
			if (v.ᜄ != HyperlinksCollectionEditor.b("搡䬣䠥尧", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("氡䬣إ䬧䔩䈫堭唯䀱䜳張圷吹᰻堽㈿ⵁ⥃晅", num) + v.ᜄ + HyperlinksCollectionEditor.b("ȡ倣䤥\u0827氩䌫䀭䐯\u1c31", num));
				}
			}
			return (Font)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Size.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001105 RID: 4357 RVA: 0x000B7708 File Offset: 0x000B6708
		public static implicit operator Size(IniSetting v)
		{
			int num = 5;
			if (true)
			{
			}
			if (v.ᜄ != HyperlinksCollectionEditor.b("爠䨢弤䈦", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("漠䰢Ԥ䐦䘨䔪嬬䨮䌰䀲尴堶圸\u1b3a嬼䴾⹀⹂敄", num) + v.ᜄ + HyperlinksCollectionEditor.b("Ġ圢䨤ܦ稨䈪圬䨮ἰ", num));
				}
			}
			return (Size)v.ᜀ;
		}

		/// <summary>
		/// Implicit conversion to Point.
		/// Conversion to original type only.
		/// </summary>
		/// <remarks>To return an Object type use the Value property.</remarks>
		/// <exception cref="T:System.Exception">Thrown when no conversion is possible.</exception>
		// Token: 0x06001106 RID: 4358 RVA: 0x000B77A4 File Offset: 0x000B67A4
		public static implicit operator Point(IniSetting v)
		{
			int num = 16;
			if (v.ᜄ != HyperlinksCollectionEditor.b("簫䄭夯就䀳", num))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new Exception(HyperlinksCollectionEditor.b("戫䄭\u102f儱嬳堵丷弹主䴽⤿ⵁ⩃晅⹇㡉⍋⍍灏", num) + v.ᜄ + HyperlinksCollectionEditor.b("ఫ娭弯ሱ搳夵儷吹䠻\u103d", num));
				}
			}
			return (Point)v.ᜀ;
		}

		// Token: 0x04000C18 RID: 3096
		private object ᜀ;

		// Token: 0x04000C19 RID: 3097
		private bool[] \u25D9\u007F\u0083\u0080;

		// Token: 0x04000C1A RID: 3098
		private string ᜁ;

		// Token: 0x04000C1B RID: 3099
		private string ᜂ;

		// Token: 0x04000C1C RID: 3100
		private string ᜃ;

		// Token: 0x04000C1D RID: 3101
		private string ᜄ;

		// Token: 0x04000C1E RID: 3102
		private Type ᜅ;

		// Token: 0x04000C1F RID: 3103
		internal object ᜆ;

		// Token: 0x04000C20 RID: 3104
		private bool ᜇ;

		// Token: 0x04000C21 RID: 3105
		private bool ᜈ;

		// Token: 0x04000C22 RID: 3106
		internal XMLSetting ᜉ;
	}
}
