using System;
using System.Data;
using System.Diagnostics;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004F7 RID: 1271
	public class Report
	{
		// Token: 0x06005350 RID: 21328 RVA: 0x002561D4 File Offset: 0x002543D4
		public Report(DataRow A_0)
		{
			this.OoO._0_O. = new ReportProperty();
			this.OoO._0_O. = A_0;
			if (!A_0.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(this.OoO._0_O., Conversions.ToString(A_0["Property"]), '\v');
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06005351 RID: 21329 RVA: 0x00256223 File Offset: 0x00254423
		public string Name
		{
			get
			{
				return Conversions.ToString(this.OoO._0_O.["Name"]);
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06005352 RID: 21330 RVA: 0x0025623A File Offset: 0x0025443A
		public string TempLate
		{
			get
			{
				return this.OoO._0_O..Template;
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06005353 RID: 21331 RVA: 0x00256247 File Offset: 0x00254447
		public string FileName
		{
			get
			{
				return this.OoO._0_O..FileName;
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06005354 RID: 21332 RVA: 0x00256254 File Offset: 0x00254454
		public string TableName
		{
			get
			{
				return Conversions.ToString(this.OoO._0_O.["Table"]);
			}
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x0025626C File Offset: 0x0025446C
		public void Build()
		{
			if (Operators.CompareString(this.TempLate, "", true) != 0 && c.oo0o__o00O._.().FileSystem.FileExists(O0_0_O__.oo_0._0.(this.TempLate)))
			{
				Book book = new Book(O0_0_O__.oo_0._0.(this.TempLate));
				book.MergeFree = this.OoO._0_O..MergeFree;
				if (Operators.CompareString(this.FileName, "", true) > 0)
				{
					string fileName = OO_00oOO.ProjectPath + "\\Reports\\" + this.FileName;
					if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ProjectPath + "\\Reports\\"))
					{
						c.oo0o__o00O._.().FileSystem.CreateDirectory(OO_00oOO.ProjectPath + "\\Reports\\");
					}
					if (book.Build(new int[0]) && book.Save(fileName))
					{
						new Process
						{
							StartInfo = 
							{
								FileName = fileName,
								WindowStyle = ProcessWindowStyle.Maximized
							}
						}.Start();
					}
				}
			}
		}

		// Token: 0x04002297 RID: 8855
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04002298 RID: 8856
		private ReportProperty <<EMPTY_NAME>>;
	}
}
