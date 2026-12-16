using System;
using System.ComponentModel;
using System.Data;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Word
{
	// Token: 0x02000004 RID: 4
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Report
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00002258 File Offset: 0x00000458
		public Report(DataRow A_0)
		{
			this.o_OO.0O. = new ReportProperty();
			this.O000oOO__._. = A_0;
			if (!A_0.IsNull("Property"))
			{
				O__OO0__O.oO_OO0.OOoOO.(this.o_OO.0O., Conversions.ToString(A_0["Property"]), '\v');
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022A7 File Offset: 0x000004A7
		public string Name
		{
			get
			{
				return Conversions.ToString(this.O000oOO__._.["Name"]);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022BE File Offset: 0x000004BE
		public string TempLate
		{
			get
			{
				return this.o_OO.0O..Template;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000022CB File Offset: 0x000004CB
		public string FileName
		{
			get
			{
				return this.o_OO.0O..FileName;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000022D8 File Offset: 0x000004D8
		public string TableName
		{
			get
			{
				return Conversions.ToString(this.O000oOO__._.["Table"]);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022EF File Offset: 0x000004EF
		public int RecordsOnEachPage
		{
			get
			{
				return this.o_OO.0O..RecordsOnEachPage;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022FC File Offset: 0x000004FC
		public void Build()
		{
			if (Operators.CompareString(this.TempLate, "", true) != 0 && Operators.CompareString(this.FileName, "", true) != 0)
			{
				string text = OO_00oOO.ProjectPath + "Attachments\\" + this.TempLate;
				string a_ = OO_00oOO.ProjectPath + "\\Reports\\" + this.FileName;
				if (c.oo0o__o00O._.().FileSystem.FileExists(text))
				{
					Table a_2;
					if (OO_00oOO.CurrentTable != null && Operators.CompareString(OO_00oOO.CurrentTable.DataTable.Name, this.TableName, true) == 0)
					{
						a_2 = OO_00oOO.CurrentTable;
					}
					else
					{
						a_2 = OO_00oOO.Tables[this.TableName];
					}
					WordReport wordReport = new WordReport(a_2, text, a_);
					wordReport.RecordsOnEachPage = this.RecordsOnEachPage;
					if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ProjectPath + "\\Reports\\"))
					{
						c.oo0o__o00O._.().FileSystem.CreateDirectory(OO_00oOO.ProjectPath + "\\Reports\\");
					}
					wordReport.Build();
					wordReport.Show();
				}
			}
		}

		// Token: 0x04000004 RID: 4
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000005 RID: 5
		private ReportProperty <<EMPTY_NAME>>;
	}
}
