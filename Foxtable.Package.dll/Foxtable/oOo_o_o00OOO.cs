using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000C0 RID: 192
	internal class oOo_o_o00OOO
	{
		// Token: 0x0600084F RID: 2127 RVA: 0x000392E6 File Offset: 0x000374E6
		[CompilerGenerated]
		internal DataSet <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000392EE File Offset: 0x000374EE
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataSet A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000392F7 File Offset: 0x000374F7
		[CompilerGenerated]
		internal DataSet <<EMPTY_NAME>>()
		{
			return this.o0o_o_.o0o_.;
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000392FF File Offset: 0x000374FF
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataSet A_0)
		{
			this.o0o_o_.o0o_. = A_0;
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00039308 File Offset: 0x00037508
		[CompilerGenerated]
		internal TableCollection <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00039310 File Offset: 0x00037510
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(TableCollection A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00039319 File Offset: 0x00037519
		[CompilerGenerated]
		internal DataTableCollection <<EMPTY_NAME>>()
		{
			return this.O._ooo0__.;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00039321 File Offset: 0x00037521
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(DataTableCollection A_0)
		{
			this.O._ooo0__. = A_0;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x0003932A File Offset: 0x0003752A
		[CompilerGenerated]
		internal Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return this.oo_OO.o_0000O0.;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00039332 File Offset: 0x00037532
		[CompilerGenerated]
		internal void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0)
		{
			this.oo_OO.o_0000O0. = A_0;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0003933B File Offset: 0x0003753B
		internal void <<EMPTY_NAME>>()
		{
			this.O._ooo0__.(O00O0_oo_.O_._0o_Oo0.());
			this.o0o_o_.o0o_.(O00O0_oo_.o0._OO.());
			this.O._ooo0__.(OO_00oOO.Tables);
			this.O._ooo0__.(OO_00oOO.DataTables);
			this.O._ooo0__.(O00O0_oo_.o.0_o0.());
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00039374 File Offset: 0x00037574
		internal void <<EMPTY_NAME>>()
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataSet[] array = new DataSet[]
				{
					this.oo0.ooOo_OO0O.(),
					this.o.OOoOO.()
				};
				IL_22:
				num2 = 3;
				foreach (DataSet dataSet in array)
				{
					IL_33:
					num2 = 4;
					if (dataSet != null)
					{
						IL_39:
						num2 = 6;
						if (dataSet != O00O0_oo_.O_._0o_Oo0.())
						{
							IL_44:
							num2 = 8;
							dataSet.Reset();
							IL_4D:
							num2 = 9;
							dataSet.Dispose();
						}
					}
					IL_57:
					num2 = 10;
				}
				IL_68:
				num2 = 11;
				this.O._ooo0__.(null);
				IL_72:
				num2 = 12;
				this.o0o_o_.o0o_.(null);
				IL_7C:
				num2 = 13;
				if (this.o.OOoOO.() == null)
				{
					goto IL_14C;
				}
				IL_8A:
				num2 = 14;
				IEnumerator<DataTable> enumerator = this.o.OOoOO.().GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_A5:
					num2 = 15;
					if (dataTable.o._oo. != null)
					{
						IL_B1:
						num2 = 16;
						dataTable.o._oo.._Rows = null;
						IL_C1:
						num2 = 17;
						dataTable.o._oo. = null;
						IL_CC:
						num2 = 18;
						dataTable.OO_o0._O0O0..ooo0ooOOOo_.O..Clear();
						IL_E0:
						num2 = 19;
						dataTable.OO_o0._O0O0..ooo0ooOOOo_.O. = null;
						IL_F0:
						num2 = 20;
						dataTable.OO_o0._O0O0. = null;
						IL_FB:
						num2 = 21;
						dataTable._DataTable = null;
					}
					IL_106:
					num2 = 22;
				}
				IL_112:
				num2 = 23;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_120:
				num2 = 24;
				this.o.OOoOO.().Oo_0OO_O.o0O_..Clear();
				IL_133:
				num2 = 25;
				this.o.OOoOO.().Oo_0OO_O.o0O_. = null;
				IL_142:
				num2 = 26;
				this.O._ooo0__.(null);
				IL_14C:
				num2 = 27;
				if (this.O._ooo0__.() == null)
				{
					goto IL_1A1;
				}
				IL_157:
				num2 = 28;
				IEnumerator<Table> enumerator2 = this.O._ooo0__.().GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Table table = enumerator2.Current;
					IL_172:
					num2 = 29;
					table.OO.oOOO0o. = null;
					IL_17D:
					num2 = 30;
				}
				IL_189:
				num2 = 31;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_197:
				num2 = 32;
				this.O._ooo0__.(null);
				IL_1A1:
				num2 = 33;
				if (this.O._ooo0__.() == null)
				{
					goto IL_1C4;
				}
				IL_1AC:
				num2 = 34;
				this.O._ooo0__.().Clear();
				IL_1BA:
				num2 = 35;
				this.O._ooo0__.(null);
				IL_1C4:
				goto IL_2A6;
				IL_1C9:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_267:
				goto IL_29B;
				IL_269:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_279:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_269;
			}
			IL_29B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2A6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x040002D6 RID: 726
		[CompilerGenerated]
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x040002D7 RID: 727
		[CompilerGenerated]
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x040002D8 RID: 728
		[CompilerGenerated]
		private TableCollection <<EMPTY_NAME>>;

		// Token: 0x040002D9 RID: 729
		[CompilerGenerated]
		private DataTableCollection <<EMPTY_NAME>>;

		// Token: 0x040002DA RID: 730
		[CompilerGenerated]
		private Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>;
	}
}
