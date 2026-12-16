using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000526 RID: 1318
	[ComVisible(true)]
	public class Table : Control
	{
		// Token: 0x0600569D RID: 22173 RVA: 0x00223A04 File Offset: 0x00221C04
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

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x0600569E RID: 22174 RVA: 0x00223A50 File Offset: 0x00221C50
		// (set) Token: 0x0600569F RID: 22175 RVA: 0x00223A68 File Offset: 0x00221C68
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

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x060056A0 RID: 22176 RVA: 0x00223A81 File Offset: 0x00221C81
		// (set) Token: 0x060056A1 RID: 22177 RVA: 0x00223A99 File Offset: 0x00221C99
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

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x060056A2 RID: 22178 RVA: 0x00223AB2 File Offset: 0x00221CB2
		// (set) Token: 0x060056A3 RID: 22179 RVA: 0x00223ACA File Offset: 0x00221CCA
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

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x060056A4 RID: 22180 RVA: 0x00223AE3 File Offset: 0x00221CE3
		// (set) Token: 0x060056A5 RID: 22181 RVA: 0x00223AF5 File Offset: 0x00221CF5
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

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x060056A6 RID: 22182 RVA: 0x00223B08 File Offset: 0x00221D08
		// (set) Token: 0x060056A7 RID: 22183 RVA: 0x00223B1A File Offset: 0x00221D1A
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

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x060056A8 RID: 22184 RVA: 0x00223B2D File Offset: 0x00221D2D
		// (set) Token: 0x060056A9 RID: 22185 RVA: 0x00223B3F File Offset: 0x00221D3F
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

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x060056AA RID: 22186 RVA: 0x00223B54 File Offset: 0x00221D54
		// (set) Token: 0x060056AB RID: 22187 RVA: 0x00223B64 File Offset: 0x00221D64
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

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x060056AC RID: 22188 RVA: 0x00223BD9 File Offset: 0x00221DD9
		// (set) Token: 0x060056AD RID: 22189 RVA: 0x00223BEB File Offset: 0x00221DEB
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

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x060056AE RID: 22190 RVA: 0x00223C2A File Offset: 0x00221E2A
		// (set) Token: 0x060056AF RID: 22191 RVA: 0x00223C48 File Offset: 0x00221E48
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

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x060056B0 RID: 22192 RVA: 0x00223CA7 File Offset: 0x00221EA7
		// (set) Token: 0x060056B1 RID: 22193 RVA: 0x00223CC3 File Offset: 0x00221EC3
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

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x060056B2 RID: 22194 RVA: 0x00223CFB File Offset: 0x00221EFB
		// (set) Token: 0x060056B3 RID: 22195 RVA: 0x00223D13 File Offset: 0x00221F13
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

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x060056B4 RID: 22196 RVA: 0x00223D2C File Offset: 0x00221F2C
		// (set) Token: 0x060056B5 RID: 22197 RVA: 0x00223D48 File Offset: 0x00221F48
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

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x060056B6 RID: 22198 RVA: 0x00223D65 File Offset: 0x00221F65
		// (set) Token: 0x060056B7 RID: 22199 RVA: 0x00223D81 File Offset: 0x00221F81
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

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x060056B8 RID: 22200 RVA: 0x00223D9E File Offset: 0x00221F9E
		// (set) Token: 0x060056B9 RID: 22201 RVA: 0x00223DA6 File Offset: 0x00221FA6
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

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x060056BA RID: 22202 RVA: 0x00223DAF File Offset: 0x00221FAF
		// (set) Token: 0x060056BB RID: 22203 RVA: 0x00223DB7 File Offset: 0x00221FB7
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

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x060056BC RID: 22204 RVA: 0x00223DC0 File Offset: 0x00221FC0
		// (set) Token: 0x060056BD RID: 22205 RVA: 0x00223DC8 File Offset: 0x00221FC8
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

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x060056BE RID: 22206 RVA: 0x00223DD1 File Offset: 0x00221FD1
		public Table Table
		{
			get
			{
				return OO_00oOO.Tables[((OOOoO__0_o0)this.Ooo_.o..DataSource).oo0O.oo_O0__O.()];
			}
		}

		// Token: 0x0400223E RID: 8766
		private oO0__0Oo0 <<EMPTY_NAME>>;

		// Token: 0x0400223F RID: 8767
		private string <<EMPTY_NAME>>;

		// Token: 0x04002240 RID: 8768
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002241 RID: 8769
		private bool <<EMPTY_NAME>>;
	}
}
