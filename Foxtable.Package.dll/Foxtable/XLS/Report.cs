using System;
using System.Data;
using System.Diagnostics;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004E4 RID: 1252
	public class Report
	{
		// Token: 0x06005066 RID: 20582 RVA: 0x0021931C File Offset: 0x0021751C
		public Report(DataRow A_0)
		{
			this.OoO._0_O. = new ReportProperty();
			this.OoO._0_O. = A_0;
			if (!A_0.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(this.OoO._0_O., Conversions.ToString(A_0["Property"]), '\v');
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x0021936B File Offset: 0x0021756B
		public string Name
		{
			get
			{
				return Conversions.ToString(this.OoO._0_O.["Name"]);
			}
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06005068 RID: 20584 RVA: 0x00219382 File Offset: 0x00217582
		public string TempLate
		{
			get
			{
				return this.OoO._0_O..Template;
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x06005069 RID: 20585 RVA: 0x0021938F File Offset: 0x0021758F
		public string FileName
		{
			get
			{
				return this.OoO._0_O..FileName;
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x0600506A RID: 20586 RVA: 0x0021939C File Offset: 0x0021759C
		public string TableName
		{
			get
			{
				return Conversions.ToString(this.OoO._0_O.["Table"]);
			}
		}

		// Token: 0x0600506B RID: 20587 RVA: 0x002193B4 File Offset: 0x002175B4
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

		// Token: 0x040021A5 RID: 8613
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x040021A6 RID: 8614
		private ReportProperty <<EMPTY_NAME>>;
	}
}
