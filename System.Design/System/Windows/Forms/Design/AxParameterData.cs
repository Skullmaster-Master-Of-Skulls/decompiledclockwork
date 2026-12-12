using System;
using System.CodeDom;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Forms.Design
{
	/// <summary>Represents a parameter of a method of a hosted ActiveX control.</summary>
	// Token: 0x02000297 RID: 663
	public class AxParameterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.AxParameterData" /> class using the specified name and type name.</summary>
		/// <param name="inname">The name of the parameter.</param>
		/// <param name="typeName">The name of the type of the parameter.</param>
		// Token: 0x06001945 RID: 6469 RVA: 0x0008DAF4 File Offset: 0x0008BCF4
		public AxParameterData(string inname, string typeName)
		{
			this.Name = inname;
			this.typeName = typeName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.AxParameterData" /> class using the specified name and type.</summary>
		/// <param name="inname">The name of the parameter.</param>
		/// <param name="type">The type of the parameter.</param>
		// Token: 0x06001946 RID: 6470 RVA: 0x0008DB0A File Offset: 0x0008BD0A
		public AxParameterData(string inname, Type type)
		{
			this.Name = inname;
			this.type = type;
			this.typeName = AxWrapperGen.MapTypeName(type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.AxParameterData" /> class using the specified parameter information.</summary>
		/// <param name="info">A <see cref="T:System.Reflection.ParameterInfo" /> indicating the parameter information to use.</param>
		// Token: 0x06001947 RID: 6471 RVA: 0x0008DB2C File Offset: 0x0008BD2C
		public AxParameterData(ParameterInfo info)
			: this(info, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.AxParameterData" /> class using the specified parameter information and whether to ignore by reference parameters.</summary>
		/// <param name="info">A <see cref="T:System.Reflection.ParameterInfo" /> indicating the parameter information to use.</param>
		/// <param name="ignoreByRefs">A value indicating whether to ignore parameters passed by reference.</param>
		// Token: 0x06001948 RID: 6472 RVA: 0x0008DB38 File Offset: 0x0008BD38
		public AxParameterData(ParameterInfo info, bool ignoreByRefs)
		{
			this.paramInfo = info;
			this.Name = info.Name;
			this.type = info.ParameterType;
			this.typeName = AxWrapperGen.MapTypeName(info.ParameterType);
			this.isByRef = info.ParameterType.IsByRef && !ignoreByRefs;
			this.isIn = info.IsIn && !ignoreByRefs;
			this.isOut = info.IsOut && !this.isIn && !ignoreByRefs;
			this.isOptional = info.IsOptional;
		}

		/// <summary>Indicates the direction of assignment fields.</summary>
		/// <returns>A <see cref="T:System.CodeDom.FieldDirection" /> indicating the direction of assignment fields.</returns>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x0008DBD3 File Offset: 0x0008BDD3
		public FieldDirection Direction
		{
			get
			{
				if (this.IsOut)
				{
					return FieldDirection.Out;
				}
				if (this.IsByRef)
				{
					return FieldDirection.Ref;
				}
				return FieldDirection.In;
			}
		}

		/// <summary>Indicates whether the parameter data is passed by reference.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter data is by reference; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x0008DBEA File Offset: 0x0008BDEA
		public bool IsByRef
		{
			get
			{
				return this.isByRef;
			}
		}

		/// <summary>Indicates whether the parameter data is in.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter data is in; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x0008DBF2 File Offset: 0x0008BDF2
		public bool IsIn
		{
			get
			{
				return this.isIn;
			}
		}

		/// <summary>Indicates whether the parameter data is out.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter data is out; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x0008DBFA File Offset: 0x0008BDFA
		public bool IsOut
		{
			get
			{
				return this.isOut;
			}
		}

		/// <summary>Indicates whether the parameter data is optional.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter data is optional; otherwise, <see langword="false" />.</returns>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x0008DC02 File Offset: 0x0008BE02
		public bool IsOptional
		{
			get
			{
				return this.isOptional;
			}
		}

		/// <summary>Gets or sets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x0008DC0A File Offset: 0x0008BE0A
		// (set) Token: 0x0600194F RID: 6479 RVA: 0x0008DC14 File Offset: 0x0008BE14
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					this.name = null;
					return;
				}
				if (value != null && value.Length > 0 && char.IsUpper(value[0]))
				{
					char[] array = value.ToCharArray();
					if (array.Length != 0)
					{
						array[0] = char.ToLower(array[0], CultureInfo.InvariantCulture);
					}
					this.name = new string(array);
					return;
				}
				this.name = value;
			}
		}

		/// <summary>Gets the type expected by the parameter.</summary>
		/// <returns>The type expected by the parameter.</returns>
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0008DC75 File Offset: 0x0008BE75
		public Type ParameterType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0008DC80 File Offset: 0x0008BE80
		internal static Type GetByRefBaseType(Type t)
		{
			if (t.IsByRef && t.FullName.EndsWith("&"))
			{
				Type type = t.Assembly.GetType(t.FullName.Substring(0, t.FullName.Length - 1), false);
				if (type != null)
				{
					t = type;
				}
			}
			return t;
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0008DCDA File Offset: 0x0008BEDA
		internal ParameterInfo ParameterInfo
		{
			get
			{
				return this.paramInfo;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x0008DCE2 File Offset: 0x0008BEE2
		internal Type ParameterBaseType
		{
			get
			{
				return AxParameterData.GetByRefBaseType(this.ParameterType);
			}
		}

		/// <summary>Gets the name of the type expected by the parameter.</summary>
		/// <returns>The name of the type expected by the parameter.</returns>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x0008DCF0 File Offset: 0x0008BEF0
		public string TypeName
		{
			get
			{
				if (this.typeName == null)
				{
					this.typeName = this.ParameterBaseType.FullName;
				}
				else if (this.typeName.EndsWith("&"))
				{
					this.typeName = this.typeName.TrimEnd(new char[] { '&' });
				}
				return this.typeName;
			}
		}

		/// <summary>Converts the specified parameter information to an <see cref="T:System.Windows.Forms.Design.AxParameterData" /> object.</summary>
		/// <param name="infos">An array of <see cref="T:System.Reflection.ParameterInfo" /> objects to convert.</param>
		/// <returns>An array of <see cref="T:System.Windows.Forms.Design.AxParameterData" /> objects representing the specified array of <see cref="T:System.Reflection.ParameterInfo" /> objects.</returns>
		// Token: 0x06001955 RID: 6485 RVA: 0x0008DD4C File Offset: 0x0008BF4C
		public static AxParameterData[] Convert(ParameterInfo[] infos)
		{
			return AxParameterData.Convert(infos, false);
		}

		/// <summary>Converts the specified parameter information to an <see cref="T:System.Windows.Forms.Design.AxParameterData" /> object, according to the specified value indicating whether to ignore by reference parameters.</summary>
		/// <param name="infos">An array of <see cref="T:System.Reflection.ParameterInfo" /> objects to convert.</param>
		/// <param name="ignoreByRefs">A value indicating whether to ignore parameters passed by reference.</param>
		/// <returns>An array of <see cref="T:System.Windows.Forms.Design.AxParameterData" /> objects representing the specified array of <see cref="T:System.Reflection.ParameterInfo" /> objects.</returns>
		// Token: 0x06001956 RID: 6486 RVA: 0x0008DD58 File Offset: 0x0008BF58
		public static AxParameterData[] Convert(ParameterInfo[] infos, bool ignoreByRefs)
		{
			if (infos == null)
			{
				return new AxParameterData[0];
			}
			int num = 0;
			AxParameterData[] array = new AxParameterData[infos.Length];
			for (int i = 0; i < infos.Length; i++)
			{
				array[i] = new AxParameterData(infos[i], ignoreByRefs);
				if (array[i].Name == null || array[i].Name == "")
				{
					array[i].Name = "param" + num++.ToString();
				}
			}
			return array;
		}

		// Token: 0x04001571 RID: 5489
		private string name;

		// Token: 0x04001572 RID: 5490
		private string typeName;

		// Token: 0x04001573 RID: 5491
		private Type type;

		// Token: 0x04001574 RID: 5492
		private bool isByRef;

		// Token: 0x04001575 RID: 5493
		private bool isOut;

		// Token: 0x04001576 RID: 5494
		private bool isIn;

		// Token: 0x04001577 RID: 5495
		private bool isOptional;

		// Token: 0x04001578 RID: 5496
		private ParameterInfo paramInfo;
	}
}
