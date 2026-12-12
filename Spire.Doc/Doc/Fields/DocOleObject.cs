using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.CompoundFile.Doc;
using Spire.CompoundFile.Doc.Native;
using Spire.Doc.Documents;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x02000517 RID: 1303
	public class DocOleObject : ParagraphBase, spr\u2297
	{
		/// <summary>
		/// Gets or sets whether the OLEObject is displayed as an Icon or Content. If True, the OLEObject is displayed as an icon
		/// </summary>
		/// <value>bool</value>
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x003F3580 File Offset: 0x003F2580
		// (set) Token: 0x06004363 RID: 17251 RVA: 0x003F35C4 File Offset: 0x003F25C4
		public bool DisplayAsIcon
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
				return this.ᜐ;
			}
			set
			{
				for (;;)
				{
					this.ᜐ = value;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!base.Document.ᜇ)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0066;
								}
								if (false)
								{
								}
								num = 2;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							goto IL_0066;
						}
						break;
						IL_0066:
						this.ᜁ();
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Gets the OLE picture.
		/// </summary>
		/// <value>The OLE picture.</value>
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x003F364C File Offset: 0x003F264C
		public DocPicture OlePicture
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06004365 RID: 17253 RVA: 0x003F3690 File Offset: 0x003F2690
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.OleObject;
			}
		}

		/// <summary>
		/// Gets the OLE container.
		/// </summary>
		/// <value>The container.</value>
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x003F36D0 File Offset: 0x003F26D0
		public Stream Container
		{
			get
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0055;
					case 1:
						num = 5;
						continue;
					case 2:
						num = 3;
						continue;
					case 3:
						if (this.m_doc.ObjectPool.Length > 0)
						{
							num = 6;
							continue;
						}
						goto IL_00C9;
					case 5:
						if (true)
						{
						}
						if (this.m_doc.ObjectPool == null)
						{
							goto IL_00C9;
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
							num = 2;
							continue;
						}
						break;
					case 6:
						this.ᜃ = this.ᜄ();
						num = 0;
						continue;
					}
					IL_002C:
					if (this.ᜃ == null)
					{
						num = 1;
						continue;
					}
					break;
					goto IL_002C;
				}
				IL_0055:
				IL_00C9:
				return this.ᜃ;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06004367 RID: 17255 RVA: 0x003F37AC File Offset: 0x003F27AC
		// (set) Token: 0x06004368 RID: 17256 RVA: 0x003F3880 File Offset: 0x003F2880
		internal Field Field
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006E;
					case 1:
						if (this.ᜄ.Type == FieldType.FieldNone)
						{
							num = 5;
							continue;
						}
						goto IL_00B5;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						goto IL_006C;
					case 4:
						this.ᜄ = new Field(this.m_doc);
						goto IL_009E;
					case 5:
						this.ᜉ();
						num = 3;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜄ == null)
					{
						num = 4;
						continue;
					}
					IL_006E:
					num = 1;
					continue;
					IL_009E:
					num = 0;
				}
				IL_006C:
				IL_00B5:
				this.ᜄ.ᜀ(this);
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the OLE Object storage.
		/// </summary>
		/// <value>The name of the OLE storage.</value>
		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06004369 RID: 17257 RVA: 0x003F38C4 File Offset: 0x003F28C4
		// (set) Token: 0x0600436A RID: 17258 RVA: 0x003F395C File Offset: 0x003F295C
		public string OleStorageName
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								this.ᜅ = new Random().Next().ToString();
								num = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0081;
						}
						if (!string.IsNullOrEmpty(this.ᜅ))
						{
							goto IL_0083;
						}
						num = 0;
					}
				}
				IL_0081:
				IL_0083:
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets the link path.
		/// </summary>
		/// <value>The link address.</value>
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x0600436B RID: 17259 RVA: 0x003F39A0 File Offset: 0x003F29A0
		// (set) Token: 0x0600436C RID: 17260 RVA: 0x003F3A24 File Offset: 0x003F2A24
		public string LinkPath
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_006F;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								this.ᜃ();
								if (true)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						if (!string.IsNullOrEmpty(this.ᜆ))
						{
							goto IL_0071;
						}
						num = 1;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜆ;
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
				value = Path.GetFullPath(value);
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets the type of the OLE object.
		/// </summary>
		/// <value>The type of the OLE obj.</value>
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x0600436D RID: 17261 RVA: 0x003F3A70 File Offset: 0x003F2A70
		public OleLinkType LinkType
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
				return this.ᜉ;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x0600436E RID: 17262 RVA: 0x003F3AB4 File Offset: 0x003F2AB4
		// (set) Token: 0x0600436F RID: 17263 RVA: 0x003F3AF8 File Offset: 0x003F2AF8
		internal spr\u24D5 OleXmlItem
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06004370 RID: 17264 RVA: 0x003F3B3C File Offset: 0x003F2B3C
		// (set) Token: 0x06004371 RID: 17265 RVA: 0x003F3BDC File Offset: 0x003F2BDC
		internal OleObjectType OleObjectType
		{
			get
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
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							num = 3;
							continue;
						case 2:
							goto IL_0089;
						case 3:
							if (this.OleObject.ᜂ() != OleObjectType.Undefined)
							{
								num = 2;
								continue;
							}
							goto IL_008B;
						}
						if (true)
						{
						}
						if (this.OleObject == null)
						{
							goto IL_008B;
						}
						num = 1;
					}
					IL_0089:
					return this.ᜋ.ᜂ();
				}
				}
				IL_008B:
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
		/// Gets or sets the type of the OLE object.
		/// </summary>
		/// <value>The type of the object.</value>
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x003F3C20 File Offset: 0x003F2C20
		// (set) Token: 0x06004373 RID: 17267 RVA: 0x003F3C78 File Offset: 0x003F2C78
		public string ObjectType
		{
			get
			{
				if (this.ᜇ == null)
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
						return spr\u20F5.ᜀ(this.OleObjectType, false);
					}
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
				this.ᜈ = spr\u20F5.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets the native data of embedded OLE object.
		/// </summary>
		/// <value>The native data.</value>
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06004374 RID: 17268 RVA: 0x003F3CC8 File Offset: 0x003F2CC8
		public byte[] NativeData
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0061;
					case 2:
						goto IL_0046;
					case 3:
						if (this.OleObject != null)
						{
							num = 0;
							continue;
						}
						goto IL_011D;
					case 4:
						this.ᜍ = new byte[this.ᜃ.Length];
						this.ᜃ.Read(this.ᜍ, 0, this.ᜍ.Length);
						num = 2;
						continue;
					case 5:
						if (this.ᜍ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0046;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0046;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 7:
						if (this.ᜃ != null)
						{
							num = 4;
							continue;
						}
						goto IL_0046;
					case 8:
						num = 5;
						continue;
					}
					if (this.OleObject == null)
					{
						num = 8;
						continue;
					}
					IL_0046:
					num = 3;
				}
				IL_0061:
				return this.ᜋ.ᜃ();
				IL_011D:
				if (true)
				{
				}
				return this.ᜍ;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06004375 RID: 17269 RVA: 0x003F3E00 File Offset: 0x003F2E00
		private sprḴ OleObject
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								this.ᜂ();
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_006A;
						}
						if (this.ᜋ != null)
						{
							goto IL_006C;
						}
						num = 0;
					}
				}
				IL_006A:
				IL_006C:
				return this.ᜋ;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06004376 RID: 17270 RVA: 0x003F3E80 File Offset: 0x003F2E80
		private static int NextOleObjId
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								DocOleObject.ᜌ = new Random(default(DateTime).Millisecond);
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_007E;
						}
						if (DocOleObject.ᜌ != null)
						{
							goto IL_0080;
						}
						num = 0;
					}
				}
				IL_007E:
				IL_0080:
				return DocOleObject.ᜌ.Next();
			}
		}

		/// <summary>
		/// Gets the name of file embedded in the package (only if OleType is "Package").
		/// </summary>
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06004377 RID: 17271 RVA: 0x003F3F18 File Offset: 0x003F2F18
		public string PackageFileName
		{
			get
			{
				if (this.OleObject == null)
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
						return this.ᜎ;
					}
				}
				return this.OleObject.ᜀ();
			}
		}

		/// <summary>
		/// Initializes a new instance of the OleObject class.
		/// </summary>
		/// <param name="doc">The doc.</param>
		// Token: 0x06004378 RID: 17272 RVA: 0x003F3F70 File Offset: 0x003F2F70
		public DocOleObject(Document doc)
			: base(doc)
		{
			this.ᜅ = string.Empty;
			this.ᜆ = string.Empty;
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x003F3FC4 File Offset: 0x003F2FC4
		private Stream ᜄ()
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 4;
				for (;;)
				{
					MemoryStream memoryStream;
					sprᤘ sprᤘ;
					sprᤘ sprᤘ2;
					sprᤘ sprᤘ3;
					sprᤘ sprᤘ4;
					MemoryStream memoryStream2;
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						if (this.m_doc.ObjectPool.Length == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0278;
					case 2:
						goto IL_02BE;
					case 3:
						try
						{
							try
							{
								memoryStream = new MemoryStream(this.m_doc.ObjectPool);
								sprᤘ = new sprᤘ(memoryStream);
								sprᤘ2 = sprᤘ.ᜆ(ClipboardData.b("㹰ᅲὴቶ\u1a78\u0f7a\u2d7cၾ\uee80\uef82", num));
								sprᤘ3 = sprᤘ2.ᜆ(ClipboardData.b("\u2e70", num) + this.OleStorageName.ToString());
								sprᤘ4 = sprᤘ.ᜆ();
								sprᤘ.ᜀ(sprᤘ3, sprᤘ4);
								memoryStream2 = new MemoryStream();
								sprᤘ4.ᜀ(memoryStream2);
								memoryStream2.Position = 0L;
							}
							catch (Exception)
							{
							}
							return memoryStream2;
						}
						finally
						{
							num2 = 6;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0257;
								case 1:
									if (sprᤘ4 != null)
									{
										num2 = 5;
										continue;
									}
									goto IL_0277;
								case 2:
									goto IL_0200;
								case 3:
									goto IL_01DC;
								case 4:
									sprᤘ3.Close();
									sprᤘ3.Dispose();
									num2 = 3;
									continue;
								case 5:
									sprᤘ4.Close();
									sprᤘ4.Dispose();
									num2 = 9;
									continue;
								case 7:
									goto IL_020C;
								case 8:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_020C;
									default:
										if (false)
										{
										}
										if (sprᤘ != null)
										{
											num2 = 10;
											continue;
										}
										goto IL_0257;
									}
									break;
								case 9:
									goto IL_0181;
								case 10:
									sprᤘ.Close();
									sprᤘ2.Dispose();
									num2 = 0;
									continue;
								case 11:
									sprᤘ2.Close();
									sprᤘ2.Dispose();
									num2 = 2;
									continue;
								case 12:
									if (sprᤘ2 != null)
									{
										num2 = 11;
										continue;
									}
									goto IL_0200;
								case 13:
									goto IL_01A0;
								case 14:
									memoryStream.Close();
									memoryStream.Dispose();
									num2 = 13;
									continue;
								}
								if (memoryStream != null)
								{
									num2 = 14;
									continue;
								}
								IL_01A0:
								num2 = 8;
								continue;
								IL_01DC:
								num2 = 1;
								continue;
								IL_020C:
								if (sprᤘ3 != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_01DC;
								IL_0200:
								num2 = 7;
								continue;
								IL_0257:
								num2 = 12;
							}
							IL_0181:
							IL_0277:;
						}
						goto IL_0278;
					}
					if (this.m_doc.ObjectPool != null)
					{
						num2 = 0;
						continue;
					}
					break;
					IL_0278:
					memoryStream = null;
					sprᤘ = null;
					sprᤘ2 = null;
					sprᤘ3 = null;
					sprᤘ4 = null;
					memoryStream2 = null;
					num2 = 3;
				}
				IL_02BE:
				return null;
			}
			}
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x003F42CC File Offset: 0x003F32CC
		private void ᜃ()
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EF;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							string[] array;
							this.ᜆ = array[1];
							num = 3;
							continue;
						}
						}
						break;
					case 1:
						if (string.IsNullOrEmpty(this.ᜆ))
						{
							num = 6;
							continue;
						}
						return;
					case 2:
					{
						string[] array;
						if (array.Length > 1)
						{
							num = 0;
							continue;
						}
						return;
					}
					case 3:
						return;
					case 4:
						goto IL_0097;
					case 6:
						num = 2;
						continue;
					case 7:
					{
						string[] array;
						this.ᜈ = spr\u20F5.ᜀ(array[0].Trim());
						num = 4;
						continue;
					}
					case 8:
					{
						string value = this.ᜄ.Value;
						char[] array2 = new char[] { '"' };
						string[] array = value.Split(array2);
						num = 9;
						continue;
					}
					case 9:
						goto IL_00EF;
					}
					if (this.ᜄ != null)
					{
						num = 8;
						continue;
					}
					break;
					IL_0097:
					num = 1;
					continue;
					IL_00EF:
					if (this.ᜈ != OleObjectType.Undefined)
					{
						goto IL_0097;
					}
					num = 7;
				}
				return;
			}
			}
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x003F442C File Offset: 0x003F342C
		internal new void ᜀ(Stream A_0)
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
			this.ᜃ = A_0;
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x003F4470 File Offset: 0x003F3470
		internal new void ᜀ(sprḴ A_0)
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
			this.ᜋ = A_0;
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x003F44B4 File Offset: 0x003F34B4
		internal new void ᜀ(byte[] A_0)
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
			this.ᜍ = A_0;
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x003F44F8 File Offset: 0x003F34F8
		internal new void ᜀ(DocPicture A_0)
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
			this.ᜂ = A_0;
		}

		// Token: 0x0600437F RID: 17279 RVA: 0x003F453C File Offset: 0x003F353C
		internal new void ᜀ(OleLinkType A_0)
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
			this.ᜉ = A_0;
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x003F4580 File Offset: 0x003F3580
		internal void ᜉ()
		{
			if (this.ᜉ != OleLinkType.Link)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0013;
				}
				if (false)
				{
				}
				this.ᜄ.Type = FieldType.FieldEmbed;
				return;
			}
			if (true)
			{
			}
			IL_0013:
			this.ᜄ.Type = FieldType.FieldLink;
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x003F45E4 File Offset: 0x003F35E4
		private void ᜂ()
		{
			int num = 18;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						this.ᜋ = new sprḴ(this.m_doc.ObjectPool, ClipboardData.b("❷", num) + this.OleStorageName);
						return;
					}
					catch
					{
						return;
					}
					goto IL_00A5;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					}
					if (false)
					{
					}
					goto IL_00A5;
				case 2:
					if (this.m_doc.ObjectPool.Length > 0)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				if (this.m_doc.ObjectPool != null)
				{
					num2 = 1;
					continue;
				}
				break;
				IL_00A5:
				num2 = 2;
			}
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x003F46D0 File Offset: 0x003F36D0
		private new byte[] ᜁ(string A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 11;
				for (;;)
				{
					MemoryStream memoryStream;
					sprᤘ sprᤘ;
					sprᤘ sprᤘ2;
					switch (num2)
					{
					case 0:
						goto IL_015B;
					case 1:
						if (this.m_doc.ObjectPool != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_00BC;
					case 2:
						this.ᜀ(A_0);
						num2 = 13;
						continue;
					case 3:
						goto IL_015B;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027C;
						default:
							if (false)
							{
							}
							memoryStream.Close();
							memoryStream.Dispose();
							num2 = 8;
							continue;
						}
						break;
					case 5:
						if (this.m_doc.ObjectPool.Length == 0)
						{
							num2 = 10;
							continue;
						}
						memoryStream = new MemoryStream(this.m_doc.ObjectPool);
						sprᤘ = new sprᤘ(memoryStream, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
						sprᤘ2 = sprᤘ.ᜀ(ClipboardData.b("≬൮\u1b70ᙲᙴͶ⥸ᑺቼ\u137e", num), STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE);
						num2 = 3;
						continue;
					case 6:
						num2 = 9;
						continue;
					case 7:
						if (memoryStream != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0307;
					case 8:
						goto IL_0131;
					case 9:
						if (this.OleObjectType == OleObjectType.Undefined)
						{
							num2 = 2;
							continue;
						}
						goto IL_02D5;
					case 10:
						goto IL_00BC;
					case 12:
						num2 = 5;
						continue;
					case 13:
						goto IL_00F8;
					}
					if (this.ᜑ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_02D5;
					IL_00BC:
					sprᤘ = sprᤘ.ᜆ();
					sprᤘ2 = sprᤘ.ᜈ(ClipboardData.b("≬൮\u1b70ᙲᙴͶ⥸ᑺቼ\u137e", num));
					num2 = 0;
					continue;
					IL_027C:
					num2 = 7;
					continue;
					IL_015B:
					if (true)
					{
					}
					spr\u20BF spr_u20BF = new spr\u20BF(ClipboardData.b("㹬\u1b6eṰŲᑴၶᱸ", num), true);
					spr_u20BF.ᜇ().ᜄ(A_0);
					spr_u20BF.ᜍ().ᜁ()[1].ᜀ(spr\u20F5.ᜀ(this.OleObjectType));
					MemoryStream memoryStream2 = new MemoryStream();
					spr_u20BF.ᜆ();
					spr_u20BF.ᜂ(memoryStream2);
					spr_u20BF.ᜊ();
					memoryStream2.Flush();
					byte[] array = memoryStream2.ToArray();
					memoryStream2.Close();
					memoryStream2 = new MemoryStream(array);
					MemoryStream memoryStream3 = new MemoryStream();
					sprᤘ sprᤘ3 = new sprᤘ(memoryStream2);
					sprᤘ sprᤘ4 = sprᤘ3.ᜆ(A_0);
					sprᤘ.ᜀ(sprᤘ4, sprᤘ2);
					sprᤘ.Flush();
					sprᤘ.ᜀ(memoryStream3);
					memoryStream3.Position = 0L;
					this.m_doc.ObjectPool = memoryStream3.ToArray();
					sprᤘ3.Close();
					sprᤘ3.Dispose();
					sprᤘ4.Close();
					sprᤘ4.Dispose();
					sprᤘ.Close();
					sprᤘ.Dispose();
					sprᤘ2.Close();
					sprᤘ2.Dispose();
					memoryStream3.Close();
					memoryStream3.Dispose();
					memoryStream2.Close();
					memoryStream2.Dispose();
					goto IL_027C;
					IL_02D5:
					memoryStream = null;
					sprᤘ = null;
					sprᤘ2 = null;
					num2 = 1;
				}
				IL_00F8:
				IL_0131:
				IL_0307:
				return this.m_doc.ObjectPool;
			}
			}
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x003F49F0 File Offset: 0x003F39F0
		private new void ᜀ(string A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				spr\u20BF spr_u20BF2;
				spr\u2547 spr_u2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 1:
						goto IL_00E6;
					case 2:
						goto IL_00E1;
					case 3:
						goto IL_0112;
					case 4:
					{
						if (this.m_doc.ObjectPool.Length == 0)
						{
							num2 = 1;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream(this.m_doc.ObjectPool);
						spr\u20BF spr_u20BF = new spr\u20BF(memoryStream);
						spr\u2547 spr_u = spr_u20BF.ᜇ().ᜅ(ClipboardData.b("≬൮\u1b70ᙲᙴͶ⥸ᑺቼ\u137e", num));
						spr_u20BF2 = new spr\u20BF();
						spr_u20BF2.ᜇ().ᜀ(spr_u);
						this.ᜀ(spr_u20BF, spr_u20BF2);
						spr_u20BF.ᜊ();
						spr_u2 = spr_u20BF2.ᜇ().ᜅ(ClipboardData.b("≬൮\u1b70ᙲᙴͶ⥸ᑺቼ\u137e", num));
						num2 = 2;
						continue;
					}
					}
					if (this.m_doc.ObjectPool != null)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					IL_00E6:
					spr_u20BF2 = new spr\u20BF();
					spr_u2 = spr_u20BF2.ᜇ().ᜄ(ClipboardData.b("≬൮\u1b70ᙲᙴͶ⥸ᑺቼ\u137e", num));
					num2 = 3;
				}
				IL_00E1:
				IL_0112:
				spr_u2 = spr_u2.ᜄ(A_0);
				this.ᜀ(spr_u20BF2, A_0);
				spr_u20BF2.ᜆ();
				this.m_doc.ObjectPool = (spr_u20BF2.ᜉ() as MemoryStream).ToArray();
				spr_u20BF2.ᜊ();
				return;
			}
			}
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x003F4B9C File Offset: 0x003F3B9C
		private new void ᜁ()
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 3;
					for (;;)
					{
						MemoryStream memoryStream;
						switch (num2)
						{
						case 0:
							goto IL_033D;
						case 1:
							num2 = 4;
							continue;
						case 2:
							try
							{
								spr\u20BF spr_u20BF = new spr\u20BF(memoryStream);
								try
								{
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (Array.IndexOf<string>(spr_u20BF.ᜇ().ᜅ(ClipboardData.b("㡶᭸ᅺ\u187c᱾\uf580펂\uea84\ue886\ue588", num)).ᜂ(), ClipboardData.b("⡶", num) + this.ᜅ) != -1)
											{
												num2 = 5;
												continue;
											}
											goto IL_02AE;
										case 1:
											num2 = 0;
											continue;
										case 2:
											try
											{
												byte[] array = this.ᜀ();
												spr\u2578 spr_u;
												spr_u.Write(array, 0, array.Length);
												spr_u.Flush();
												spr\u20BF spr_u20BF2 = new spr\u20BF();
												spr_u20BF2.ᜇ().ᜀ(spr_u20BF.ᜇ().ᜅ(ClipboardData.b("㡶᭸ᅺ\u187c᱾\uf580펂\uea84\ue886\ue588", num)));
												this.ᜀ(spr_u20BF, spr_u20BF2);
												spr_u20BF.ᜊ();
												spr_u20BF2.ᜆ();
												this.m_doc.ObjectPool = (spr_u20BF2.ᜉ() as MemoryStream).ToArray();
												spr_u20BF2.ᜊ();
												goto IL_02AE;
											}
											finally
											{
												num2 = 0;
												for (;;)
												{
													spr\u2578 spr_u;
													switch (num2)
													{
													case 1:
														((IDisposable)spr_u).Dispose();
														num2 = 2;
														continue;
													case 2:
														goto IL_0239;
													}
													if (spr_u == null)
													{
														break;
													}
													num2 = 1;
												}
												IL_0239:;
											}
											goto IL_023C;
										case 3:
										{
											spr\u2578 spr_u = spr_u20BF.ᜇ().ᜅ(ClipboardData.b("㡶᭸ᅺ\u187c᱾\uf580펂\uea84\ue886\ue588", num)).ᜅ(ClipboardData.b("⡶", num) + this.ᜅ)
												.ᜁ(ClipboardData.b("瑶㙸\u197a\u177c㙾\uef80\ue582\uea84", num));
											num2 = 2;
											continue;
										}
										case 5:
											goto IL_023C;
										case 6:
											goto IL_02BA;
										case 7:
											if (Array.IndexOf<string>(spr_u20BF.ᜇ().ᜅ(ClipboardData.b("㡶᭸ᅺ\u187c᱾\uf580펂\uea84\ue886\ue588", num)).ᜅ(ClipboardData.b("⡶", num) + this.ᜅ)
												.ᜁ(), ClipboardData.b("瑶㙸\u197a\u177c㙾\uef80\ue582\uea84", num)) != -1)
											{
												num2 = 3;
												continue;
											}
											goto IL_02AE;
										}
										if (Array.IndexOf<string>(spr_u20BF.ᜇ().ᜂ(), ClipboardData.b("㡶᭸ᅺ\u187c᱾\uf580펂\uea84\ue886\ue588", num)) != -1)
										{
											num2 = 1;
											continue;
										}
										goto IL_02AE;
										IL_023C:
										num2 = 7;
										continue;
										IL_02AE:
										num2 = 6;
									}
									IL_02BA:;
								}
								finally
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)spr_u20BF).Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_02F7;
										}
										if (spr_u20BF == null)
										{
											break;
										}
										num2 = 0;
									}
									IL_02F7:;
								}
								return;
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_033A;
									case 1:
										((IDisposable)memoryStream).Dispose();
										num2 = 0;
										continue;
									}
									if (memoryStream == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_033A:;
							}
							goto IL_033D;
						case 3:
							if (this.m_doc.ObjectPool != null)
							{
								num2 = 1;
								continue;
							}
							return;
						case 4:
							IL_0399:
							if (this.m_doc.ObjectPool.Length != 0)
							{
								num2 = 0;
								continue;
							}
							return;
						}
						break;
						IL_033D:
						if (true)
						{
						}
						memoryStream = new MemoryStream(this.m_doc.ObjectPool);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0399;
						default:
							if (false)
							{
							}
							num2 = 2;
							break;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x003F4FB0 File Offset: 0x003F3FB0
		private new byte[] ᜀ()
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					array = new byte[6];
					OleObjectType oleObjectType = this.OleObjectType;
					int num = 18;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							byte[] array2 = new byte[6];
							array2[2] = 3;
							array2[4] = 1;
							array = array2;
							num = 5;
							continue;
						}
						case 1:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 25;
								continue;
							}
							return array;
						case 2:
						{
							byte[] array3 = new byte[6];
							array3[2] = 3;
							array3[4] = 4;
							array = array3;
							num = 26;
							continue;
						}
						case 3:
							goto IL_02FF;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_043F;
							default:
								goto IL_03EC;
							}
							break;
						case 5:
							goto IL_0205;
						case 6:
							goto IL_0175;
						case 7:
							goto IL_043F;
						case 8:
							if (this.LinkType == OleLinkType.Embed)
							{
								if (true)
								{
								}
								num = 20;
								continue;
							}
							array = new byte[] { 16, 0, 3, 0, 13, 0 };
							num = 3;
							continue;
						case 9:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 7;
								continue;
							}
							array = new byte[] { 16, 0, 3, 0, 13, 0 };
							num = 14;
							continue;
						case 10:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 2;
								continue;
							}
							array = new byte[] { 16, 2, 3, 0, 13, 0 };
							num = 30;
							continue;
						case 11:
							array = new byte[] { 64, 0, 3, 0, 4, 0 };
							num = 15;
							continue;
						case 12:
							goto IL_0380;
						case 13:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 24;
								continue;
							}
							array = new byte[] { 16, 2, 3, 0, 13, 0 };
							num = 17;
							continue;
						case 14:
							goto IL_0198;
						case 15:
							return array;
						case 16:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 27;
								continue;
							}
							array = new byte[] { 16, 0, 3, 0, 4, 0 };
							num = 6;
							continue;
						case 17:
							goto IL_02DC;
						case 18:
							switch (oleObjectType)
							{
							case OleObjectType.Undefined:
							case OleObjectType.WordPadDocument:
								num = 10;
								continue;
							case OleObjectType.AdobeAcrobatDocument:
							case OleObjectType.Excel_97_2003_Worksheet:
							case OleObjectType.ExcelBinaryWorksheet:
							case OleObjectType.ExcelMacroWorksheet:
							case OleObjectType.ExcelWorksheet:
							case OleObjectType.PowerPoint_97_2003_Presentation:
							case OleObjectType.PowerPointMacroPresentation:
							case OleObjectType.PowerPointMacroSlide:
							case OleObjectType.PowerPointPresentation:
							case OleObjectType.PowerPointSlide:
							case OleObjectType.WordMacroDocument:
							case OleObjectType.VisioDrawing:
							case OleObjectType.OpenDocumentPresentation:
							case OleObjectType.OpenDocumentSpreadsheet:
							case OleObjectType.OpenOfficeSpreadsheet1_1:
							case OleObjectType.OpenOfficeText_1_1:
							case OleObjectType.OpenOfficeSpreadsheet:
							case OleObjectType.OpenOfficeText:
								num = 9;
								continue;
							case OleObjectType.BitmapImage:
							case OleObjectType.MIDISequence:
							case OleObjectType.VideoClip:
								num = 16;
								continue;
							case OleObjectType.MediaClip:
							case OleObjectType.Package:
							case OleObjectType.WaveSound:
								array = new byte[] { 64, 0, 3, 0, 4, 0 };
								num = 23;
								continue;
							case OleObjectType.Equation:
								num = 1;
								continue;
							case OleObjectType.GraphChart:
							case OleObjectType.ExcelChart:
								num = 8;
								continue;
							case OleObjectType.PowerPoint_97_2003_Slide:
							case OleObjectType.WordDocument:
								num = 32;
								continue;
							case OleObjectType.Word_97_2003_Document:
								num = 13;
								continue;
							case OleObjectType.OpenDocumentText:
								return array;
							default:
								num = 21;
								continue;
							}
							break;
						case 19:
							goto IL_0310;
						case 20:
							array = new byte[] { 0, 2, 3, 0, 13, 0 };
							num = 12;
							continue;
						case 21:
							num = 19;
							continue;
						case 22:
						{
							if (this.ᜐ)
							{
								num = 11;
								continue;
							}
							byte[] array4 = new byte[6];
							array4[2] = 3;
							array4[4] = 13;
							array = array4;
							num = 33;
							continue;
						}
						case 23:
							goto IL_0228;
						case 24:
							array = new byte[] { 0, 2, 3, 0, 1, 0 };
							num = 31;
							continue;
						case 25:
						{
							byte[] array5 = new byte[6];
							array5[2] = 3;
							array5[4] = 4;
							array = array5;
							num = 28;
							continue;
						}
						case 26:
							goto IL_03A6;
						case 27:
						{
							byte[] array6 = new byte[6];
							array6[2] = 3;
							array6[4] = 4;
							array = array6;
							num = 4;
							continue;
						}
						case 28:
							goto IL_0294;
						case 29:
							goto IL_035D;
						case 30:
							goto IL_01E3;
						case 31:
							goto IL_024B;
						case 32:
							if (this.LinkType == OleLinkType.Embed)
							{
								num = 0;
								continue;
							}
							array = new byte[] { 16, 0, 3, 0, 13, 0 };
							num = 29;
							continue;
						case 33:
							goto IL_0272;
						}
						break;
						IL_043F:
						num = 22;
					}
				}
				IL_0175:
				IL_0198:
				IL_01E3:
				IL_0205:
				IL_0228:
				IL_024B:
				IL_0272:
				IL_0294:
				IL_02DC:
				IL_02FF:
				IL_0310:
				IL_035D:
				IL_0380:
				IL_03A6:
				return array;
				IL_03EC:
				if (false)
				{
				}
				return array;
			}
			}
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x003F549C File Offset: 0x003F449C
		private new void ᜀ(spr\u20BF A_0, spr\u20BF A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				this.\u1712.Clear();
				using (List<spr\u2486>.Enumerator enumerator = A_0.ᜍ().ᜁ().GetEnumerator())
				{
					int num2 = 8;
					for (;;)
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
							switch (num2)
							{
							case 0:
								num2 = 7;
								continue;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								spr\u2486 spr_u = enumerator.Current;
								goto IL_0220;
							}
							case 3:
								num2 = 4;
								continue;
							case 4:
							{
								spr\u2486 spr_u;
								if (this.\u1712.ContainsKey(spr_u.ᜀ()))
								{
									num2 = 6;
									continue;
								}
								this.\u1712.Add(spr_u.ᜀ(), spr_u.ᜇ());
								num2 = 2;
								continue;
							}
							case 5:
							{
								spr\u2486 spr_u;
								if (spr_u.ᜄ() == spr\u2486.EntryType.Storage)
								{
									num2 = 3;
									continue;
								}
								break;
							}
							case 6:
							{
								spr\u2486 spr_u;
								this.\u1712[spr_u.ᜀ()] = spr_u.ᜇ();
								num2 = 10;
								continue;
							}
							case 7:
								goto IL_028F;
							case 9:
							{
								spr\u2486 spr_u;
								if (!(spr_u.ᜀ() == ClipboardData.b("㭳ᑵቷόύ\u0a7d큿\ued81\ueb83\uea85", num)))
								{
									num2 = 11;
									continue;
								}
								break;
							}
							case 11:
								num2 = 5;
								continue;
							}
							IL_01A3:
							num2 = 1;
							continue;
							goto IL_01A3;
						}
						IL_0220:
						num2 = 9;
					}
					IL_028F:
					goto IL_010A;
				}
				return;
				for (;;)
				{
					IL_010A:
					A_0.ᜊ();
					using (List<spr\u2486>.Enumerator enumerator2 = A_1.ᜍ().ᜁ().GetEnumerator())
					{
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00F7;
							case 2:
								num2 = 0;
								continue;
							case 3:
							{
								if (!enumerator2.MoveNext())
								{
									num2 = 2;
									continue;
								}
								spr\u2486 spr_u2 = enumerator2.Current;
								num2 = 5;
								continue;
							}
							case 5:
							{
								spr\u2486 spr_u2;
								if (this.\u1712.ContainsKey(spr_u2.ᜀ()))
								{
									num2 = 6;
									continue;
								}
								break;
							}
							case 6:
							{
								spr\u2486 spr_u2;
								spr_u2.ᜀ(this.\u1712[spr_u2.ᜀ()]);
								num2 = 1;
								continue;
							}
							}
							IL_007A:
							num2 = 3;
							continue;
							goto IL_007A;
						}
						IL_00F7:
						break;
					}
				}
				return;
			}
			}
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x003F5780 File Offset: 0x003F4780
		private new void ᜀ(spr\u20BF A_0, string A_1)
		{
			switch (0)
			{
			default:
			{
				spr\u20BF spr_u20BF = new spr\u20BF(this.ᜑ);
				this.ᜑ.Position = 0L;
				Guid guid = spr\u20F5.ᜀ(this.OleObjectType);
				using (List<spr\u2486>.Enumerator enumerator = spr_u20BF.ᜍ().ᜁ().GetEnumerator())
				{
					int num = 5;
					for (;;)
					{
						spr\u2486 spr_u;
						switch (num)
						{
						case 0:
							goto IL_01E3;
						case 1:
							goto IL_01EF;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0161;
							default:
								if (false)
								{
								}
								guid = spr_u.ᜇ();
								num = 3;
								continue;
							}
							break;
						case 3:
							goto IL_01E3;
						case 4:
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto IL_0161;
						case 6:
							if (spr_u20BF.ᜇ().ᜃ() == spr_u.ᜀ())
							{
								num = 2;
								continue;
							}
							break;
						}
						goto IL_015F;
						IL_0161:
						spr_u = enumerator.Current;
						num = 6;
						continue;
						IL_0195:
						num = 4;
						continue;
						IL_015F:
						goto IL_0195;
						IL_01E3:
						num = 1;
					}
					IL_01EF:
					goto IL_010A;
				}
				return;
				for (;;)
				{
					IL_010A:
					spr_u20BF.ᜊ();
					List<spr\u2486>.Enumerator enumerator2 = A_0.ᜍ().ᜁ().GetEnumerator();
					try
					{
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00EF;
							case 1:
							{
								spr\u2486 spr_u2;
								if (A_1 == spr_u2.ᜀ())
								{
									num = 6;
									continue;
								}
								break;
							}
							case 2:
								goto IL_00E3;
							case 3:
								goto IL_00E3;
							case 4:
							{
								if (!enumerator2.MoveNext())
								{
									num = 3;
									continue;
								}
								spr\u2486 spr_u2 = enumerator2.Current;
								num = 1;
								continue;
							}
							case 6:
							{
								spr\u2486 spr_u2;
								spr_u2.ᜀ(guid);
								this.\u1712.Add(A_1, guid);
								num = 2;
								continue;
							}
							}
							IL_007A:
							num = 4;
							continue;
							goto IL_007A;
							IL_00E3:
							num = 0;
						}
						IL_00EF:
						break;
					}
					finally
					{
						if (true)
						{
						}
						((IDisposable)enumerator2).Dispose();
					}
				}
				return;
			}
			}
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x003F59AC File Offset: 0x003F49AC
		internal void ᜂ(string A_0)
		{
			int num = 4;
			for (;;)
			{
				for (;;)
				{
					this.ᜅ = DocOleObject.NextOleObjId.ToString();
					byte[] array = this.ᜁ(ClipboardData.b("㕩", num) + this.ᜅ);
					this.ᜋ = new sprḴ();
					this.m_doc.ObjectPool = this.ᜋ.ᜀ(array, A_0, ClipboardData.b("㕩", num) + this.ᜅ, this.ᜉ, this.ᜈ);
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜁ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 1:
							return;
						case 2:
							if (true)
							{
							}
							if (!this.ᜐ)
							{
								num2 = 0;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06004389 RID: 17289 RVA: 0x003F5AB4 File Offset: 0x003F4AB4
		internal new void ᜀ(byte[] A_0, string A_1)
		{
			int num = 17;
			int num2 = 1;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					text = A_1;
					goto IL_0063;
				case 2:
					this.ᜁ();
					num2 = 6;
					continue;
				case 3:
					if (this.ᜐ)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 4:
					num2 = 0;
					continue;
				case 5:
					text = string.Empty;
					goto IL_0063;
				case 6:
					return;
				}
				goto IL_0035;
				IL_003B:
				num2 = 4;
				continue;
				IL_0035:
				if (A_1 != null)
				{
					goto IL_003B;
				}
				if (true)
				{
				}
				num2 = 5;
				continue;
				IL_0063:
				A_1 = text;
				this.ᜅ = DocOleObject.NextOleObjId.ToString();
				byte[] array = this.ᜁ(ClipboardData.b("⡶", num) + this.ᜅ);
				this.ᜋ = new sprḴ();
				this.ᜋ.ᜀ(this.ᜎ, this.ᜏ);
				this.m_doc.ObjectPool = this.ᜋ.ᜀ(array, A_0, A_1, this);
				this.OleObjectType = this.ᜋ.ᜂ();
				num2 = 3;
			}
		}

		// Token: 0x0600438A RID: 17290 RVA: 0x003F5C0C File Offset: 0x003F4C0C
		internal void ᜃ(string A_0)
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
		}

		// Token: 0x0600438B RID: 17291 RVA: 0x003F5C48 File Offset: 0x003F4C48
		internal new void ᜀ(string A_0, string A_1)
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
			this.ᜎ = A_0;
			this.ᜏ = A_1;
		}

		// Token: 0x0600438C RID: 17292 RVA: 0x003F5C94 File Offset: 0x003F4C94
		protected override void CreateLayoutInfo()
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
			this.ᜀ = new spr\u22A8(ChildrenLayoutDirection.Horizontal);
			this.ᜀ.ᜀ(true);
		}

		// Token: 0x0600438D RID: 17293 RVA: 0x003F5CE8 File Offset: 0x003F4CE8
		protected override object CloneImpl()
		{
			DocOleObject docOleObject;
			for (;;)
			{
				docOleObject = (DocOleObject)base.CloneImpl();
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						byte[] array = new byte[this.ᜃ.Length];
						this.ᜃ.Read(array, 0, array.Length);
						this.ᜃ.Position = 0L;
						MemoryStream memoryStream = new MemoryStream(array);
						docOleObject.ᜀ(memoryStream);
						num = 4;
						continue;
					}
					case 1:
						goto IL_0140;
					case 2:
						if (this.Container != null)
						{
							num = 0;
							continue;
						}
						goto IL_0084;
					case 3:
						goto IL_00F7;
					case 4:
						goto IL_0084;
					case 5:
						docOleObject.ᜀ(this.ᜂ.Clone() as DocPicture);
						docOleObject.OlePicture.ᜀ(docOleObject);
						num = 9;
						continue;
					case 6:
						if (this.ᜊ == null)
						{
							goto IL_01CD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017A;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 7:
						if (this.ᜄ != null)
						{
							num = 11;
							continue;
						}
						goto IL_0140;
					case 8:
						goto IL_017A;
					case 9:
						goto IL_00B3;
					case 10:
						if (this.ᜂ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00B3;
					case 11:
						docOleObject.Field = this.ᜄ.Clone() as Field;
						num = 1;
						continue;
					}
					break;
					IL_0084:
					docOleObject.ᜈ = this.OleObjectType;
					num = 7;
					continue;
					IL_00B3:
					num = 2;
					continue;
					IL_0140:
					num = 6;
					continue;
					IL_017A:
					docOleObject.OleXmlItem = this.ᜊ.Clone() as spr\u24D5;
					num = 3;
				}
			}
			IL_00F7:
			if (true)
			{
			}
			IL_01CD:
			docOleObject.ᜁ = true;
			return docOleObject;
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x003F5ECC File Offset: 0x003F4ECC
		internal override void CloneRelationsTo(Document doc, OwnerHolder nextOwner)
		{
			for (;;)
			{
				base.CloneRelationsTo(doc, nextOwner);
				int num = int.Parse(this.OleStorageName);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.Container != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0073;
					case 1:
						if (true)
						{
						}
						spr\u1C2D.ᜀ(this.Container, num, doc);
						this.ᜃ.Close();
						this.ᜃ = null;
						num2 = 2;
						continue;
					case 2:
						goto IL_0071;
					}
					break;
				}
			}
			IL_0071:
			IL_0073:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0071;
			default:
				if (false)
				{
				}
				this.ᜁ = false;
				return;
			}
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x003F5F7C File Offset: 0x003F4F7C
		internal override void Close()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0066;
					}
					break;
				case 1:
					this.ᜂ.Close();
					this.ᜂ = null;
					num = 0;
					continue;
				}
				if (this.ᜂ == null)
				{
					goto IL_0078;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_0066:
			if (false)
			{
			}
			IL_0078:
			this.ᜍ = null;
			this.ᜄ = null;
			this.ᜊ = null;
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x003F6018 File Offset: 0x003F5018
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			int num = 0;
			for (;;)
			{
				DocumentObject documentObject;
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0199;
					default:
						if (false)
						{
						}
						num = 12;
						continue;
					}
					break;
				case 2:
					this.ᜂ.Height = this.ᜂ.Height * this.ᜂ.HeightScale / 100f;
					this.ᜂ.HeightScale = 100f;
					num = 16;
					continue;
				case 3:
					goto IL_01DF;
				case 4:
					if ((documentObject.NextSibling as FieldMark).Type == FieldMarkType.FieldEnd)
					{
						num = 18;
						continue;
					}
					goto IL_010E;
				case 5:
					if (documentObject.NextSibling is FieldMark)
					{
						num = 17;
						continue;
					}
					goto IL_010E;
				case 6:
					if (this.ᜂ.WidthScale != 100f)
					{
						num = 7;
						continue;
					}
					goto IL_01D3;
				case 7:
					this.ᜂ.Width = this.ᜂ.Width * this.ᜂ.WidthScale / 100f;
					this.ᜂ.WidthScale = 100f;
					num = 9;
					continue;
				case 8:
					if (documentObject is DocPicture)
					{
						if (true)
						{
						}
						num = 13;
						continue;
					}
					goto IL_01DF;
				case 9:
					goto IL_018B;
				case 10:
					if (this.ᜂ != null)
					{
						num = 19;
						continue;
					}
					goto IL_02C6;
				case 11:
					if (this.ᜂ.HeightScale != 100f)
					{
						num = 2;
						continue;
					}
					goto IL_0237;
				case 12:
					if ((base.NextSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
					{
						num = 15;
						continue;
					}
					goto IL_00E8;
				case 13:
				{
					DocPicture docPicture = documentObject as DocPicture;
					docPicture.ᜀ = new spr\u22A8();
					docPicture.ᜀ.ᜁ(true);
					num = 3;
					continue;
				}
				case 14:
					goto IL_01DF;
				case 15:
					documentObject = base.NextSibling as DocumentObject;
					goto IL_0199;
				case 16:
					goto IL_0237;
				case 17:
					num = 4;
					continue;
				case 18:
					goto IL_00E8;
				case 19:
					num = 11;
					continue;
				}
				if (base.NextSibling is FieldMark)
				{
					num = 1;
					continue;
				}
				IL_00E8:
				num = 10;
				continue;
				IL_010E:
				documentObject = documentObject.NextSibling as DocumentObject;
				num = 8;
				continue;
				IL_0199:
				num = 14;
				continue;
				IL_01DF:
				num = 5;
				continue;
				IL_0237:
				num = 6;
			}
			IL_018B:
			IL_01D3:
			return this.ᜂ.Size;
			IL_02C6:
			return SizeF.Empty;
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x003F62F0 File Offset: 0x003F52F0
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					dc.ᜁ(this.ᜂ, ltWidget, true);
					num = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0062;
					}
					break;
				}
				if (this.ᜂ == null)
				{
					return;
				}
				num = 0;
			}
			IL_0062:
			if (false)
			{
			}
		}

		// Token: 0x04003585 RID: 13701
		private new const string ᜀ = "ObjectPool";

		// Token: 0x04003586 RID: 13702
		private new const int ᜁ = 6;

		// Token: 0x04003587 RID: 13703
		internal DocPicture ᜂ;

		// Token: 0x04003588 RID: 13704
		private Stream ᜃ;

		// Token: 0x04003589 RID: 13705
		private int \u2609\u0094\u009C\u00A3;

		// Token: 0x0400358A RID: 13706
		private new Field ᜄ;

		// Token: 0x0400358B RID: 13707
		private string ᜅ;

		// Token: 0x0400358C RID: 13708
		private string ᜆ;

		// Token: 0x0400358D RID: 13709
		private string ᜇ;

		// Token: 0x0400358E RID: 13710
		private OleObjectType ᜈ;

		// Token: 0x0400358F RID: 13711
		internal OleLinkType ᜉ;

		// Token: 0x04003590 RID: 13712
		private spr\u24D5 ᜊ;

		// Token: 0x04003591 RID: 13713
		private sprḴ ᜋ;

		// Token: 0x04003592 RID: 13714
		private static Random ᜌ;

		// Token: 0x04003593 RID: 13715
		private byte[] ᜍ;

		// Token: 0x04003594 RID: 13716
		private string ᜎ = string.Empty;

		// Token: 0x04003595 RID: 13717
		private string ᜏ = string.Empty;

		// Token: 0x04003596 RID: 13718
		private bool ᜐ = true;

		// Token: 0x04003597 RID: 13719
		internal Stream ᜑ;

		// Token: 0x04003598 RID: 13720
		internal new Dictionary<string, Guid> \u1712 = new Dictionary<string, Guid>();
	}
}
