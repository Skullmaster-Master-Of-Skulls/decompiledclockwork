using System;
using System.Collections;
using System.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.Win32;

namespace System.Windows.Forms.Design
{
	/// <summary>Imports ActiveX controls and generates a wrapper that can be accessed by a designer.</summary>
	// Token: 0x02000296 RID: 662
	public class AxImporter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.AxImporter" /> class.</summary>
		/// <param name="options">An <see cref="T:System.Windows.Forms.Design.AxImporter.Options" /> that indicates the options for the ActiveX control importer to use.</param>
		// Token: 0x06001928 RID: 6440 RVA: 0x0008C82C File Offset: 0x0008AA2C
		public AxImporter(AxImporter.Options options)
		{
			this.options = options;
		}

		/// <summary>Gets the names of the assemblies that are generated for the control.</summary>
		/// <returns>An array of names of the generated assemblies, or an empty string array if no assemblies have been generated.</returns>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x0008C83C File Offset: 0x0008AA3C
		public string[] GeneratedAssemblies
		{
			get
			{
				if (this.genAssems == null || this.genAssems.Count <= 0)
				{
					return new string[0];
				}
				string[] array = new string[this.genAssems.Count];
				for (int i = 0; i < this.genAssems.Count; i++)
				{
					array[i] = (string)this.genAssems[i];
				}
				return array;
			}
		}

		/// <summary>Gets the attributes for the generated type library.</summary>
		/// <returns>An array of type <see cref="T:System.Runtime.InteropServices.TYPELIBATTR" /> that indicates the attributes for the generated type library.</returns>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0008C8A4 File Offset: 0x0008AAA4
		public global::System.Runtime.InteropServices.TYPELIBATTR[] GeneratedTypeLibAttributes
		{
			get
			{
				if (this.tlbAttrs == null)
				{
					return new global::System.Runtime.InteropServices.TYPELIBATTR[0];
				}
				global::System.Runtime.InteropServices.TYPELIBATTR[] array = new global::System.Runtime.InteropServices.TYPELIBATTR[this.tlbAttrs.Count];
				for (int i = 0; i < this.tlbAttrs.Count; i++)
				{
					array[i] = (global::System.Runtime.InteropServices.TYPELIBATTR)this.tlbAttrs[i];
				}
				return array;
			}
		}

