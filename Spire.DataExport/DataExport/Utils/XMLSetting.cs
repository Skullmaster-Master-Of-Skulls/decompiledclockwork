using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Spire.DataExport.CollectionEditors;

namespace Spire.DataExport.Utils
{
	/// <summary>
	/// Top-level class.
	/// Provides a way to save application settings to xml file format.
	/// </summary>
	/// <remarks>
	/// Used to replace the standard Windows INI file format.
	/// Sections are named categories to hold collections of settings.
	/// Settings are name-value pairs able to store many different data types.
	/// </remarks>
	/// <example>
	/// Create an instance of the XMLSettings class.
	/// <code>
	/// MySettings = new XMLSettings("MySettings.xml")
	/// MySettings = new XMLSettings("C:\\MySettings[.xml]")</code>
	/// Load the file.
	/// <code>
	/// bool loaded = MySettings.Load([File]);</code>
	/// Return a setting passing a default value.
	/// If the value exists then the existing setting is returned.
	/// <code>
	/// BackColor = MySettings.GetVal("FormSettings","BackColor",BackColor);</code>
	/// Set a value passing a section, name and value.
	/// Value and section will be created if needed.
	/// <code>
	/// MySettings.SetVal("FormSettings","Left",Left);</code>
	/// Return the same value with 2 different notations.
	/// <code>
	/// ret = MySettings.GetVal("FormSettings","Left");
	/// ret = MySettings.Sections["FormSettings"]["Left"];</code>
	/// Add a collection of Settings.
	/// <code>
	/// IniSettings SubSettings1 = new IniSettings(MySettings);			
	/// SubSettings1.Add("S1","SubSettings1 test");
	/// SubSettings1.Add("S2",1234);
	/// SubSettings1.Add("S3",true);
	/// MySettings.SetVal("Coll","SubSettings1",SubSettings1);</code>
	/// Access a sub-setting in that section.
	/// <code>
	/// bret = MySettings.Sections["Coll"]["SubSettings1"]["S3"];</code>
	/// Use as a Datasource.
	/// <code>
	/// list1.DisplayMember = "Name";
	/// list1.DataSource = MySettings.Sections["Coll"]["SubSettings1"].ToDataSource();</code>
	/// </example>
	// Token: 0x0200023B RID: 571
	public class XMLSetting
	{
		/// <summary>
		/// Reurns the comments at the top of the XML
		/// after having read the file.
		/// </summary>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x000BAB40 File Offset: 0x000B9B40
		public string XmlComments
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
				return this.XmlComments;
			}
		}

		/// <summary>
		/// Indicates when the settings have changed and need to saved or re-read.
		/// </summary>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x000BAB84 File Offset: 0x000B9B84
		public bool Dirty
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

		/// <summary>
		/// Access to the collection of Sections.
		/// </summary>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000BABC8 File Offset: 0x000B9BC8
		// (set) Token: 0x06001155 RID: 4437 RVA: 0x000BAC0C File Offset: 0x000B9C0C
		public IniSections Sections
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>Constructor with no file specified.</summary>
		// Token: 0x06001156 RID: 4438 RVA: 0x000BAC50 File Offset: 0x000B9C50
		public XMLSetting()
		{
			this.ᜀ = new IniSections(this);
		}

		/// <summary>
		/// Constructor with file name specified.
		/// </summary>
		/// <remarks> Passing only a file name without a path will result
		///  in the file being saved in the same folder as this DLL.
		/// </remarks>
		/// <param name="fileName">Full path and file name.</param>
		/// <exception cref="T:System.ApplicationException">Thrown when the specified
		/// folder does not exist.</exception>/// 
		// Token: 0x06001157 RID: 4439 RVA: 0x000BAC70 File Offset: 0x000B9C70
		public XMLSetting(string fileName)
		{
			try
			{
				this.ᜀ = new IniSections(this);
				this.ᜂ = this.ᜀ();
				this.ᜁ = this.ᜀ(fileName);
			}
			catch
			{
				throw;
			}
		}

		/// <summary>
		/// Removes a Setting with a specific name.
		/// </summary>
		/// <param name="sectionName">Section name</param>
		/// <param name="settingName">Setting name</param>
		/// <exception cref="T:System.NullReferenceException">Thrown when the specified
		/// section or setting does not exist.</exception>/// 
		// Token: 0x06001158 RID: 4440 RVA: 0x000BACC0 File Offset: 0x000B9CC0
		public void Remove(string sectionName, string settingName)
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
			this.Sections[sectionName].Settings.Remove(settingName);
		}

		/// <summary>
		/// Removes a Section with a specific name.
		/// </summary>
		/// <param name="sectionName">The name of the section</param>
		/// <exception cref="T:System.NullReferenceException">Thrown when the specified
		/// section does not exist.</exception>/// 
		// Token: 0x06001159 RID: 4441 RVA: 0x000BAD14 File Offset: 0x000B9D14
		public void Remove(string sectionName)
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
			this.Sections.Remove(sectionName);
		}

		/// <summary>
		/// Creates a section and setting as needed then assigns a value.
		/// </summary>
		/// <param name="sectionName">Section name</param>
		/// <param name="settingName">Setting name</param>
		/// <param name="oValue">Oject supporting many data types</param>
		/// <returns>The setting object.</returns>
		// Token: 0x0600115A RID: 4442 RVA: 0x000BAD5C File Offset: 0x000B9D5C
		public IniSetting SetVal(string sectionName, string settingName, object oValue)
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
			IniSetting iniSetting = this.Sections.Add(sectionName).Settings.Add(settingName);
			iniSetting.Value = oValue;
			return iniSetting;
		}

		/// <summary>
		/// Creates a section and setting as needed then assigns a value.
		/// </summary>
		/// <param name="sectionName">Section name</param>
		/// <param name="settingName">Setting name</param>
		/// <param name="oValue">Oject supporting many data types</param>
		/// <param name="description">A description of the setting</param>
		/// <returns>The setting object.</returns>
		// Token: 0x0600115B RID: 4443 RVA: 0x000BADB8 File Offset: 0x000B9DB8
		public IniSetting SetVal(string sectionName, string settingName, object oValue, string description)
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
			IniSetting iniSetting = this.SetVal(sectionName, settingName, oValue);
			iniSetting.Description = description;
			return iniSetting;
		}

		/// <summary>
		/// Gets the IniSetting object by name.
		/// </summary>
		/// <param name="sectionName">Section name</param>
		/// <param name="settingName">Setting name</param>
		/// <returns>The setting object.</returns>
		// Token: 0x0600115C RID: 4444 RVA: 0x000BAE08 File Offset: 0x000B9E08
		public IniSetting GetVal(string sectionName, string settingName)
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
			return this.Sections[sectionName].Settings[settingName];
		}

		/// <summary>
		/// Gets the IniSetting object by name passing a default.
		/// </summary>
		/// <remarks>Default value will only be assigned if the setting does not exist.</remarks>
		/// <param name="sectionName">Section name</param>
		/// <param name="settingName">Setting name</param>
		/// <param name="oDefault">Default value</param>
		/// <returns>The setting object.</returns>
		// Token: 0x0600115D RID: 4445 RVA: 0x000BAE5C File Offset: 0x000B9E5C
		public IniSetting GetVal(string sectionName, string settingName, object oDefault)
		{
			IniSetting iniSetting;
			for (;;)
			{
				IniSection iniSection = this.ᜀ.Add(sectionName);
				iniSetting = iniSection.Settings[settingName];
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						iniSetting = iniSection.Settings.Add(settingName);
						iniSetting.ᜉ = this;
						iniSetting.Value = oDefault;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return iniSetting;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						return iniSetting;
					case 2:
						if (iniSetting == null)
						{
							num = 0;
							continue;
						}
						return iniSetting;
					}
					break;
				}
			}
			return iniSetting;
		}

		/// <summary>
		/// Sets or returns the folder the file will be stored in.
		/// </summary>
		/// <remarks>Once set, you can just provide the file name without the path. 
		/// The value can be overridden by passing a fully dqualified path and file.</remarks>
		/// <exception cref="T:System.ApplicationException">Thrown when the path is nat valid.</exception>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x000BAF04 File Offset: 0x000B9F04
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x000BAF48 File Offset: 0x000B9F48
		public string PathToXmlFile
		{
			get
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
				return this.ᜆ;
			}
			set
			{
				int num = 8;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00CC:
					num2 = 1;
					break;
				case 1:
					goto IL_0029;
				default:
					goto IL_0029;
				}
				for (;;)
				{
					IL_0031:
					switch (num2)
					{
					case 0:
						goto IL_00B1;
					case 1:
						goto IL_00D7;
					case 2:
						num2 = 0;
						continue;
					case 3:
						if (Directory.Exists(this.ᜆ))
						{
							num2 = 2;
							continue;
						}
						goto IL_0075;
					}
					goto IL_0047;
				}
				IL_0075:
				throw new ApplicationException(HyperlinksCollectionEditor.b("戣䤥䐧丩䤫尭\u102f嘱嬳匵䬷ᨹ刻儽㐿扁⅃㹅ⅇ㥉㡋恍", num));
				IL_00B1:
				if (!this.ᜆ.EndsWith(HyperlinksCollectionEditor.b("砣", num)))
				{
					goto IL_00CC;
				}
				return;
				IL_00D7:
				this.ᜆ += HyperlinksCollectionEditor.b("砣", num);
				return;
				IL_0029:
				if (false)
				{
				}
				IL_0047:
				if (true)
				{
				}
				this.ᜆ = value;
				num2 = 3;
				goto IL_0031;
			}
		}

		/// <summary>
		/// Save the settings to the specified path and file.
		/// </summary>
		/// <param name="pathAndFileName">Full path and file.</param>
		/// <returns>True on success, False on failure.</returns>
		/// <exception cref="T:System.ApplicationException">Thrown when the path specified is nat valid.</exception>
		// Token: 0x06001160 RID: 4448 RVA: 0x000BB030 File Offset: 0x000BA030
		public bool Save(string pathAndFileName)
		{
			bool flag;
			try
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
				this.ᜁ = this.ᜀ(pathAndFileName);
				flag = this.Save();
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Save the settings to the specified path and file.
		/// </summary>
		/// <remarks>Using the file name specified during construction.</remarks>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001161 RID: 4449 RVA: 0x000BB098 File Offset: 0x000BA098
		public bool Save()
		{
			bool flag2;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				bool flag = this.ᜅ(this.ᜁ);
				this.ᜄ = flag;
				this.ᜅ = File.GetLastWriteTime(this.ᜁ);
				flag2 = flag;
			}
			catch
			{
				flag2 = false;
			}
			if (true)
			{
			}
			return flag2;
		}

		/// <summary>
		/// Loads the settings from the specified path and file.
		/// </summary>
		/// <param name="pathAndFileName">Full path and file.</param>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001162 RID: 4450 RVA: 0x000BB114 File Offset: 0x000BA114
		public bool Load(string pathAndFileName)
		{
			bool flag;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ = this.ᜀ(pathAndFileName);
				flag = this.Load();
			}
			catch
			{
				flag = false;
			}
			if (true)
			{
			}
			return flag;
		}

		/// <summary>
		/// Loads the settings from the specified path and file.
		/// </summary>
		/// <remarks>Using the file name specified during construction.</remarks>
		/// <returns>True on success, False on failure.</returns>
		// Token: 0x06001163 RID: 4451 RVA: 0x000BB17C File Offset: 0x000BA17C
		public bool Load()
		{
			bool flag2;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				bool flag = this.ᜄ(this.ᜁ);
				this.ᜄ = flag;
				this.ᜅ = File.GetLastWriteTime(this.ᜁ);
				flag2 = flag;
			}
			catch
			{
				flag2 = false;
			}
			if (true)
			{
			}
			return flag2;
		}

		/// <summary>
		/// Has the xml file changed since the last read or write?
		/// </summary>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x000BB1F8 File Offset: 0x000BA1F8
		public bool FileChanged
		{
			get
			{
				bool flag;
				try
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
					flag = this.ᜅ != File.GetLastWriteTime(this.ᜁ);
				}
				catch
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000BB264 File Offset: 0x000BA264
		private bool ᜅ(string A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				bool flag = true;
				this.LastXmlError = "";
				XmlTextWriter xmlTextWriter = new XmlTextWriter(A_0, null);
				try
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						xmlTextWriter.Formatting = Formatting.Indented;
						xmlTextWriter.WriteStartDocument(true);
						xmlTextWriter.WriteComment(HyperlinksCollectionEditor.b("爠匢䰤唦䰨Ԫ椬丮䔰刲瀴伶䤸吺似䬾慀\u1b42ࡄ\u0b46楈⡊≌ⅎ㝐㩒㉔≖⭘㩚⥜㙞\u0e60\u0d62䕤Ŧhݪ\u086c", num));
						xmlTextWriter.WriteComment(HyperlinksCollectionEditor.b("礠渢椤ܦ缨个弬尮堰尲嬴ਸ਼ସᔺ\u0d3c", num));
						xmlTextWriter.WriteStartElement(HyperlinksCollectionEditor.b("爠䘢䘤匦䀨䐪䌬尮", num));
						IEnumerator enumerator = this.Sections.GetEnumerator();
						try
						{
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_0151;
								case 3:
									num2 = 1;
									continue;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									IniSection iniSection = (IniSection)enumerator.Current;
									xmlTextWriter.WriteStartElement(HyperlinksCollectionEditor.b("爠䘢䘤匦䀨䐪䌬", num));
									xmlTextWriter.WriteAttributeString(HyperlinksCollectionEditor.b("漠䈢䠤䈦", num), iniSection.Name);
									this.ᜀ(iniSection.Settings, ref xmlTextWriter);
									xmlTextWriter.WriteEndElement();
									num2 = 2;
									continue;
								}
								}
								IL_0125:
								num2 = 4;
								continue;
								goto IL_0125;
							}
							IL_0151:;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								int num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_0199;
									case 2:
										if (disposable != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_019B;
									}
									break;
								}
							}
							IL_0199:
							IL_019B:;
						}
						break;
					}
					}
					xmlTextWriter.WriteEndElement();
				}
				catch (Exception ex)
				{
					this.LastXmlError = HyperlinksCollectionEditor.b("戠䈢䬤䤦䘨弪ബ堮䌰娲䄴制\u1938䠺堼䬾㕀⩂⭄⁆㩈敊浌", num) + ex.Message;
					flag = false;
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0205;
						case 2:
							xmlTextWriter.Close();
							num2 = 0;
							continue;
						}
						if (xmlTextWriter == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_0205:
					flag = true;
				}
				if (true)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000BB4DC File Offset: 0x000BA4DC
		private void ᜀ(IniSettings A_0, ref XmlTextWriter A_1)
		{
			int num = 13;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num2 = 31;
					for (;;)
					{
						IniSetting iniSetting;
						switch (num2)
						{
						case 0:
							goto IL_0322;
						case 1:
						{
							string typeName;
							if ((typeName = iniSetting.TypeName) != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_04C0;
						}
						case 2:
							goto IL_0492;
						case 3:
							num2 = 4;
							continue;
						case 4:
							goto IL_06DC;
						case 5:
							goto IL_0492;
						case 6:
							goto IL_0492;
						case 7:
							if (iniSetting != null)
							{
								num2 = 27;
								continue;
							}
							break;
						case 8:
							goto IL_0492;
						case 9:
							goto IL_0492;
						case 10:
							spr\u1DE5.ᜎ = new Dictionary<string, int>(11)
							{
								{
									HyperlinksCollectionEditor.b("怨䔪䐬簮吰䜲䄴帶圸尺丼", num),
									0
								},
								{
									HyperlinksCollectionEditor.b("怨䔪䐬簮吰倲䄴帶嘸唺", num),
									1
								},
								{
									HyperlinksCollectionEditor.b("栨太弬丮䠰缲尴䐶䴸", num),
									2
								},
								{
									HyperlinksCollectionEditor.b("樨䐪䄬䀮䌰", num),
									3
								},
								{
									HyperlinksCollectionEditor.b("漨䐪䌬嬮", num),
									4
								},
								{
									HyperlinksCollectionEditor.b("稨䈪圬䨮", num),
									5
								},
								{
									HyperlinksCollectionEditor.b("礨䐪䐬䄮䔰", num),
									6
								},
								{
									HyperlinksCollectionEditor.b("洨䨪夬䨮攰娲場制", num),
									7
								},
								{
									HyperlinksCollectionEditor.b("洨个丬䘮尰刲头", num),
									8
								},
								{
									HyperlinksCollectionEditor.b("洨䐪堬䴮崰嘲", num),
									9
								},
								{
									HyperlinksCollectionEditor.b("稨䈪䌬䠮崰嘲", num),
									10
								}
							};
							num2 = 34;
							continue;
						case 11:
							goto IL_0492;
						case 12:
							goto IL_0492;
						case 13:
							num2 = 16;
							continue;
						case 14:
							goto IL_0492;
						case 15:
							if (iniSetting.Description.Length > 0)
							{
								num2 = 23;
								continue;
							}
							goto IL_05CE;
						case 16:
							goto IL_04C0;
						case 17:
							num2 = 24;
							continue;
						case 18:
							goto IL_0492;
						case 19:
						{
							int num3;
							switch (num3)
							{
							case 0:
								this.ᜀ(iniSetting, ref A_1);
								num2 = 2;
								continue;
							case 1:
								A_1.WriteStartElement(HyperlinksCollectionEditor.b("稨个丬嬮堰尲嬴", num));
								A_1.WriteAttributeString(HyperlinksCollectionEditor.b("木䨪䀬䨮", num), iniSetting.Name);
								this.ᜀ(iniSetting.Settings, ref A_1);
								A_1.WriteEndElement();
								num2 = 8;
								continue;
							case 2:
								this.ᜀ(iniSetting, ref A_1);
								num2 = 18;
								continue;
							case 3:
							{
								Color color = iniSetting;
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), color.ToArgb().ToString());
								num2 = 32;
								continue;
							}
							case 4:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), this.ᜀ(iniSetting));
								num2 = 6;
								continue;
							case 5:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), this.ᜀ(iniSetting));
								num2 = 33;
								continue;
							case 6:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), this.ᜀ(iniSetting));
								num2 = 12;
								continue;
							case 7:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), iniSetting.ToString(DateTimeFormatInfo.InvariantInfo));
								num2 = 14;
								continue;
							case 8:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), iniSetting.ToString(NumberFormatInfo.InvariantInfo));
								num2 = 9;
								continue;
							case 9:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), iniSetting.ToString(NumberFormatInfo.InvariantInfo));
								num2 = 28;
								continue;
							case 10:
								A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), iniSetting.ToString(NumberFormatInfo.InvariantInfo));
								num2 = 11;
								continue;
							default:
								num2 = 13;
								continue;
							}
							break;
						}
						case 20:
							if (iniSetting.Tag.Length > 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_0322;
						case 21:
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							iniSetting = (IniSetting)enumerator.Current;
							num2 = 7;
							continue;
						case 22:
							A_1.WriteElementString(HyperlinksCollectionEditor.b("紨䨪䨬", num), iniSetting.Tag);
							num2 = 0;
							continue;
						case 23:
							A_1.WriteElementString(HyperlinksCollectionEditor.b("洨个帬䰮", num), iniSetting.Description);
							num2 = 25;
							continue;
						case 24:
							if (spr\u1DE5.ᜎ == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_03E4;
						case 25:
							goto IL_05CE;
						case 26:
						{
							string typeName;
							int num3;
							if (spr\u1DE5.ᜎ.TryGetValue(typeName, out num3))
							{
								num2 = 30;
								continue;
							}
							goto IL_04C0;
						}
						case 27:
							A_1.WriteStartElement(HyperlinksCollectionEditor.b("稨个夬嬮堰崲刴", num));
							A_1.WriteAttributeString(HyperlinksCollectionEditor.b("木䨪䀬䨮", num), iniSetting.Name);
							A_1.WriteAttributeString(HyperlinksCollectionEditor.b("紨刪崬䨮", num), iniSetting.TypeName);
							num2 = 1;
							continue;
						case 28:
							goto IL_0492;
						case 30:
							num2 = 19;
							continue;
						case 32:
							goto IL_0492;
						case 33:
							goto IL_0492;
						case 34:
							goto IL_03E4;
						}
						goto IL_00EF;
						IL_0322:
						num2 = 15;
						continue;
						IL_0350:
						num2 = 21;
						continue;
						IL_00EF:
						goto IL_0350;
						IL_03E4:
						num2 = 26;
						continue;
						IL_0492:
						num2 = 20;
						continue;
						IL_04C0:
						A_1.WriteElementString(HyperlinksCollectionEditor.b("缨䨪䄬娮吰", num), iniSetting);
						num2 = 5;
						continue;
						IL_05CE:
						A_1.WriteEndElement();
						num2 = 29;
					}
					IL_06DC:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0725;
							case 1:
								disposable.Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_0723;
							}
							break;
						}
					}
					IL_0723:
					IL_0725:;
				}
				break;
			}
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x000BBC2C File Offset: 0x000BAC2C
		private void ᜀ(ArrayList A_0, ref XmlTextWriter A_1)
		{
			int num = 11;
			for (;;)
			{
				int count = A_0.Count;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 > count - 1)
						{
							num2 = 3;
							continue;
						}
						A_1.WriteElementString(HyperlinksCollectionEditor.b("渦崨个䀬", num), A_0[num3].ToString());
						num3++;
						num2 = 2;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
							if (false)
							{
							}
							goto IL_00F2;
						}
						break;
					case 2:
						goto IL_00F2;
					case 3:
						goto IL_0111;
					case 4:
					{
						if (count == 0)
						{
							goto IL_003D;
						}
						A_1.WriteStartElement(HyperlinksCollectionEditor.b("昦嬨太䰬嘮細娲䘴䌶", num));
						A_1.WriteAttributeString(HyperlinksCollectionEditor.b("猦倨嬪䠬", num), A_0[0].GetType().Name);
						int num3 = 0;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_0045;
					}
					break;
					IL_003D:
					num2 = 5;
					continue;
					IL_00F2:
					num2 = 0;
				}
			}
			IL_0045:
			if (true)
			{
			}
			return;
			IL_0111:
			A_1.WriteEndElement();
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000BBD54 File Offset: 0x000BAD54
		private bool ᜄ(string A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				bool flag = true;
				XmlTextReader xmlTextReader = new XmlTextReader(A_0);
				this.LastXmlError = "";
				this.ᜃ = "";
				try
				{
					for (;;)
					{
						xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("爠䘢䘤匦䀨䐪䌬", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("爠䘢䘤匦䀨䐪䌬尮", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("爠䘢儤匦䀨䔪䨬", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("爠䘢儤匦䀨䔪䨬尮", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("漠䈢䠤䈦", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("甠娢唤䈦", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("眠䈢䤤刦䰨", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("怠儢圤䘦倨未䐬尮䔰", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("栠圢䀤䨦", num));
						xmlTextReader.NameTable.Add(HyperlinksCollectionEditor.b("爠䘢儤匦䀨䔪䨬尮", num));
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (!xmlTextReader.Read())
								{
									num2 = 9;
									continue;
								}
								num2 = 8;
								continue;
							case 1:
								this.ᜂ(null, ref xmlTextReader);
								num2 = 11;
								continue;
							case 2:
								if (xmlTextReader.NodeType == XmlNodeType.Element)
								{
									num2 = 6;
									continue;
								}
								goto IL_01C0;
							case 3:
								goto IL_0289;
							case 4:
								goto IL_01C0;
							case 5:
								goto IL_0257;
							case 6:
								num2 = 7;
								continue;
							case 7:
								if (xmlTextReader.Name == HyperlinksCollectionEditor.b("爠䘢䘤匦䀨䐪䌬尮", num))
								{
									num2 = 1;
									continue;
								}
								goto IL_01C0;
							case 8:
								if (xmlTextReader.NodeType == XmlNodeType.Comment)
								{
									num2 = 10;
									continue;
								}
								goto IL_0257;
							case 9:
								num2 = 3;
								continue;
							case 10:
								this.ᜃ = this.ᜃ + xmlTextReader.Value + HyperlinksCollectionEditor.b("⬠", num);
								num2 = 5;
								continue;
							case 11:
								goto IL_01C0;
							}
							break;
							IL_01C0:
							num2 = 0;
							continue;
							IL_0257:
							num2 = 2;
						}
					}
					IL_0289:;
				}
				catch (Exception ex)
				{
					this.LastXmlError = string.Concat(new object[]
					{
						HyperlinksCollectionEditor.b("戠䈢䬤䤦䘨弪ബ崮吰刲儴᜶䨸帺䤼䬾⡀ⵂ≄㑆䍈敊浌", num),
						ex.Message,
						HyperlinksCollectionEditor.b("⬠漢䰤䤦䰨ପ", num),
						xmlTextReader.LineNumber
					});
					flag = false;
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							xmlTextReader.Close();
							num2 = 2;
							continue;
						case 2:
							goto IL_0335;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0337;
						default:
							if (false)
							{
							}
							if (xmlTextReader == null)
							{
								goto IL_0337;
							}
							num2 = 1;
							break;
						}
					}
					IL_0335:
					IL_0337:;
				}
				if (true)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000BC0E0 File Offset: 0x000BB0E0
		private void ᜂ(IniSetting A_0, ref XmlTextReader A_1)
		{
			int num = 2;
			for (;;)
			{
				int depth = A_1.Depth;
				int num2 = 9;
				for (;;)
				{
					IniSection iniSection;
					switch (num2)
					{
					case 0:
						goto IL_00E6;
					case 1:
						goto IL_0191;
					case 2:
						if (!A_1.Read())
						{
							num2 = 6;
							continue;
						}
						num2 = 12;
						continue;
					case 3:
						return;
					case 4:
						return;
					case 5:
						goto IL_008B;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0191;
						default:
							goto IL_01DE;
						}
						break;
					case 7:
						num2 = 1;
						continue;
					case 8:
					{
						string attribute = A_1.GetAttribute(HyperlinksCollectionEditor.b("倝䄟伡䄣", num));
						num2 = 13;
						continue;
					}
					case 9:
						goto IL_00E6;
					case 10:
					{
						if (A_0 == null)
						{
							num2 = 14;
							continue;
						}
						string attribute;
						iniSection = this.Sections.Add(attribute);
						A_0.Value = iniSection;
						num2 = 5;
						continue;
					}
					case 11:
						goto IL_008B;
					case 12:
						if (depth == A_1.Depth)
						{
							num2 = 3;
							continue;
						}
						num2 = 15;
						continue;
					case 13:
					{
						string attribute;
						if (attribute.Length == 0)
						{
							num2 = 4;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 14:
					{
						string attribute;
						iniSection = this.Sections.Add(attribute);
						num2 = 11;
						continue;
					}
					case 15:
						if (A_1.NodeType == XmlNodeType.Element)
						{
							num2 = 7;
							continue;
						}
						goto IL_00E6;
					}
					break;
					IL_008B:
					this.ᜀ(iniSection, ref A_1);
					num2 = 0;
					continue;
					IL_00E6:
					num2 = 2;
					continue;
					IL_0191:
					if (!(A_1.Name == HyperlinksCollectionEditor.b("䴝䔟䄡倣伥䜧䐩", num)))
					{
						goto IL_00E6;
					}
					if (true)
					{
					}
					num2 = 8;
				}
			}
			return;
			IL_01DE:
			if (false)
			{
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000BC2D4 File Offset: 0x000BB2D4
		private void ᜁ(IniSetting A_0, ref XmlTextReader A_1)
		{
			int num = 11;
			for (;;)
			{
				IL_0039:
				IniSettings iniSettings = new IniSettings(this);
				A_0.Value = iniSettings;
				int depth = A_1.Depth;
				for (;;)
				{
					IL_005B:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
							goto IL_00DC;
						case 2:
							if (depth == A_1.Depth)
							{
								num2 = 4;
								continue;
							}
							num2 = 5;
							continue;
						case 3:
							return;
						case 4:
							return;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005B;
							default:
								if (false)
								{
								}
								if (A_1.NodeType == XmlNodeType.Element)
								{
									num2 = 0;
									continue;
								}
								goto IL_00DC;
							}
							break;
						case 6:
							this.ᜀ(iniSettings, ref A_1);
							num2 = 7;
							continue;
						case 7:
							if (true)
							{
							}
							goto IL_00DC;
						case 8:
							if (!A_1.Read())
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						case 9:
							if (A_1.Name == HyperlinksCollectionEditor.b("琦䰨弪夬䘮弰吲", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_00DC;
						}
						goto IL_0039;
						IL_00DC:
						num2 = 8;
					}
				}
			}
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000BC418 File Offset: 0x000BB418
		private void ᜀ(IniSetting A_0, ref XmlTextReader A_1)
		{
			int num = 2;
			ArrayList arrayList;
			for (;;)
			{
				int num2 = 0;
				arrayList = new ArrayList();
				int num3 = 8;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						string attribute;
						arrayList.Add(this.ᜀ(A_1.ReadElementString(), attribute));
						num3 = 14;
						continue;
					}
					case 1:
						return;
					case 2:
						num3 = 6;
						continue;
					case 3:
						goto IL_007F;
					case 4:
						if (A_1.NodeType == XmlNodeType.Element)
						{
							num3 = 2;
							continue;
						}
						goto IL_00F6;
					case 5:
						if (num2 == A_1.Depth)
						{
							num3 = 3;
							continue;
						}
						goto IL_016C;
					case 6:
						if (A_1.Name == HyperlinksCollectionEditor.b("弝刟倡䔣弥搧䌩弫娭", num))
						{
							num3 = 9;
							continue;
						}
						goto IL_00F6;
					case 7:
						if (A_1.NodeType != XmlNodeType.Element)
						{
							goto IL_0062;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0150;
						default:
							if (false)
							{
							}
							num3 = 13;
							continue;
						}
						break;
					case 8:
						num3 = 12;
						continue;
					case 9:
					{
						num2 = A_1.Depth;
						string attribute = A_1.GetAttribute(HyperlinksCollectionEditor.b("䨝够刡䄣", num));
						A_1.Read();
						num3 = 10;
						continue;
					}
					case 10:
						goto IL_016C;
					case 11:
						if (A_1.Name == HyperlinksCollectionEditor.b("圝吟䜡䤣", num))
						{
							num3 = 0;
							continue;
						}
						goto IL_0062;
					case 12:
						goto IL_0150;
					case 13:
						num3 = 11;
						continue;
					case 14:
						goto IL_0062;
					}
					break;
					IL_0062:
					num3 = 5;
					continue;
					IL_0150:
					if (!A_1.Read())
					{
						num3 = 1;
						continue;
					}
					num3 = 4;
					continue;
					IL_016C:
					if (true)
					{
					}
					num3 = 7;
				}
			}
			IL_007F:
			IL_00F6:
			A_0.Value = arrayList;
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000BC610 File Offset: 0x000BB610
		private void ᜁ(IniSettings A_0, ref XmlTextReader A_1)
		{
			int num = 12;
			for (;;)
			{
				IL_0039:
				int depth = A_1.Depth;
				for (;;)
				{
					IL_004D:
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_1.Name == HyperlinksCollectionEditor.b("笧伩堫娭夯就匳", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_00C6;
						case 1:
							return;
						case 2:
							goto IL_00C4;
						case 3:
							goto IL_00C6;
						case 4:
							num2 = 0;
							continue;
						case 5:
							if (!A_1.Read())
							{
								num2 = 1;
								continue;
							}
							num2 = 9;
							continue;
						case 6:
							this.ᜀ(A_0, ref A_1);
							num2 = 3;
							continue;
						case 7:
							goto IL_00C6;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004D;
							default:
								if (false)
								{
								}
								if (A_1.NodeType == XmlNodeType.Element)
								{
									num2 = 4;
									continue;
								}
								goto IL_00C6;
							}
							break;
						case 9:
							if (depth == A_1.Depth)
							{
								num2 = 2;
								continue;
							}
							num2 = 8;
							continue;
						}
						goto IL_0039;
						IL_00C6:
						num2 = 5;
					}
				}
			}
			IL_00C4:
			if (true)
			{
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x000BC744 File Offset: 0x000BB744
		private void ᜀ(IniSection A_0, ref XmlTextReader A_1)
		{
			int num = 6;
			for (;;)
			{
				IL_0039:
				int depth = A_1.Depth;
				for (;;)
				{
					IL_004D:
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
							return;
						case 2:
							if (depth == A_1.Depth)
							{
								num2 = 3;
								continue;
							}
							num2 = 7;
							continue;
						case 3:
							return;
						case 4:
							if (!A_1.Read())
							{
								num2 = 1;
								continue;
							}
							num2 = 2;
							continue;
						case 5:
							goto IL_00D3;
						case 6:
							this.ᜀ(A_0.Settings, ref A_1);
							num2 = 5;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004D;
							default:
								if (false)
								{
								}
								if (A_1.NodeType == XmlNodeType.Element)
								{
									num2 = 0;
									continue;
								}
								goto IL_00D3;
							}
							break;
						case 8:
							if (true)
							{
							}
							goto IL_00D3;
						case 9:
							if (A_1.Name == HyperlinksCollectionEditor.b("無䄣別尧䌩䈫䤭", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_00D3;
						}
						goto IL_0039;
						IL_00D3:
						num2 = 4;
					}
				}
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x000BC880 File Offset: 0x000BB880
		private void ᜀ(IniSetting A_0, string A_1, ref XmlTextReader A_2)
		{
			int num = 4;
			for (;;)
			{
				if (true)
				{
				}
				int depth = A_2.Depth;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						return;
					case 2:
						if (!A_2.Read())
						{
							num2 = 0;
							continue;
						}
						num2 = 5;
						continue;
					case 3:
						goto IL_016C;
					case 4:
						if (A_2.Name == HyperlinksCollectionEditor.b("瘟䌡䠣匥䴧", num))
						{
							num2 = 11;
							continue;
						}
						goto IL_0193;
					case 5:
						if (A_2.NodeType == XmlNodeType.Element)
						{
							num2 = 12;
							continue;
						}
						goto IL_016C;
					case 6:
						if (depth == A_2.Depth)
						{
							num2 = 8;
							continue;
						}
						goto IL_0074;
					case 7:
						if (depth == A_2.Depth)
						{
							num2 = 1;
							continue;
						}
						goto IL_0193;
					case 8:
						return;
					case 9:
						return;
					case 10:
						if (A_2.Name == HyperlinksCollectionEditor.b("搟䜡圣䔥", num))
						{
							num2 = 13;
							continue;
						}
						goto IL_016C;
					case 11:
						A_0.Value = this.ᜀ(A_2.ReadElementString(), A_1);
						num2 = 7;
						continue;
					case 12:
						num2 = 4;
						continue;
					case 13:
						A_0.Description = A_2.ReadElementString();
						num2 = 16;
						continue;
					case 14:
						if (A_2.Name == HyperlinksCollectionEditor.b("琟䌡䌣", num))
						{
							num2 = 15;
							continue;
						}
						goto IL_0074;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							A_0.Tag = A_2.ReadElementString();
							num2 = 6;
							continue;
						}
						break;
					case 16:
						if (depth == A_2.Depth)
						{
							num2 = 9;
							continue;
						}
						goto IL_016C;
					}
					break;
					IL_0074:
					num2 = 10;
					continue;
					IL_016C:
					num2 = 2;
					continue;
					IL_0193:
					num2 = 14;
				}
			}
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000BCABC File Offset: 0x000BBABC
		private void ᜀ(IniSettings A_0, ref XmlTextReader A_1)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				string attribute2;
				IniSetting iniSetting;
				for (;;)
				{
					string attribute = A_1.GetAttribute(HyperlinksCollectionEditor.b("欤䘦䐨个", num));
					attribute2 = A_1.GetAttribute(HyperlinksCollectionEditor.b("焤带夨个", num));
					iniSetting = A_0.Add(attribute);
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00DA;
						case 1:
						{
							string text;
							if (!(text == HyperlinksCollectionEditor.b("搤唦嬨䨪听挮堰䀲䄴", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_010F;
						}
						case 2:
							num2 = 6;
							continue;
						case 3:
							num2 = 1;
							continue;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 5:
							num2 = 7;
							continue;
						case 6:
						{
							string text;
							if (!(text == HyperlinksCollectionEditor.b("氤䤦䀨砪䠬嬮䔰娲嬴倶䨸", num)))
							{
								num2 = 5;
								continue;
							}
							goto IL_00A9;
						}
						case 7:
						{
							string text;
							if (!(text == HyperlinksCollectionEditor.b("氤䤦䀨砪䠬䰮䔰娲娴夶", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_0153;
						}
						case 8:
						{
							string text;
							if ((text = attribute2) != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_018F;
						}
						}
						break;
					}
				}
				IL_00A9:
				this.ᜁ(iniSetting, ref A_1);
				return;
				IL_00DA:
				goto IL_018F;
				IL_010F:
				if (true)
				{
				}
				this.ᜀ(iniSetting, ref A_1);
				return;
				IL_0153:
				this.ᜂ(iniSetting, ref A_1);
				return;
				IL_018F:
				this.ᜀ(iniSetting, attribute2, ref A_1);
				return;
			}
			}
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000BCC64 File Offset: 0x000BBC64
		private object ᜀ(string A_0, string A_1)
		{
			int num = 2;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0076;
				case 1:
				{
					int num3;
					if (spr\u1DE5.ᜏ.TryGetValue(A_1, out num3))
					{
						num2 = 6;
						continue;
					}
					return A_0;
				}
				case 2:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_010A;
					case 1:
						goto IL_01D1;
					case 2:
						goto IL_01DD;
					case 3:
						goto IL_0134;
					case 4:
						goto IL_0201;
					case 5:
						goto IL_00F9;
					case 6:
						goto IL_0212;
					case 7:
						goto IL_0062;
					case 8:
						goto IL_0223;
					case 9:
						goto IL_00E0;
					case 10:
						goto IL_0056;
					case 11:
						goto IL_01F5;
					case 12:
						goto IL_01E9;
					case 13:
						goto IL_009F;
					case 14:
						goto IL_0116;
					case 15:
						goto IL_00EC;
					case 16:
						goto IL_0123;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				case 3:
					if (spr\u1DE5.ᜏ == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00A7;
				case 4:
					spr\u1DE5.ᜏ = new Dictionary<string, int>(17)
					{
						{
							HyperlinksCollectionEditor.b("尝伟䴡䠣䌥䤧䐩", num),
							0
						},
						{
							HyperlinksCollectionEditor.b("尝够嘡䄣", num),
							1
						},
						{
							HyperlinksCollectionEditor.b("崝䠟䌡嘣", num),
							2
						},
						{
							HyperlinksCollectionEditor.b("娝䄟嘡䄣爥䄧䜩䤫", num),
							3
						},
						{
							HyperlinksCollectionEditor.b("娝䔟䄡䴣䬥䤧䘩", num),
							4
						},
						{
							HyperlinksCollectionEditor.b("娝伟圡䘣䨥䴧", num),
							5
						},
						{
							HyperlinksCollectionEditor.b("䴝䤟䰡䌣䨥䴧", num),
							6
						},
						{
							HyperlinksCollectionEditor.b("圝丟嘡ᔣဥ", num),
							7
						},
						{
							HyperlinksCollectionEditor.b("圝丟嘡ᜣᐥ", num),
							8
						},
						{
							HyperlinksCollectionEditor.b("圝丟嘡ሣሥ", num),
							9
						},
						{
							HyperlinksCollectionEditor.b("䬝椟䰡倣ᜥḧ", num),
							10
						},
						{
							HyperlinksCollectionEditor.b("䬝椟䰡倣ᔥᨧ", num),
							11
						},
						{
							HyperlinksCollectionEditor.b("䬝椟䰡倣ဥ\u1c27", num),
							12
						},
						{
							HyperlinksCollectionEditor.b("堝伟䰡倣", num),
							13
						},
						{
							HyperlinksCollectionEditor.b("䴝䤟堡䄣", num),
							14
						},
						{
							HyperlinksCollectionEditor.b("丝伟䬡䨣別", num),
							15
						},
						{
							HyperlinksCollectionEditor.b("崝伟両䬣吥", num),
							16
						}
					};
					num2 = 7;
					continue;
				case 5:
					num2 = 0;
					continue;
				case 6:
					num2 = 2;
					continue;
				case 7:
					goto IL_00A7;
				case 9:
					num2 = 3;
					continue;
				}
				if (A_1 != null)
				{
					num2 = 9;
					continue;
				}
				return A_0;
				IL_00A7:
				num2 = 1;
			}
			IL_0056:
			return Convert.ToUInt16(A_0);
			IL_0062:
			return Convert.ToInt16(A_0);
			IL_0076:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E0:
				return Convert.ToInt64(A_0);
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return A_0;
			}
			IL_009F:
			return this.ᜃ(A_0);
			IL_00EC:
			return this.ᜂ(A_0);
			IL_00F9:
			return Convert.ToDouble(A_0, NumberFormatInfo.InvariantInfo);
			IL_010A:
			return Convert.ToBoolean(A_0);
			IL_0116:
			return this.ᜁ(A_0);
			IL_0123:
			return Color.FromArgb(Convert.ToInt32(A_0));
			IL_0134:
			return Convert.ToDateTime(A_0, DateTimeFormatInfo.InvariantInfo);
			IL_01D1:
			return Convert.ToByte(A_0);
			IL_01DD:
			return Convert.ToChar(A_0);
			IL_01E9:
			return Convert.ToUInt64(A_0);
			IL_01F5:
			return Convert.ToUInt32(A_0);
			IL_0201:
			return Convert.ToDecimal(A_0, NumberFormatInfo.InvariantInfo);
			IL_0212:
			return Convert.ToSingle(A_0, NumberFormatInfo.InvariantInfo);
			IL_0223:
			return Convert.ToInt32(A_0);
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000BD02C File Offset: 0x000BC02C
		private string ᜀ(Font A_0)
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append(A_0.FontFamily.Name);
			stringBuilder.Append(HyperlinksCollectionEditor.b("弢", num));
			stringBuilder.Append(A_0.Size);
			stringBuilder.Append(HyperlinksCollectionEditor.b("弢", num));
			stringBuilder.Append(A_0.Style);
			stringBuilder.Append(HyperlinksCollectionEditor.b("弢", num));
			stringBuilder.Append(A_0.Unit);
			stringBuilder.Append(HyperlinksCollectionEditor.b("弢", num));
			stringBuilder.Append(A_0.GdiCharSet);
			stringBuilder.Append(HyperlinksCollectionEditor.b("弢", num));
			stringBuilder.Append(A_0.GdiVerticalFont);
			return stringBuilder.ToString();
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x000BD148 File Offset: 0x000BC148
		private Font ᜃ(string A_0)
		{
			Font font;
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				char c = '|';
				string[] array = A_0.Split(new char[] { c });
				font = new Font(array[0], float.Parse(array[1]), (FontStyle)Enum.Parse(typeof(FontStyle), array[2], true), (GraphicsUnit)Enum.Parse(typeof(GraphicsUnit), array[3], true), Convert.ToByte(array[4]), Convert.ToBoolean(array[5]));
			}
			catch
			{
				font = null;
			}
			if (true)
			{
			}
			return font;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x000BD204 File Offset: 0x000BC204
		private string ᜀ(Point A_0)
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0.X + HyperlinksCollectionEditor.b("ȭ", num) + A_0.Y;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000BD274 File Offset: 0x000BC274
		private Point ᜂ(string A_0)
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
			char c = ',';
			return new Point(int.Parse(A_0.Split(new char[] { c })[0]), int.Parse(A_0.Split(new char[] { c })[1]));
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000BD2EC File Offset: 0x000BC2EC
		private string ᜀ(Size A_0)
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0.Width + HyperlinksCollectionEditor.b("㈝", num) + A_0.Height;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x000BD35C File Offset: 0x000BC35C
		private Size ᜁ(string A_0)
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
			char c = ',';
			return new Size(int.Parse(A_0.Split(new char[] { c })[0]), int.Parse(A_0.Split(new char[] { c })[1]));
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000BD3D4 File Offset: 0x000BC3D4
		private string ᜀ()
		{
			int num = 17;
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = "";
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008F;
				default:
				{
					if (false)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (text.IndexOf(HyperlinksCollectionEditor.b("䐬䌮吰ल椴", num)) >= 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_00B4;
						case 1:
							try
							{
								text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
								goto IL_0051;
							}
							catch
							{
								goto IL_0051;
							}
							goto IL_008F;
							IL_0051:
							num2 = 0;
							continue;
						case 2:
							goto IL_0078;
						}
						break;
					}
					break;
				}
				}
			}
			IL_0078:
			IL_008F:
			return text.Substring(6) + HyperlinksCollectionEditor.b("焬", num);
			IL_00B4:
			return text + HyperlinksCollectionEditor.b("焬", num);
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x000BD4BC File Offset: 0x000BC4BC
		private string ᜀ(string A_0)
		{
			int num = 6;
			string text;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return text;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			string text2 = "";
			try
			{
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_021F;
					case 1:
						goto IL_00DB;
					case 2:
						if (Directory.Exists(A_0.Substring(0, A_0.LastIndexOf(HyperlinksCollectionEditor.b("縡", num)))))
						{
							num2 = 5;
							continue;
						}
						goto IL_017F;
					case 3:
						text2 += HyperlinksCollectionEditor.b("డ尣䬥䐧", num);
						num2 = 0;
						continue;
					case 4:
						goto IL_00DB;
					case 5:
						num2 = 11;
						continue;
					case 6:
						num2 = 2;
						continue;
					case 7:
						if (this.ᜆ != null)
						{
							num2 = 9;
							continue;
						}
						text2 = this.ᜀ() + A_0;
						num2 = 1;
						continue;
					case 8:
						goto IL_021F;
					case 9:
						text2 = this.ᜆ + A_0;
						num2 = 4;
						continue;
					case 10:
						goto IL_0210;
					case 11:
						if (!text2.EndsWith(HyperlinksCollectionEditor.b("డ尣䬥䐧", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0210;
					case 12:
						goto IL_022C;
					case 13:
						if (!text2.EndsWith(HyperlinksCollectionEditor.b("డ尣䬥䐧", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_021F;
					case 15:
						text2 += HyperlinksCollectionEditor.b("డ尣䬥䐧", num);
						num2 = 10;
						continue;
					}
					if (A_0.IndexOf(HyperlinksCollectionEditor.b("縡", num)) >= 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 7;
					continue;
					IL_00DB:
					num2 = 13;
					continue;
					IL_0210:
					text2 = A_0;
					num2 = 8;
					continue;
					IL_021F:
					text = text2;
					num2 = 12;
				}
				IL_017F:
				throw new ApplicationException(HyperlinksCollectionEditor.b("搡䬣䨥䰧伩師อ启崱儳䔵ᠷ吹医䨽怿❁㱃⽅㭇㹉手", num));
				IL_022C:;
			}
			catch
			{
				throw;
			}
			return text;
		}

		// Token: 0x04000C3A RID: 3130
		private IniSections ᜀ;

		// Token: 0x04000C3B RID: 3131
		private string ᜁ;

		// Token: 0x04000C3C RID: 3132
		private bool \u25D9\u00A4\u0084\u00A5;

		// Token: 0x04000C3D RID: 3133
		private string ᜂ;

		// Token: 0x04000C3E RID: 3134
		private byte[] \u25D9\u009D\u0082\u008D;

		// Token: 0x04000C3F RID: 3135
		private int[] \u2460\u0090\u009C\u00A9;

		// Token: 0x04000C40 RID: 3136
		private string ᜃ;

		// Token: 0x04000C41 RID: 3137
		internal bool ᜄ;

		// Token: 0x04000C42 RID: 3138
		private long \u2609\u0098\u0096\u0080;

		// Token: 0x04000C43 RID: 3139
		private DateTime ᜅ;

		// Token: 0x04000C44 RID: 3140
		private string ᜆ;

		// Token: 0x04000C45 RID: 3141
		private string[] \u2460\u0095\u0084\u0083;

		// Token: 0x04000C46 RID: 3142
		private float[] \u2609\u008B\u0080\u0088;

		/// <summary>
		/// String to hold the last error description generated durring a read or write.
		/// </summary>
		// Token: 0x04000C47 RID: 3143
		public string LastXmlError;
	}
}
