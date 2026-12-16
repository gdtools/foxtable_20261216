using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200003D RID: 61
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ComplieProperty
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x000054DC File Offset: 0x000036DC
		public ComplieProperty()
		{
			this._SystemMenu = true;
			this._AssemblyVersion = "1.0.0.0";
			this._AssemblyFileVersion = "1.0.0.0";
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005501 File Offset: 0x00003701
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005509 File Offset: 0x00003709
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				this._FileName = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005512 File Offset: 0x00003712
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000551A File Offset: 0x0000371A
		public string FileIcon
		{
			get
			{
				return this._FileIcon;
			}
			set
			{
				this._FileIcon = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005523 File Offset: 0x00003723
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000552B File Offset: 0x0000372B
		public string OtherFiles
		{
			get
			{
				return this._OtherFiles;
			}
			set
			{
				this._OtherFiles = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005534 File Offset: 0x00003734
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000553C File Offset: 0x0000373C
		public string SplashFile
		{
			get
			{
				return this._SplashFile;
			}
			set
			{
				this._SplashFile = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005545 File Offset: 0x00003745
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00005552 File Offset: 0x00003752
		public string AssemblyTitle
		{
			get
			{
				return Conversions.ToString(this._AssemblyTitle);
			}
			set
			{
				this._AssemblyTitle = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000555B File Offset: 0x0000375B
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005568 File Offset: 0x00003768
		public string AssemblyDescription
		{
			get
			{
				return Conversions.ToString(this._AssemblyDescription);
			}
			set
			{
				this._AssemblyDescription = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005571 File Offset: 0x00003771
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000557E File Offset: 0x0000377E
		public string AssemblyCompany
		{
			get
			{
				return Conversions.ToString(this._AssemblyCompany);
			}
			set
			{
				this._AssemblyCompany = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005587 File Offset: 0x00003787
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005594 File Offset: 0x00003794
		public string AssemblyProduct
		{
			get
			{
				return Conversions.ToString(this._AssemblyProduct);
			}
			set
			{
				this._AssemblyProduct = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000559D File Offset: 0x0000379D
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000055AA File Offset: 0x000037AA
		public string AssemblyCopyright
		{
			get
			{
				return Conversions.ToString(this._AssemblyCopyright);
			}
			set
			{
				this._AssemblyCopyright = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000055B3 File Offset: 0x000037B3
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000055C0 File Offset: 0x000037C0
		public string AssemblyTrademark
		{
			get
			{
				return Conversions.ToString(this._AssemblyTrademark);
			}
			set
			{
				this._AssemblyTrademark = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000055C9 File Offset: 0x000037C9
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000055D6 File Offset: 0x000037D6
		public string AssemblyVersion
		{
			get
			{
				return Conversions.ToString(this._AssemblyVersion);
			}
			set
			{
				this._AssemblyVersion = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000055DF File Offset: 0x000037DF
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000055EC File Offset: 0x000037EC
		public string AssemblyFileVersion
		{
			get
			{
				return Conversions.ToString(this._AssemblyFileVersion);
			}
			set
			{
				this._AssemblyFileVersion = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000055F5 File Offset: 0x000037F5
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000055FD File Offset: 0x000037FD
		public bool SystemMenu
		{
			get
			{
				return this._SystemMenu;
			}
			set
			{
				this._SystemMenu = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00005606 File Offset: 0x00003806
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000560E File Offset: 0x0000380E
		public bool AutoZip
		{
			get
			{
				return this._Autozip;
			}
			set
			{
				this._Autozip = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00005617 File Offset: 0x00003817
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000561F File Offset: 0x0000381F
		public string ZipPath
		{
			get
			{
				return this._ZipPath;
			}
			set
			{
				this._ZipPath = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00005628 File Offset: 0x00003828
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00005630 File Offset: 0x00003830
		public string ProcessName
		{
			get
			{
				return this._ProcessName;
			}
			set
			{
				this._ProcessName = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00005639 File Offset: 0x00003839
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00005641 File Offset: 0x00003841
		public string ProcessDescription
		{
			get
			{
				return this._ProcessDescription;
			}
			set
			{
				this._ProcessDescription = value;
			}
		}

		// Token: 0x0400018E RID: 398
		private string _FileName;

		// Token: 0x0400018F RID: 399
		private string _FileIcon;

		// Token: 0x04000190 RID: 400
		private string _SplashFile;

		// Token: 0x04000191 RID: 401
		private string _OtherFiles;

		// Token: 0x04000192 RID: 402
		private bool _SystemMenu;

		// Token: 0x04000193 RID: 403
		private object _AssemblyTitle;

		// Token: 0x04000194 RID: 404
		private object _AssemblyDescription;

		// Token: 0x04000195 RID: 405
		private object _AssemblyCompany;

		// Token: 0x04000196 RID: 406
		private object _AssemblyProduct;

		// Token: 0x04000197 RID: 407
		private object _AssemblyCopyright;

		// Token: 0x04000198 RID: 408
		private object _AssemblyTrademark;

		// Token: 0x04000199 RID: 409
		private object _AssemblyVersion;

		// Token: 0x0400019A RID: 410
		private object _AssemblyFileVersion;

		// Token: 0x0400019B RID: 411
		private bool _Autozip;

		// Token: 0x0400019C RID: 412
		private string _ZipPath;

		// Token: 0x0400019D RID: 413
		private string _ProcessName;

		// Token: 0x0400019E RID: 414
		private string _ProcessDescription;
	}
}
