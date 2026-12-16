using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200023D RID: 573
	[o_00__("2031")]
	[ComVisible(true)]
	public class DropTreeBuilder
	{
		// Token: 0x06001AC0 RID: 6848 RVA: 0x000AC645 File Offset: 0x000AA845
		public DropTreeBuilder()
		{
			this.OOo.0oO0. = '\\';
			this.OO0o0__.__OOoo. = '|';
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x000AC65D File Offset: 0x000AA85D
		// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x000AC665 File Offset: 0x000AA865
		public string TreeFile
		{
			get
			{
				return this.OOo.0oO0.;
			}
			set
			{
				this.OOo.0oO0. = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x000AC66E File Offset: 0x000AA86E
		// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x000AC676 File Offset: 0x000AA876
		public string TreeString
		{
			get
			{
				return this.O_000o.o___0.;
			}
			set
			{
				this.O_000o.o___0. = value;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x000AC67F File Offset: 0x000AA87F
		// (set) Token: 0x06001AC6 RID: 6854 RVA: 0x000AC687 File Offset: 0x000AA887
		public string ReceiveCols
		{
			get
			{
				return this.O_.o__.;
			}
			set
			{
				this.O_.o__. = value;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x000AC690 File Offset: 0x000AA890
		// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x000AC698 File Offset: 0x000AA898
		public DataTable SourceTable
		{
			get
			{
				return this.OO_O.0O.;
			}
			set
			{
				this.OO_O.0O. = value;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x000AC6A1 File Offset: 0x000AA8A1
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x000AC6A9 File Offset: 0x000AA8A9
		public string TreeCols
		{
			get
			{
				return this.o._Oo00__o0__.;
			}
			set
			{
				this.o._Oo00__o0__. = value;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x000AC6B2 File Offset: 0x000AA8B2
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x000AC6BA File Offset: 0x000AA8BA
		public string TreeFilter
		{
			get
			{
				return this.O.OO_oO0.;
			}
			set
			{
				this.O.OO_oO0. = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x000AC6C3 File Offset: 0x000AA8C3
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x000AC6CB File Offset: 0x000AA8CB
		public string TreeSort
		{
			get
			{
				return this.o0.O.;
			}
			set
			{
				this.o0.O. = value;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x000AC6D4 File Offset: 0x000AA8D4
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x000AC6DC File Offset: 0x000AA8DC
		public string SourceCols
		{
			get
			{
				return this.O._O_o0oO_.;
			}
			set
			{
				this.O._O_o0oO_. = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x000AC6E5 File Offset: 0x000AA8E5
		// (set) Token: 0x06001AD2 RID: 6866 RVA: 0x000AC6F2 File Offset: 0x000AA8F2
		public string PathSeparator
		{
			get
			{
				return Conversions.ToString(this.OOo.0oO0.);
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = "\\";
				}
				this.OOo.0oO0. = value[0];
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x000AC716 File Offset: 0x000AA916
		// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x000AC71E File Offset: 0x000AA91E
		public char PathSeparator2
		{
			get
			{
				return this.OOo.0oO0.;
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					value = '\\';
				}
				this.OOo.0oO0. = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x000AC73E File Offset: 0x000AA93E
		// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x000AC74B File Offset: 0x000AA94B
		public string ContentSeparator
		{
			get
			{
				return Conversions.ToString(this.OO0o0__.__OOoo.);
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = "|";
				}
				this.OO0o0__.__OOoo. = value[0];
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x000AC76F File Offset: 0x000AA96F
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x000AC777 File Offset: 0x000AA977
		public char ContentSeparator2
		{
			get
			{
				return this.OO0o0__.__OOoo.;
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					value = '|';
				}
				this.OO0o0__.__OOoo. = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x000AC797 File Offset: 0x000AA997
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x000AC79F File Offset: 0x000AA99F
		public bool SeparateContent
		{
			get
			{
				return this.OO_O.0O.;
			}
			set
			{
				this.OO_O.0O. = value;
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000AC7A8 File Offset: 0x000AA9A8
		public BuildInDropTree Build()
		{
			BuildInDropTree buildInDropTree = null;
			if (Operators.CompareString(this.TreeFile, "", true) > 0 && Operators.CompareString(this.ReceiveCols, "", true) > 0)
			{
				buildInDropTree = new BuildInDropTree(O0_0_O__.oo_0._0.(this.TreeFile), this.ReceiveCols, true);
			}
			else if (Operators.CompareString(this.TreeString, "", true) > 0 && Operators.CompareString(this.ReceiveCols, "", true) > 0)
			{
				buildInDropTree = new BuildInDropTree(this.TreeString, this.ReceiveCols, false);
			}
			else if (this.SourceTable != null && Operators.CompareString(this.ReceiveCols, "", true) > 0 && Operators.CompareString(this.TreeCols, "", true) > 0)
			{
				buildInDropTree = new BuildInDropTree(this.SourceTable, this.TreeCols, this.SourceCols, this.ReceiveCols, this.PathSeparator2, this.TreeFilter, this.TreeSort);
			}
			if (buildInDropTree != null)
			{
				buildInDropTree.o_o__o_0.0..o0ooo.0. = this.PathSeparator2;
				buildInDropTree.o_o__o_0.0..o_OoOo0.0_o. = this.ContentSeparator2;
				buildInDropTree.o_o__o_0.0..oOOo.oo0O. = this.SeparateContent;
				if (this.TreeWidth > 0)
				{
					buildInDropTree.o_o__o_0.0..Width = this.TreeWidth;
				}
				if (this.TreeHeight > 0)
				{
					buildInDropTree.o_o__o_0.0..Height = this.TreeHeight;
				}
			}
			return buildInDropTree;
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000AC904 File Offset: 0x000AAB04
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000AC90C File Offset: 0x000AAB0C
		public int TreeWidth
		{
			get
			{
				return this.OO_O.0O.;
			}
			set
			{
				this.OO_O.0O. = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000AC918 File Offset: 0x000AAB18
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x000AC929 File Offset: 0x000AAB29
		public int TreeHeight
		{
			get
			{
				int num = -num;
				return num;
			}
			set
			{
				this.OO0o0__.__OOoo. = value;
			}
		}

		// Token: 0x04000B4F RID: 2895
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B50 RID: 2896
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B51 RID: 2897
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B52 RID: 2898
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000B53 RID: 2899
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B54 RID: 2900
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B55 RID: 2901
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B56 RID: 2902
		private char <<EMPTY_NAME>>;

		// Token: 0x04000B57 RID: 2903
		private char <<EMPTY_NAME>>;

		// Token: 0x04000B58 RID: 2904
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B59 RID: 2905
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B5A RID: 2906
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B5B RID: 2907
		private string <<EMPTY_NAME>>;
	}
}
