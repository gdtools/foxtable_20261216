using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// Table控件
	/// </summary>
	// Token: 0x02000539 RID: 1337
	[ComVisible(true)]
	public class Table : Control
	{
		// Token: 0x06005987 RID: 22919 RVA: 0x002608BC File Offset: 0x0025EABC
		internal Table(oO0__0Oo0 A_0) : base(A_0, ControlTypeEnum.Table)
		{
			this.Ooo_.o. = true;
			this.OOOoo.OO00o_. = true;
			this.Ooo_.o. = A_0;
			if (Environment.OSVersion.Version.Major >= 6)
			{
				this.Ooo_.o..BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
			}
		}

		/// <summary>
		/// 每页最小应该打印的行数
		/// </summary>
		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06005988 RID: 22920 RVA: 0x00260908 File Offset: 0x0025EB08
		// (set) Token: 0x06005989 RID: 22921 RVA: 0x00260920 File Offset: 0x0025EB20
		[o_00__("1604")]
		public int MinRows
		{
			get
			{
				return this.O0_.__0o..PrintSettings.GetMinRows(this.Ooo_.o.);
			}
			set
			{
				this.O0_.__0o..PrintSettings.SetMinRows(this.Ooo_.o., value);
			}
		}

		/// <summary>
		/// 表示每页最多可打印的行数
		/// </summary>
		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x0600598A RID: 22922 RVA: 0x00260939 File Offset: 0x0025EB39
		// (set) Token: 0x0600598B RID: 22923 RVA: 0x00260951 File Offset: 0x0025EB51
		[o_00__("1604")]
		public int MaxRows
		{
			get
			{
				return this.O0_.__0o..PrintSettings.GetMaxRows(this.Ooo_.o.);
			}
			set
			{
				this.O0_.__0o..PrintSettings.SetMaxRows(this.Ooo_.o., value);
			}
		}

		/// <summary>
		/// 表示是否打印行号
		/// </summary>
		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x0600598C RID: 22924 RVA: 0x0026096A File Offset: 0x0025EB6A
		// (set) Token: 0x0600598D RID: 22925 RVA: 0x00260982 File Offset: 0x0025EB82
		public bool PrintRowNumber
		{
			get
			{
				return this.O0_.__0o..PrintSettings.GetPrintRowNumber(this.Ooo_.o.);
			}
			set
			{
				this.O0_.__0o..PrintSettings.SetPrintRowNumber(this.Ooo_.o., value);
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x0600598E RID: 22926 RVA: 0x0026099B File Offset: 0x0025EB9B
		// (set) Token: 0x0600598F RID: 22927 RVA: 0x002609AD File Offset: 0x0025EBAD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ListMode
		{
			get
			{
				return this.Ooo_.o..o.OoO00OOo0O0o..ListMode;
			}
			set
			{
				this.Ooo_.o..o.OoO00OOo0O0o..ListMode = value;
			}
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06005990 RID: 22928 RVA: 0x002609C0 File Offset: 0x0025EBC0
		// (set) Token: 0x06005991 RID: 22929 RVA: 0x002609D2 File Offset: 0x0025EBD2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShowCheckBox
		{
			get
			{
				return this.Ooo_.o..o.OoO00OOo0O0o..ShowCheckBox;
			}
			set
			{
				this.Ooo_.o..o.OoO00OOo0O0o..ShowCheckBox = value;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06005992 RID: 22930 RVA: 0x002609E5 File Offset: 0x0025EBE5
		// (set) Token: 0x06005993 RID: 22931 RVA: 0x002609F7 File Offset: 0x0025EBF7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AllowClickSort
		{
			get
			{
				return this.Ooo_.o..o.OoO00OOo0O0o..AllowClickSort;
			}
			set
			{
				this.Ooo_.o..o.OoO00OOo0O0o..AllowClickSort = value;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06005994 RID: 22932 RVA: 0x00260A0C File Offset: 0x0025EC0C
		// (set) Token: 0x06005995 RID: 22933 RVA: 0x00260A1C File Offset: 0x0025EC1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GridLineDirectionEnum GridLineDirection
		{
			get
			{
				GridLineDirectionEnum result;
				return result;
			}
			set
			{
				switch (value)
				{
				case GridLineDirectionEnum.Both:
					this.Ooo_.o..Styles.Normal.Border.Direction = BorderDirEnum.Both;
					return;
				case GridLineDirectionEnum.Horizontal:
					this.Ooo_.o..Styles.Normal.Border.Direction = BorderDirEnum.Horizontal;
					return;
				case GridLineDirectionEnum.Vertical:
					this.Ooo_.o..Styles.Normal.Border.Direction = BorderDirEnum.Vertical;
					return;
				default:
					return;
				}
			}
		}

		/// <summary>
		/// 设置样式
		/// </summary>
		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06005996 RID: 22934 RVA: 0x00260A91 File Offset: 0x0025EC91
		// (set) Token: 0x06005997 RID: 22935 RVA: 0x00260AA3 File Offset: 0x0025ECA3
		public new string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.Ooo_.o.);
			}
			set
			{
				if (Operators.CompareString(Main.O0.oOO00..o0_O._oO00_0O.(this.Ooo_.o.), value, true) != 0)
				{
					this.Table.Theme = value;
					if (this.Ooo_.o..FindForm() == null)
					{
						this.Table.Oo.O0oO.();
					}
				}
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06005998 RID: 22936 RVA: 0x00260AE2 File Offset: 0x0025ECE2
		// (set) Token: 0x06005999 RID: 22937 RVA: 0x00260B00 File Offset: 0x0025ED00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color GridColor
		{
			get
			{
				return this.Ooo_.o..Styles.Normal.Border.Color;
			}
			set
			{
				this.Ooo_.o..Styles.Normal.Border.Color = value;
				if (this.Ooo_.o..Styles.Contains("CurrentRow"))
				{
					this.Ooo_.o..Styles["CurrentRow"].Border.Color = value;
				}
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x0600599A RID: 22938 RVA: 0x00260B5F File Offset: 0x0025ED5F
		// (set) Token: 0x0600599B RID: 22939 RVA: 0x00260B7B File Offset: 0x0025ED7B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int BorderWidth
		{
			get
			{
				return this.Ooo_.o..Styles.Normal.Border.Width;
			}
			set
			{
				this.Ooo_.o..Styles.Normal.Border.Width = value;
				this.Ooo_.o..Styles.EmptyArea.Border.Width = value;
			}
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x0600599C RID: 22940 RVA: 0x00260BB3 File Offset: 0x0025EDB3
		// (set) Token: 0x0600599D RID: 22941 RVA: 0x00260BCB File Offset: 0x0025EDCB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool RowHeaderVisible
		{
			get
			{
				return this.Ooo_.o..Cols[0].Visible;
			}
			set
			{
				this.Ooo_.o..Cols[0].Visible = value;
			}
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x0600599E RID: 22942 RVA: 0x00260BE4 File Offset: 0x0025EDE4
		// (set) Token: 0x0600599F RID: 22943 RVA: 0x00260C00 File Offset: 0x0025EE00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color CurrentRowBackColor
		{
			get
			{
				return this.Ooo_.o..Styles["CurrentRow"].BackColor;
			}
			set
			{
				this.Ooo_.o..Styles["CurrentRow"].BackColor = value;
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x060059A0 RID: 22944 RVA: 0x00260C1D File Offset: 0x0025EE1D
		// (set) Token: 0x060059A1 RID: 22945 RVA: 0x00260C39 File Offset: 0x0025EE39
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color CurrentRowForeColor
		{
			get
			{
				return this.Ooo_.o..Styles["CurrentRow"].ForeColor;
			}
			set
			{
				this.Ooo_.o..Styles["CurrentRow"].ForeColor = value;
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x060059A2 RID: 22946 RVA: 0x00260C56 File Offset: 0x0025EE56
		// (set) Token: 0x060059A3 RID: 22947 RVA: 0x00260C5E File Offset: 0x0025EE5E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ColumnList
		{
			get
			{
				return this.Ooo_.o.;
			}
			set
			{
				this.Ooo_.o. = value;
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x060059A4 RID: 22948 RVA: 0x00260C67 File Offset: 0x0025EE67
		// (set) Token: 0x060059A5 RID: 22949 RVA: 0x00260C6F File Offset: 0x0025EE6F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool FocusRect
		{
			get
			{
				return this.Ooo_.o.;
			}
			set
			{
				this.Ooo_.o. = value;
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x060059A6 RID: 22950 RVA: 0x00260C78 File Offset: 0x0025EE78
		// (set) Token: 0x060059A7 RID: 22951 RVA: 0x00260C80 File Offset: 0x0025EE80
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AllowEdit
		{
			get
			{
				return this.OOOoo.OO00o_.;
			}
			set
			{
				this.OOOoo.OO00o_. = value;
			}
		}

		/// <summary>
		/// 返回此控件所绑定的Table
		/// </summary>
		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x060059A8 RID: 22952 RVA: 0x00260C89 File Offset: 0x0025EE89
		public Table Table
		{
			get
			{
				return OO_00oOO.Tables[((OOOoO__0_o0)this.Ooo_.o..DataSource).oo0O.oo_O0__O.()];
			}
		}

		// Token: 0x04002330 RID: 9008
		private oO0__0Oo0 <<EMPTY_NAME>>;

		// Token: 0x04002331 RID: 9009
		private string <<EMPTY_NAME>>;

		// Token: 0x04002332 RID: 9010
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002333 RID: 9011
		private bool <<EMPTY_NAME>>;
	}
}
