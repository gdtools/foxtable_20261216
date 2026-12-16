using System;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 用于动态生成下拉目录树
	/// </summary>
	// Token: 0x0200024A RID: 586
	[ComVisible(true)]
	[o_00__("2031")]
	public class DropTreeBuilder
	{
		// Token: 0x06001C0F RID: 7183 RVA: 0x000C4A6D File Offset: 0x000C2C6D
		public DropTreeBuilder()
		{
			this.OOo.0oO0. = '\\';
			this.OO0o0__.__OOoo. = '|';
		}

		/// <summary>
		/// 目录树文件
		/// </summary>
		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x000C4A85 File Offset: 0x000C2C85
		// (set) Token: 0x06001C11 RID: 7185 RVA: 0x000C4A8D File Offset: 0x000C2C8D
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

		/// <summary>
		/// 用于生成目录树的字符串
		/// </summary>
		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000C4A96 File Offset: 0x000C2C96
		// (set) Token: 0x06001C13 RID: 7187 RVA: 0x000C4A9E File Offset: 0x000C2C9E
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

		/// <summary>
		/// 数据接收列
		/// </summary>
		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001C14 RID: 7188 RVA: 0x000C4AA7 File Offset: 0x000C2CA7
		// (set) Token: 0x06001C15 RID: 7189 RVA: 0x000C4AAF File Offset: 0x000C2CAF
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

		/// <summary>
		/// 目录树表
		/// </summary>
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x000C4AB8 File Offset: 0x000C2CB8
		// (set) Token: 0x06001C17 RID: 7191 RVA: 0x000C4AC0 File Offset: 0x000C2CC0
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

		/// <summary>
		/// 目录树列
		/// </summary>
		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000C4AC9 File Offset: 0x000C2CC9
		// (set) Token: 0x06001C19 RID: 7193 RVA: 0x000C4AD1 File Offset: 0x000C2CD1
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

		/// <summary>
		/// 过滤条件
		/// </summary>
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000C4ADA File Offset: 0x000C2CDA
		// (set) Token: 0x06001C1B RID: 7195 RVA: 0x000C4AE2 File Offset: 0x000C2CE2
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

		/// <summary>
		/// 排序列
		/// </summary>
		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x000C4AEB File Offset: 0x000C2CEB
		// (set) Token: 0x06001C1D RID: 7197 RVA: 0x000C4AF3 File Offset: 0x000C2CF3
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

		/// <summary>
		/// 数据来源列
		/// </summary>
		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x000C4AFC File Offset: 0x000C2CFC
		// (set) Token: 0x06001C1F RID: 7199 RVA: 0x000C4B04 File Offset: 0x000C2D04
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

		/// <summary>
		/// 路径分割符号
		/// </summary>
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001C20 RID: 7200 RVA: 0x000C4B0D File Offset: 0x000C2D0D
		// (set) Token: 0x06001C21 RID: 7201 RVA: 0x000C4B1A File Offset: 0x000C2D1A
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

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x000C4B3E File Offset: 0x000C2D3E
		// (set) Token: 0x06001C23 RID: 7203 RVA: 0x000C4B46 File Offset: 0x000C2D46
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

		/// <summary>
		/// 内容分割符号
		/// </summary>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x000C4B66 File Offset: 0x000C2D66
		// (set) Token: 0x06001C25 RID: 7205 RVA: 0x000C4B73 File Offset: 0x000C2D73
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

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x000C4B97 File Offset: 0x000C2D97
		// (set) Token: 0x06001C27 RID: 7207 RVA: 0x000C4B9F File Offset: 0x000C2D9F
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

		/// <summary>
		/// 是否分割内容
		/// </summary>
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x000C4BBF File Offset: 0x000C2DBF
		// (set) Token: 0x06001C29 RID: 7209 RVA: 0x000C4BC7 File Offset: 0x000C2DC7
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

		/// <summary>
		/// 生成下拉目录树
		/// </summary>
		// Token: 0x06001C2A RID: 7210 RVA: 0x000C4BD0 File Offset: 0x000C2DD0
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

		/// <summary>
		/// 目录树宽度
		/// </summary>
		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x000C4D2C File Offset: 0x000C2F2C
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x000C4D34 File Offset: 0x000C2F34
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

		/// <summary>
		/// 目录树高度
		/// </summary>
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001C2D RID: 7213 RVA: 0x000C4D40 File Offset: 0x000C2F40
		// (set) Token: 0x06001C2E RID: 7214 RVA: 0x000C4D51 File Offset: 0x000C2F51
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

		// Token: 0x04000BDC RID: 3036
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BDD RID: 3037
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BDE RID: 3038
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BDF RID: 3039
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000BE0 RID: 3040
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BE1 RID: 3041
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BE2 RID: 3042
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BE3 RID: 3043
		private char <<EMPTY_NAME>>;

		// Token: 0x04000BE4 RID: 3044
		private char <<EMPTY_NAME>>;

		// Token: 0x04000BE5 RID: 3045
		private int <<EMPTY_NAME>>;

		// Token: 0x04000BE6 RID: 3046
		private int <<EMPTY_NAME>>;

		// Token: 0x04000BE7 RID: 3047
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BE8 RID: 3048
		private string <<EMPTY_NAME>>;
	}
}