		/// <summary>Gets the names of the source files that were generated.</summary>
		/// <returns>An array of file names of the generated source files, or <see langword="null" /> if none exist.</returns>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0008C900 File Offset: 0x0008AB00
		public string[] GeneratedSources
		{
			get
			{
				if (this.options.genSources)
				{
					string[] array = new string[this.generatedSources.Count];
					for (int i = 0; i < this.generatedSources.Count; i++)
					{
						array[i] = (string)this.generatedSources[i];
					}
					return array;
				}
				return null;
			}
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x0008C958 File Offset: 0x0008AB58
		private void AddDependentAssemblies(Assembly assem, string assemPath)
		{
			AssemblyName[] referencedAssemblies = assem.GetReferencedAssemblies();
			foreach (AssemblyName assemblyName in referencedAssemblies)
			{
				if (!string.Equals(assemblyName.Name, "mscorlib", StringComparison.OrdinalIgnoreCase))
				{
					string text = this.GetComReference(assemblyName);
					if (text == null)
					{
						Assembly assembly = null;
						try
						{
							assembly = Assembly.ReflectionOnlyLoad(assemblyName.FullName);
						}
						catch (FileNotFoundException)
						{
							if (assemblyName.CodeBase != null)
							{
								throw;
							}
							string text2 = Path.Combine(Path.GetDirectoryName(assemPath), assemblyName.Name + ".dll");
							assembly = Assembly.ReflectionOnlyLoadFrom(text2);
						}
						text = assembly.EscapedCodeBase;
						if (text != null)
						{
							text = this.GetLocalPath(text);
						}
					}
					this.AddReferencedAssembly(text);
				}
			}
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0008CA1C File Offset: 0x0008AC1C
		private void AddReferencedAssembly(string assem)
		{
			if (this.refAssems == null)
			{
				this.refAssems = new ArrayList();
			}
			this.refAssems.Add(assem);
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x0008CA3E File Offset: 0x0008AC3E
		private void AddGeneratedAssembly(string assem)
		{
			if (this.genAssems == null)
			{
				this.genAssems = new ArrayList();
			}
			this.genAssems.Add(assem);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0008CA60 File Offset: 0x0008AC60
		internal void AddRCW(ITypeLib typeLib, Assembly assem)
		{
			if (this.rcwCache == null)
			{
				this.rcwCache = new Hashtable();
			}
			IntPtr invalidIntPtr = NativeMethods.InvalidIntPtr;
			typeLib.GetLibAttr(out invalidIntPtr);
			try
			{
				if (invalidIntPtr != NativeMethods.InvalidIntPtr)
				{
					global::System.Runtime.InteropServices.TYPELIBATTR typelibattr = (global::System.Runtime.InteropServices.TYPELIBATTR)Marshal.PtrToStructure(invalidIntPtr, typeof(global::System.Runtime.InteropServices.TYPELIBATTR));
					this.rcwCache.Add(typelibattr.guid, assem);
				}
			}
			finally
			{
				typeLib.ReleaseTLibAttr(invalidIntPtr);
			}
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0008CAE4 File Offset: 0x0008ACE4
		internal Assembly FindRCW(ITypeLib typeLib)
		{
			if (this.rcwCache == null)
			{
				return null;
			}
			IntPtr invalidIntPtr = NativeMethods.InvalidIntPtr;
			typeLib.GetLibAttr(out invalidIntPtr);
			try
			{
				if (invalidIntPtr != NativeMethods.InvalidIntPtr)
				{
					global::System.Runtime.InteropServices.TYPELIBATTR typelibattr = (global::System.Runtime.InteropServices.TYPELIBATTR)Marshal.PtrToStructure(invalidIntPtr, typeof(global::System.Runtime.InteropServices.TYPELIBATTR));
					return (Assembly)this.rcwCache[typelibattr.guid];
				}
			}
			finally
			{
				typeLib.ReleaseTLibAttr(invalidIntPtr);
			}
			return null;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0008CB68 File Offset: 0x0008AD68
		private void AddTypeLibAttr(ITypeLib typeLib)
		{
			if (this.tlbAttrs == null)
			{
				this.tlbAttrs = new ArrayList();
			}
			IntPtr invalidIntPtr = NativeMethods.InvalidIntPtr;
			typeLib.GetLibAttr(out invalidIntPtr);
			if (invalidIntPtr != NativeMethods.InvalidIntPtr)
			{
				global::System.Runtime.InteropServices.TYPELIBATTR typelibattr = (global::System.Runtime.InteropServices.TYPELIBATTR)Marshal.PtrToStructure(invalidIntPtr, typeof(global::System.Runtime.InteropServices.TYPELIBATTR));
				this.tlbAttrs.Add(typelibattr);
				typeLib.ReleaseTLibAttr(invalidIntPtr);
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x0008CBD2 File Offset: 0x0008ADD2
		private string GetAxReference(ITypeLib typeLib)
		{
			if (this.options.references == null)
			{
				return null;
			}
			return this.options.references.ResolveActiveXReference((UCOMITypeLib)typeLib);
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0008CBFC File Offset: 0x0008ADFC
		private string GetReferencedAssembly(string assemName)
		{
			if (this.refAssems == null || this.refAssems.Count <= 0)
			{
				return null;
			}
			foreach (object obj in this.refAssems)
			{
				string text = (string)obj;
				if (string.Equals(text, assemName, StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
			}
			return null;
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0008CC78 File Offset: 0x0008AE78
		private string GetComReference(ITypeLib typeLib)
		{
			if (this.options.references == null)
			{
				return null;
			}
			return this.options.references.ResolveComReference((UCOMITypeLib)typeLib);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0008CC9F File Offset: 0x0008AE9F
		private string GetComReference(AssemblyName name)
		{
			if (this.options.references == null)
			{
				return name.EscapedCodeBase;
			}
			return this.options.references.ResolveComReference(name);
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0008CCC6 File Offset: 0x0008AEC6
		private string GetManagedReference(string assemName)
		{
			if (this.options.references == null)
			{
				return assemName + ".dll";
			}
			return this.options.references.ResolveManagedReference(assemName);
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0008CCF4 File Offset: 0x0008AEF4
		private string GetAxTypeFromAssembly(string fileName, Guid clsid)
		{
			Assembly copiedAssembly = this.GetCopiedAssembly(fileName, true, false);
			Type[] types = copiedAssembly.GetTypes();
			foreach (Type type in types)
			{
				if (typeof(AxHost).IsAssignableFrom(type))
				{
					CustomAttributeData[] attributeData = AxWrapperGen.GetAttributeData(type, typeof(AxHost.ClsidAttribute));
					if (attributeData[0].ConstructorArguments[0].Value.ToString() == "{" + clsid.ToString() + "}")
					{
						return type.FullName;
					}
				}
			}
			return null;
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0008CD98 File Offset: 0x0008AF98
		private Assembly GetCopiedAssembly(string fileName, bool loadPdb, bool isPIA)
		{
			if (!File.Exists(fileName))
			{
				return null;
			}
			string text = fileName.ToUpper(CultureInfo.InvariantCulture);
			if (this.copiedAssems == null)
			{
				this.copiedAssems = new Hashtable();
			}
			else if (this.copiedAssems.Contains(text))
			{
				return (Assembly)this.copiedAssems[text];
			}
			Assembly assembly;
			if (!isPIA)
			{
				Stream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
				int num = (int)stream.Length;
				byte[] array = new byte[num];
				stream.Read(array, 0, num);
				stream.Close();
				if (loadPdb)
				{
					string text2 = Path.ChangeExtension(fileName, "pdb");
					if (File.Exists(text2))
					{
						stream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
						num = (int)stream.Length;
						byte[] array2 = new byte[num];
						stream.Read(array2, 0, num);
						stream.Close();
					}
				}
				assembly = this.GetLoadedAssembly(fileName, true);
				if (assembly == null)
				{
					assembly = Assembly.ReflectionOnlyLoad(array);
				}
			}
			else
			{
				assembly = Assembly.ReflectionOnlyLoadFrom(fileName);
			}
			this.copiedAssems.Add(text, assembly);
			return assembly;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0008CE9C File Offset: 0x0008B09C
		private Assembly GetLoadedAssembly(string filePath, bool reflectionOnly)
		{
			Assembly[] array = (reflectionOnly ? AppDomain.CurrentDomain.ReflectionOnlyGetAssemblies() : AppDomain.CurrentDomain.GetAssemblies());
			foreach (Assembly assembly in array)
			{
				if (assembly.Location.Equals(filePath, StringComparison.InvariantCultureIgnoreCase))
				{
					return assembly;
				}
			}
			return null;
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0008CEEC File Offset: 0x0008B0EC
		private static string GetFileOfTypeLib(ITypeLib typeLib)
		{
			IntPtr invalidIntPtr = NativeMethods.InvalidIntPtr;
			typeLib.GetLibAttr(out invalidIntPtr);
			if (invalidIntPtr != NativeMethods.InvalidIntPtr)
			{
				global::System.Runtime.InteropServices.TYPELIBATTR typelibattr = (global::System.Runtime.InteropServices.TYPELIBATTR)Marshal.PtrToStructure(invalidIntPtr, typeof(global::System.Runtime.InteropServices.TYPELIBATTR));
				try
				{
					return AxImporter.GetFileOfTypeLib(ref typelibattr);
				}
				finally
				{
					typeLib.ReleaseTLibAttr(invalidIntPtr);
				}
			}
			return null;
		}

		/// <summary>Gets the path and file name to the specified type library.</summary>
		/// <param name="tlibattr">A <see cref="T:System.Runtime.InteropServices.TYPELIBATTR" /> that indicates the type library to retrieve the file name of.</param>
		/// <returns>The path and file name to the specified type library, or <see langword="null" /> if the library could not be located.</returns>
		// Token: 0x0600193B RID: 6459 RVA: 0x0008CF50 File Offset: 0x0008B150
		public static string GetFileOfTypeLib(ref global::System.Runtime.InteropServices.TYPELIBATTR tlibattr)
		{
			string text = NativeMethods.QueryPathOfRegTypeLib(ref tlibattr.guid, tlibattr.wMajorVerNum, tlibattr.wMinorVerNum, tlibattr.lcid);
			if (text.Length > 0)
			{
				int num = text.IndexOf('\0');
				if (num > -1)
				{
					text = text.Substring(0, num);
				}
				if (!File.Exists(text))
				{
					int num2 = text.LastIndexOf(Path.DirectorySeparatorChar);
					if (num2 != -1)
					{
						bool flag = true;
						for (int i = num2 + 1; i < text.Length; i++)
						{
							if (text[i] != '\0' && !char.IsDigit(text[i]))
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							text = text.Substring(0, num2);
							if (!File.Exists(text))
							{
								text = null;
							}
						}
						else
						{
							text = null;
						}
					}
					else
					{
						text = null;
					}
				}
			}
			return text;
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x0008D00C File Offset: 0x0008B20C
		private string GetLocalPath(string fileName)
		{
			Uri uri = new Uri(fileName);
			return uri.LocalPath + uri.Fragment;
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0008D034 File Offset: 0x0008B234
		internal string GenerateFromActiveXClsid(Guid clsid)
		{
			string text = "CLSID\\{" + clsid.ToString() + "}";
			RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(text);
			if (registryKey == null)
			{
				throw new ArgumentException(SR.GetString("AXNotRegistered", new object[] { text.ToString() }));
			}
			ITypeLib typeLib = null;
			Guid empty = Guid.Empty;
			RegistryKey registryKey2 = registryKey.OpenSubKey("TypeLib");
			if (registryKey2 != null)
			{
				RegistryKey registryKey3 = registryKey.OpenSubKey("Version");
				string text2 = (string)registryKey3.GetValue("");
				int num = text2.IndexOf('.');
				short num2;
				short num3;
				if (num == -1)
				{
					num2 = short.Parse(text2, CultureInfo.InvariantCulture);
					num3 = 0;
				}
				else
				{
					num2 = short.Parse(text2.Substring(0, num), CultureInfo.InvariantCulture);
					num3 = short.Parse(text2.Substring(num + 1, text2.Length - num - 1), CultureInfo.InvariantCulture);
				}
				registryKey3.Close();
				object value = registryKey2.GetValue("");
				empty = new Guid((string)value);
				registryKey2.Close();
				try
				{
					typeLib = NativeMethods.LoadRegTypeLib(ref empty, num2, num3, Application.CurrentCulture.LCID);
				}
				catch (Exception ex)
				{
				}
			}
			if (typeLib == null)
			{
				RegistryKey registryKey4 = registryKey.OpenSubKey("InprocServer32");
				if (registryKey4 != null)
				{
					string text3 = (string)registryKey4.GetValue("");
					registryKey4.Close();
					typeLib = NativeMethods.LoadTypeLib(text3);
				}
			}
			registryKey.Close();
			if (typeLib != null)
			{
				try
				{
					return this.GenerateFromTypeLibrary((UCOMITypeLib)typeLib, clsid);
				}
				finally
				{
					Marshal.ReleaseComObject(typeLib);
				}
			}
			throw new ArgumentException(SR.GetString("AXNotRegistered", new object[] { text.ToString() }));
		}

		/// <summary>Generates a wrapper for an ActiveX control for use in the design-time environment.</summary>
		/// <param name="file">A <see cref="T:System.IO.FileInfo" /> indicating the file that contains the control.</param>
		/// <returns>An assembly qualified name for the type of ActiveX control for which a wrapper was generated.</returns>
		/// <exception cref="T:System.Exception">A type library could not be loaded from <paramref name="file" />.</exception>
		// Token: 0x0600193E RID: 6462 RVA: 0x0008D208 File Offset: 0x0008B408
		public string GenerateFromFile(FileInfo file)
		{
			this.typeLibName = file.FullName;
			ITypeLib typeLib = null;
			typeLib = NativeMethods.LoadTypeLib(this.typeLibName);
			if (typeLib == null)
			{
				throw new Exception(SR.GetString("AXCannotLoadTypeLib", new object[] { this.typeLibName }));
			}
			string text;
			try
			{
				text = this.GenerateFromTypeLibrary((UCOMITypeLib)typeLib);
			}
			finally
			{
				if (typeLib != null)
				{
					Marshal.ReleaseComObject(typeLib);
				}
			}
			return text;
		}

		/// <summary>Generates a wrapper for an ActiveX control for use in the design-time environment.</summary>
		/// <param name="typeLib">A <see cref="T:System.Runtime.InteropServices.UCOMITypeLib" /> that indicates the type library to generate the control from.</param>
		/// <returns>An assembly qualified name for the type of ActiveX control for which a wrapper was generated.</returns>
		/// <exception cref="T:System.Exception">No registered ActiveX control was found in <paramref name="typeLib" />.</exception>
		// Token: 0x0600193F RID: 6463 RVA: 0x0008D280 File Offset: 0x0008B480
		public string GenerateFromTypeLibrary(UCOMITypeLib typeLib)
		{
			bool flag = this.options.ignoreRegisteredOcx;
			if (!flag)
			{
				int typeInfoCount = ((ITypeLib)typeLib).GetTypeInfoCount();
				for (int i = 0; i < typeInfoCount; i++)
				{
					ITypeInfo typeInfo;
					((ITypeLib)typeLib).GetTypeInfo(i, out typeInfo);
					IntPtr zero;
					typeInfo.GetTypeAttr(out zero);
					global::System.Runtime.InteropServices.ComTypes.TYPEATTR typeattr = (global::System.Runtime.InteropServices.ComTypes.TYPEATTR)Marshal.PtrToStructure(zero, typeof(global::System.Runtime.InteropServices.ComTypes.TYPEATTR));
					if (typeattr.typekind == global::System.Runtime.InteropServices.ComTypes.TYPEKIND.TKIND_COCLASS)
					{
						Guid guid = typeattr.guid;
						string text = "CLSID\\{" + guid.ToString() + "}\\Control";
						RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(text);
						if (registryKey != null)
						{
							flag = true;
						}
					}
					typeInfo.ReleaseTypeAttr(zero);
					zero = IntPtr.Zero;
					Marshal.ReleaseComObject(typeInfo);
					typeInfo = null;
				}
			}
			if (flag)
			{
				return this.GenerateFromTypeLibrary(typeLib, Guid.Empty);
			}
			string text2 = SR.GetString("AXNoActiveXControls", new object[] { (this.typeLibName != null) ? this.typeLibName : Marshal.GetTypeLibName((ITypeLib)typeLib) });
			if (this.options.msBuildErrors)
			{
				text2 = "AxImp: error aximp000: " + text2;
			}
			throw new Exception(text2);
		}

		/// <summary>Generates a wrapper for an ActiveX control for use in the design-time environment.</summary>
		/// <param name="typeLib">A <see cref="T:System.Runtime.InteropServices.UCOMITypeLib" /> that indicates the type library to generate the control from.</param>
		/// <param name="clsid">The <see cref="T:System.Guid" /> for the control wrapper.</param>
		/// <returns>An assembly qualified name for the type of ActiveX control for which a wrapper was generated.</returns>
		/// <exception cref="T:System.Exception">No registered ActiveX control was found in <paramref name="typeLib" />.</exception>
		// Token: 0x06001940 RID: 6464 RVA: 0x0008D3AC File Offset: 0x0008B5AC
		public string GenerateFromTypeLibrary(UCOMITypeLib typeLib, Guid clsid)
		{
			string text = null;
			string text2 = null;
			Assembly assembly = null;
			text = this.GetAxReference((ITypeLib)typeLib);
			if (text != null && clsid != Guid.Empty)
			{
				text2 = this.GetAxTypeFromAssembly(text, clsid);
			}
			if (text == null)
			{
				string text3 = Marshal.GetTypeLibName((ITypeLib)typeLib);
				string text4 = Path.Combine(this.options.outputDirectory, text3 + ".dll");
				this.AddReferencedAssembly(this.GetManagedReference("System.Windows.Forms"));
				this.AddReferencedAssembly(this.GetManagedReference("System.Drawing"));
				this.AddReferencedAssembly(this.GetManagedReference("System"));
				string text5 = this.GetComReference((ITypeLib)typeLib);
				if (text5 != null)
				{
					this.AddReferencedAssembly(text5);
					assembly = this.GetCopiedAssembly(text5, false, false);
					this.AddDependentAssemblies(assembly, text5);
				}
				else
				{
					TypeLibConverter typeLibConverter = new TypeLibConverter();
					assembly = this.GetPrimaryInteropAssembly((ITypeLib)typeLib, typeLibConverter);
					if (assembly != null)
					{
						text5 = this.GetLocalPath(assembly.EscapedCodeBase);
						this.AddDependentAssemblies(assembly, text5);
					}
					else
					{
						AssemblyBuilder assemblyBuilder = typeLibConverter.ConvertTypeLibToAssembly((ITypeLib)typeLib, text4, TypeLibImporterFlags.None, new AxImporter.ImporterCallback(this), this.options.publicKey, this.options.keyPair, null, null);
						if (text5 == null)
						{
							text5 = this.SaveAssemblyBuilder((ITypeLib)typeLib, assemblyBuilder, text4);
							assembly = assemblyBuilder;
						}
					}
				}
				int num = 0;
				string[] array = new string[this.refAssems.Count];
				foreach (object obj in this.refAssems)
				{
					string text6 = (string)obj;
					string text7 = text6;
					text7 = text7.Replace("%20", " ");
					array[num++] = text7;
				}
				if (text2 == null)
				{
					string fileOfTypeLib;
					if (this.options.ignoreRegisteredOcx)
					{
						fileOfTypeLib = this.typeLibName;
					}
					else
					{
						fileOfTypeLib = AxImporter.GetFileOfTypeLib((ITypeLib)typeLib);
					}
					DateTime dateTime = ((fileOfTypeLib == null) ? DateTime.Now : File.GetLastWriteTime(fileOfTypeLib));
					ResolveEventHandler resolveEventHandler = new ResolveEventHandler(this.OnAssemblyResolve);
					AppDomain.CurrentDomain.AssemblyResolve += resolveEventHandler;
					AppDomain.CurrentDomain.TypeResolve += this.OnTypeResolve;
					try
					{
						if (this.options.genSources)
						{
							AxWrapperGen.GeneratedSources = new ArrayList();
						}
						if (this.options.outputName == null)
						{
							this.options.outputName = "Ax" + text3 + ".dll";
						}
						text2 = AxWrapperGen.GenerateWrappers(this, clsid, assembly, array, dateTime, this.options.ignoreRegisteredOcx, out text);
						if (this.options.genSources)
						{
							this.generatedSources = AxWrapperGen.GeneratedSources;
						}
					}
					finally
					{
						AppDomain.CurrentDomain.AssemblyResolve -= resolveEventHandler;
						AppDomain.CurrentDomain.TypeResolve -= this.OnTypeResolve;
					}
					if (text2 == null)
					{
						string text8 = SR.GetString("AXNoActiveXControls", new object[] { (this.typeLibName != null) ? this.typeLibName : text3 });
						if (this.options.msBuildErrors)
						{
							text8 = "AxImp: error aximp000: " + text8;
						}
						throw new Exception(text8);
					}
				}
				if (text2 != null)
				{
					this.AddReferencedAssembly(text);
					this.AddTypeLibAttr((ITypeLib)typeLib);
					this.AddGeneratedAssembly(text);
				}
			}
			return text2;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x0008D700 File Offset: 0x0008B900
		internal Assembly GetPrimaryInteropAssembly(ITypeLib typeLib, TypeLibConverter tlbConverter)
		{
			Assembly assembly = this.FindRCW(typeLib);
			if (assembly != null)
			{
				return assembly;
			}
			IntPtr invalidIntPtr = NativeMethods.InvalidIntPtr;
			typeLib.GetLibAttr(out invalidIntPtr);
			if (invalidIntPtr != NativeMethods.InvalidIntPtr)
			{
				global::System.Runtime.InteropServices.TYPELIBATTR typelibattr = (global::System.Runtime.InteropServices.TYPELIBATTR)Marshal.PtrToStructure(invalidIntPtr, typeof(global::System.Runtime.InteropServices.TYPELIBATTR));
				string text = null;
				string text2 = null;
				try
				{
					tlbConverter.GetPrimaryInteropAssembly(typelibattr.guid, (int)typelibattr.wMajorVerNum, (int)typelibattr.wMinorVerNum, typelibattr.lcid, out text, out text2);
					if (text != null && text2 == null)
					{
						try
						{
							assembly = Assembly.ReflectionOnlyLoad(text);
							text2 = this.GetLocalPath(assembly.EscapedCodeBase);
							goto IL_00A7;
						}
						catch (Exception ex)
						{
							goto IL_00A7;
						}
					}
					if (text2 != null)
					{
						text2 = this.GetLocalPath(text2);
						assembly = Assembly.ReflectionOnlyLoadFrom(text2);
					}
					IL_00A7:
					if (assembly != null)
					{
						this.AddRCW(typeLib, assembly);
						this.AddReferencedAssembly(text2);
					}
				}
				finally
				{
					typeLib.ReleaseTLibAttr(invalidIntPtr);
				}
			}
			return assembly;
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x0008D7F4 File Offset: 0x0008B9F4
		private Assembly OnAssemblyResolve(object sender, ResolveEventArgs e)
		{
			string name = e.Name;
			if (this.rcwCache != null)
			{
				foreach (object obj in this.rcwCache.Values)
				{
					Assembly assembly = (Assembly)obj;
					if (assembly.FullName == name)
					{
						return assembly;
					}
				}
			}
			if (this.copiedAssems == null)
			{
				this.copiedAssems = new Hashtable();
			}
			else
			{
				Assembly assembly2 = (Assembly)this.copiedAssems[name];
				if (assembly2 != null)
				{
					return assembly2;
				}
			}
			if (this.refAssems == null || this.refAssems.Count == 0)
			{
				return null;
			}
			foreach (object obj2 in this.refAssems)
			{
				string text = (string)obj2;
				Assembly copiedAssembly = this.GetCopiedAssembly(text, false, false);
				if (!(copiedAssembly == null))
				{
					string fullName = copiedAssembly.FullName;
					if (fullName == name)
					{
						return copiedAssembly;
					}
				}
			}
			return null;
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x0008D93C File Offset: 0x0008BB3C
		private Assembly OnTypeResolve(object sender, ResolveEventArgs e)
		{
			try
			{
				string name = e.Name;
				if (this.refAssems == null || this.refAssems.Count == 0)
				{
					return null;
				}
				foreach (object obj in this.refAssems)
				{
					string text = (string)obj;
					Assembly copiedAssembly = this.GetCopiedAssembly(text, false, false);
					if (!(copiedAssembly == null) && copiedAssembly.GetType(name, false) != null)
					{
						return copiedAssembly;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x0008D9F0 File Offset: 0x0008BBF0
		private string SaveAssemblyBuilder(ITypeLib typeLib, AssemblyBuilder asmBldr, string rcwName)
		{
			FileInfo fileInfo = new FileInfo(rcwName);
			string name = fileInfo.Name;
			if (fileInfo.Exists)
			{
				if (!this.options.overwriteRCW)
				{
					goto IL_00C7;
				}
				if (this.typeLibName != null && string.Equals(this.typeLibName, fileInfo.FullName, StringComparison.OrdinalIgnoreCase))
				{
					throw new Exception(SR.GetString("AXCannotOverwriteFile", new object[] { fileInfo.FullName }));
				}
				if ((fileInfo.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
				{
					throw new Exception(SR.GetString("AXReadOnlyFile", new object[] { fileInfo.FullName }));
				}
				try
				{
					fileInfo.Delete();
					asmBldr.Save(name);
					goto IL_00C7;
				}
				catch (Exception ex)
				{
					throw new Exception(SR.GetString("AXCannotOverwriteFile", new object[] { fileInfo.FullName }));
				}
			}
			asmBldr.Save(name);
			IL_00C7:
			string fullName = fileInfo.FullName;
			this.AddReferencedAssembly(fullName);
			this.AddTypeLibAttr(typeLib);
			this.AddGeneratedAssembly(fullName);
			return fullName;
		}

		// Token: 0x04001569 RID: 5481
		internal AxImporter.Options options;

		// Token: 0x0400156A RID: 5482
		internal string typeLibName;

		// Token: 0x0400156B RID: 5483
		private ArrayList refAssems;

		// Token: 0x0400156C RID: 5484
		private ArrayList genAssems;

		// Token: 0x0400156D RID: 5485
		private ArrayList tlbAttrs;

		// Token: 0x0400156E RID: 5486
		private ArrayList generatedSources;

		// Token: 0x0400156F RID: 5487
		private Hashtable copiedAssems;

		// Token: 0x04001570 RID: 5488
		private Hashtable rcwCache;

		// Token: 0x02000523 RID: 1315
		private class ImporterCallback : ITypeLibImporterNotifySink
		{
			// Token: 0x0600301B RID: 12315 RVA: 0x00108117 File Offset: 0x00106317
			public ImporterCallback(AxImporter importer)
			{
				this.importer = importer;
				this.options = importer.options;
			}

			// Token: 0x0600301C RID: 12316 RVA: 0x00003937 File Offset: 0x00001B37
			void ITypeLibImporterNotifySink.ReportEvent(ImporterEventKind EventKind, int EventCode, string EventMsg)
			{
			}

			// Token: 0x0600301D RID: 12317 RVA: 0x00108134 File Offset: 0x00106334
			Assembly ITypeLibImporterNotifySink.ResolveRef(object typeLib)
			{
				Assembly assembly2;
				try
				{
					string comReference = this.importer.GetComReference((ITypeLib)typeLib);
					if (comReference != null)
					{
						this.importer.AddReferencedAssembly(comReference);
					}
					Assembly assembly = this.importer.FindRCW((ITypeLib)typeLib);
					if (assembly != null)
					{
						assembly2 = assembly;
					}
					else
					{
						try
						{
							string typeLibName = Marshal.GetTypeLibName((ITypeLib)typeLib);
							string text = Path.Combine(this.options.outputDirectory, typeLibName + ".dll");
							if (this.importer.GetReferencedAssembly(text) != null)
							{
								assembly2 = this.importer.GetCopiedAssembly(text, false, false);
							}
							else
							{
								TypeLibConverter typeLibConverter = new TypeLibConverter();
								assembly = this.importer.GetPrimaryInteropAssembly((ITypeLib)typeLib, typeLibConverter);
								if (assembly != null)
								{
									assembly2 = assembly;
								}
								else
								{
									AssemblyBuilder assemblyBuilder = typeLibConverter.ConvertTypeLibToAssembly(typeLib, text, TypeLibImporterFlags.None, new AxImporter.ImporterCallback(this.importer), this.options.publicKey, this.options.keyPair, null, null);
									if (comReference == null)
									{
										this.importer.SaveAssemblyBuilder((ITypeLib)typeLib, assemblyBuilder, text);
										this.importer.AddRCW((ITypeLib)typeLib, assemblyBuilder);
										assembly2 = assemblyBuilder;
									}
									else
									{
										assembly2 = this.importer.GetCopiedAssembly(comReference, false, false);
									}
								}
							}
						}
						catch
						{
							assembly2 = null;
						}
					}
				}
				finally
				{
					Marshal.ReleaseComObject(typeLib);
				}
				return assembly2;
			}

			// Token: 0x040020A0 RID: 8352
			private AxImporter importer;

			// Token: 0x040020A1 RID: 8353
			private AxImporter.Options options;
		}

		/// <summary>Represents a set of options for an <see cref="T:System.Windows.Forms.Design.AxImporter" />.</summary>
		// Token: 0x02000524 RID: 1316
		public sealed class Options
		{
			/// <summary>Specifies the filename to generate the ActiveX control wrapper to.</summary>
			// Token: 0x040020A2 RID: 8354
			public string outputName;

			/// <summary>Specifies the path to the directory that the generated assemblies will be created in.</summary>
			// Token: 0x040020A3 RID: 8355
			public string outputDirectory;

			/// <summary>Specifies the public key used to sign the generated assemblies.</summary>
			// Token: 0x040020A4 RID: 8356
			public byte[] publicKey;

			/// <summary>Specifies the strong name used for the generated assemblies.</summary>
			// Token: 0x040020A5 RID: 8357
			public StrongNameKeyPair keyPair;

			/// <summary>Specifies the path to the file that contains the strong name key for the generated assemblies.</summary>
			// Token: 0x040020A6 RID: 8358
			public string keyFile;

			/// <summary>Specifies the path to the file that contains the strong name key container for the generated assemblies.</summary>
			// Token: 0x040020A7 RID: 8359
			public string keyContainer;

			/// <summary>Specifies whether sources for the type library wrapper should be generated.</summary>
			// Token: 0x040020A8 RID: 8360
			public bool genSources;

			/// <summary>Specifies whether errors are output in the Microsoft Build Engine (MSBuild) format.</summary>
			// Token: 0x040020A9 RID: 8361
			public bool msBuildErrors;

			/// <summary>Indicates whether the ActiveX importer tool logo will be displayed when the control is imported.</summary>
			// Token: 0x040020AA RID: 8362
			public bool noLogo;

			/// <summary>Specifies whether to compile in silent mode, which generates less displayed information at compile time.</summary>
			// Token: 0x040020AB RID: 8363
			public bool silentMode;

			/// <summary>Specifies whether to compile in verbose mode, which generates more displayed information at compile time.</summary>
			// Token: 0x040020AC RID: 8364
			public bool verboseMode;

			/// <summary>Specifies whether the generated assembly is strongly named and will be signed later.</summary>
			// Token: 0x040020AD RID: 8365
			public bool delaySign;

			/// <summary>Specifies whether to overwrite existing files when generating assemblies.</summary>
			// Token: 0x040020AE RID: 8366
			public bool overwriteRCW;

			/// <summary>Specifies the <see cref="T:System.Windows.Forms.Design.AxImporter.IReferenceResolver" /> to use to resolve types and references when generating assemblies.</summary>
			// Token: 0x040020AF RID: 8367
			public AxImporter.IReferenceResolver references;

			/// <summary>Specifies whether to use only input from the command line instead relying on a registered version.</summary>
			// Token: 0x040020B0 RID: 8368
			public bool ignoreRegisteredOcx;
		}

		/// <summary>Provides methods to resolve references to ActiveX libraries, COM type libraries or assemblies, or managed assemblies.</summary>
		// Token: 0x02000525 RID: 1317
		public interface IReferenceResolver
		{
			/// <summary>Resolves a reference to the specified assembly.</summary>
			/// <param name="assemName">The name of the assembly to resolve a reference to.</param>
			/// <returns>A fully qualified path to an assembly.</returns>
			// Token: 0x0600301F RID: 12319
			string ResolveManagedReference(string assemName);

			/// <summary>Resolves a reference to the specified type library that contains an COM component.</summary>
			/// <param name="typeLib">A <see cref="T:System.Runtime.InteropServices.UCOMITypeLib" /> to resolve a reference to.</param>
			/// <returns>A fully qualified path to an assembly.</returns>
			// Token: 0x06003020 RID: 12320
			string ResolveComReference(UCOMITypeLib typeLib);

			/// <summary>Resolves a reference to the specified assembly that contains a COM component.</summary>
			/// <param name="name">An <see cref="T:System.Reflection.AssemblyName" /> that indicates the assembly to resolve a reference to.</param>
			/// <returns>A fully qualified path to an assembly.</returns>
			// Token: 0x06003021 RID: 12321
			string ResolveComReference(AssemblyName name);

			/// <summary>Resolves a reference to the specified type library that contains an ActiveX control.</summary>
			/// <param name="typeLib">A <see cref="T:System.Runtime.InteropServices.UCOMITypeLib" /> to resolve a reference to.</param>
			/// <returns>A fully qualified path to an assembly.</returns>
			// Token: 0x06003022 RID: 12322
			string ResolveActiveXReference(UCOMITypeLib typeLib);
		}
	}
}
