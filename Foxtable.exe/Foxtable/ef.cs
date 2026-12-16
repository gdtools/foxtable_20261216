using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200035C RID: 860
	[DesignerGenerated]
	internal partial class ef : Form
	{
		// Token: 0x060035B0 RID: 13744 RVA: 0x0017377C File Offset: 0x0017197C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0._o_oO. != null)
				{
					this.o0._o_oO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x001737BC File Offset: 0x001719BC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ef));
			this.o0.OOo.(new C1FlexGrid());
			this.o0.OOo.(new C1Button());
			this.o_.0000_.(new C1Button());
			this.o_OoooO_O0.oo.(new C1Button());
			this.o_oO.O0Oo.(new C1Button());
			this.Oo0O___o_o_0.o.(new C1Button());
			this.o0.OOo.(new ListBox());
			this.o.___0_0.(new C1Button());
			((ISupportInitialize)this.O.o_O0.()).BeginInit();
			base.SuspendLayout();
			this.O.o_O0.().AllowDragging = AllowDraggingEnum.None;
			this.O.o_O0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.O.o_O0.().AutoClipboard = true;
			this.O.o_O0.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.O.o_O0.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.O.o_O0.().ExtendLastCol = true;
			this.O.o_O0.().Font = new Font("宋体", 9f);
			this.O.o_O0.().Location = new Point(18, 18);
			this.O.o_O0.().Margin = new Padding(4, 4, 4, 4);
			this.O.o_O0.().Name = "C1FlexGrid1";
			this.O.o_O0.().Rows.Count = 1;
			this.O.o_O0.().Rows.DefaultSize = 21;
			this.O.o_O0.().SelectionMode = SelectionModeEnum.Cell;
			this.O.o_O0.().Size = new Size(731, 311);
			this.O.o_O0.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.O.o_O0.().TabIndex = 0;
			this.O.o_O0.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.O.o_O0.().Location = new Point(836, 339);
			this.O.o_O0.().Margin = new Padding(4, 4, 4, 4);
			this.O.o_O0.().Name = "btnOK";
			this.O.o_O0.().Size = new Size(112, 34);
			this.O.o_O0.().TabIndex = 3;
			this.O.o_O0.().Text = "筛选";
			this.O.o_O0.().UseVisualStyleBackColor = true;
			this.o_OOO.O__.().Location = new Point(18, 339);
			this.o_OOO.O__.().Margin = new Padding(4, 4, 4, 4);
			this.o_OOO.O__.().Name = "btnDelete";
			this.o_OOO.O__.().Size = new Size(112, 34);
			this.o_OOO.O__.().TabIndex = 1;
			this.o_OOO.O__.().Text = "删除条件";
			this.o_OOO.O__.().UseVisualStyleBackColor = true;
			this.o__.OO0__O.().Location = new Point(140, 339);
			this.o__.OO0__O.().Margin = new Padding(4, 4, 4, 4);
			this.o__.OO0__O.().Name = "btnClear";
			this.o__.OO0__O.().Size = new Size(112, 34);
			this.o__.OO0__O.().TabIndex = 2;
			this.o__.OO0__O.().Text = "清除条件";
			this.o__.OO0__O.().UseVisualStyleBackColor = true;
			this.O_0OO.o0O.().Location = new Point(261, 339);
			this.O_0OO.o0O.().Margin = new Padding(4, 4, 4, 4);
			this.O_0OO.o0O.().Name = "btnSave";
			this.O_0OO.o0O.().Size = new Size(112, 34);
			this.O_0OO.o0O.().TabIndex = 11;
			this.O_0OO.o0O.().Text = "保存设置";
			this.O_0OO.o0O.().UseVisualStyleBackColor = true;
			this.O__0o0_.O.().Location = new Point(382, 339);
			this.O__0o0_.O.().Margin = new Padding(4, 4, 4, 4);
			this.O__0o0_.O.().Name = "btnList";
			this.O__0o0_.O.().Size = new Size(112, 34);
			this.O__0o0_.O.().TabIndex = 12;
			this.O__0o0_.O.().Text = "设置管理";
			this.O__0o0_.O.().UseVisualStyleBackColor = true;
			this.O.o_O0.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.O.o_O0.().FormattingEnabled = true;
			this.O.o_O0.().IntegralHeight = false;
			this.O.o_O0.().ItemHeight = 18;
			this.O.o_O0.().Location = new Point(759, 18);
			this.O.o_O0.().Margin = new Padding(4, 4, 4, 4);
			this.O.o_O0.().Name = "ListBox1";
			this.O.o_O0.().Size = new Size(187, 310);
			this.O.o_O0.().TabIndex = 13;
			this.O.Oo_O0Oo_.().Location = new Point(714, 339);
			this.O.Oo_O0Oo_.().Margin = new Padding(4, 4, 4, 4);
			this.O.Oo_O0Oo_.().Name = "Button1";
			this.O.Oo_O0Oo_.().Size = new Size(112, 34);
			this.O.Oo_O0Oo_.().TabIndex = 14;
			this.O.Oo_O0Oo_.().Text = "撤销筛选";
			this.O.Oo_O0Oo_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(966, 388);
			base.Controls.Add(this.O.Oo_O0Oo_.());
			base.Controls.Add(this.O.o_O0.());
			base.Controls.Add(this.O_0OO.o0O.());
			base.Controls.Add(this.O__0o0_.O.());
			base.Controls.Add(this.o__.OO0__O.());
			base.Controls.Add(this.o_OOO.O__.());
			base.Controls.Add(this.O.o_O0.());
			base.Controls.Add(this.O.o_O0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Oo._.1_0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "高级筛选";
			((ISupportInitialize)this.O.o_O0.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x00173DE8 File Offset: 0x00171FE8
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o0._o_oO.;
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x00173DF0 File Offset: 0x00171FF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.OO_OOO.0.);
			EventHandler value2 = new EventHandler(this.o__.OO0__O.);
			ValidateEditEventHandler value3 = new ValidateEditEventHandler(this.OO_OOO.0.);
			C1FlexGrid c1FlexGrid = this.o0._o_oO.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterAddRow -= value;
				c1FlexGrid.EnterCell -= value2;
				c1FlexGrid.ValidateEdit -= value3;
			}
			this.o0._o_oO. = A_0;
			c1FlexGrid = this.o0._o_oO.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterAddRow += value;
				c1FlexGrid.EnterCell += value2;
				c1FlexGrid.ValidateEdit += value3;
			}
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x00173E69 File Offset: 0x00172069
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0._o_oO.;
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x00173E74 File Offset: 0x00172074
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.oO0o_0.);
			C1Button c1Button = this.o0._o_oO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0._o_oO. = A_0;
			c1Button = this.o0._o_oO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x00173EB7 File Offset: 0x001720B7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0oooooOO0.;
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x00173EC0 File Offset: 0x001720C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO_o_0.oo.);
			C1Button o.0oooooOO0. = this.O.0oooooOO0.;
			if (o.0oooooOO0. != null)
			{
				o.0oooooOO0..Click -= value;
			}
			this.O.0oooooOO0. = A_0;
			o.0oooooOO0. = this.O.0oooooOO0.;
			if (o.0oooooOO0. != null)
			{
				o.0oooooOO0..Click += value;
			}
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x00173F03 File Offset: 0x00172103
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0Oo0.O__0o.;
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x00173F0C File Offset: 0x0017210C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0O0o_.O.);
			C1Button c1Button = this.oo0Oo0.O__0o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0Oo0.O__0o. = A_0;
			c1Button = this.oo0Oo0.O__0o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x00173F4F File Offset: 0x0017214F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo0OOo___0.O_.;
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x00173F58 File Offset: 0x00172158
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO_Oo.O0_0_O_O.);
			C1Button c1Button = this.ooo0OOo___0.O_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooo0OOo___0.O_. = A_0;
			c1Button = this.ooo0OOo___0.O_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x00173F9B File Offset: 0x0017219B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0o_Oo0o.;
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x00173FA4 File Offset: 0x001721A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO__00._oo0_o.);
			C1Button o.0o_Oo0o. = this.O.0o_Oo0o.;
			if (o.0o_Oo0o. != null)
			{
				o.0o_Oo0o..Click -= value;
			}
			this.O.0o_Oo0o. = A_0;
			o.0o_Oo0o. = this.O.0o_Oo0o.;
			if (o.0o_Oo0o. != null)
			{
				o.0o_Oo0o..Click += value;
			}
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x00173FE7 File Offset: 0x001721E7
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o0._o_oO.;
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x00173FF0 File Offset: 0x001721F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.o0.OOo.);
			ListBox listBox = this.o0._o_oO.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick -= value;
			}
			this.o0._o_oO. = A_0;
			listBox = this.o0._o_oO.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick += value;
			}
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x00174033 File Offset: 0x00172233
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0._O__.;
		}

		// Token: 0x060035C1 RID: 13761 RVA: 0x0017403C File Offset: 0x0017223C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO_OOO.0.);
			C1Button o0._O__. = this.O0._O__.;
			if (o0._O__. != null)
			{
				o0._O__..Click -= value;
			}
			this.O0._O__. = A_0;
			o0._O__. = this.O0._O__.;
			if (o0._O__. != null)
			{
				o0._O__..Click += value;
			}
		}

		// Token: 0x060035C2 RID: 13762 RVA: 0x00174080 File Offset: 0x00172280
		public ef(Table A_0)
		{
			base.FormClosing += this.OO_OOO.0.;
			base.Load += this.OO_.0_O.;
			base.FormClosed += this.OO_OOO.0.;
			this.Oo.__. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.O.o_O0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			C1FlexGrid c1FlexGrid = this.O.o_O0.();
			c1FlexGrid.Styles.SelectedColumnHeader.Clear();
			c1FlexGrid.Styles.Alternate.Clear();
			c1FlexGrid.Styles.Focus.Clear();
			c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
			c1FlexGrid.FocusRect = FocusRectEnum.Solid;
			c1FlexGrid.AllowSorting = AllowSortingEnum.None;
			this.Oo.__. = A_0;
			this.Oo.__. = new DataView(this.Oo.__., "[Table] = '" + A_0.DataTable.Name + "' And [Type] = " + Conversions.ToString(7), "", DataViewRowState.CurrentRows);
			this.o0._o_oO. = (CurrencyManager)this.BindingContext[this.Oo.__.];
			this.O.o_O0.().DataSource = this.Oo.__.;
			this.O.o_O0.().DisplayMember = "Name";
			this.O.o_O0.().Rows.DefaultSize = 22;
			this.O.o_O0.().Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
		}

		// Token: 0x060035C3 RID: 13763 RVA: 0x00174202 File Offset: 0x00172402
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.Oo.__..o.OOOo. = this.O_0OO.o0O.();
		}

		// Token: 0x060035C4 RID: 13764 RVA: 0x00174218 File Offset: 0x00172418
		private string <<EMPTY_NAME>>()
		{
			string text = "";
			int @fixed = this.O.o_O0.().Rows.Fixed;
			int num = this.O.o_O0.().Rows.Count - 2;
			for (int i = @fixed; i <= num; i++)
			{
				if (Operators.CompareString(text, "", true) > 0)
				{
					text += this.O.o_O0.().ClipSeparators.Substring(1);
				}
				int fixed2 = this.O.o_O0.().Cols.Fixed;
				int num2 = this.O.o_O0.().Cols.Count - 1;
				for (int j = fixed2; j <= num2; j++)
				{
					if (j > this.O.o_O0.().Cols.Fixed)
					{
						text += this.O.o_O0.().ClipSeparators.Substring(0, 1);
					}
					if (this.O.o_O0.().GetData(i, j) == null)
					{
						text = (text ?? "");
					}
					else
					{
						text += this.O.o_O0.().GetData(i, j).ToString();
					}
				}
			}
			return text;
		}

		// Token: 0x060035C5 RID: 13765 RVA: 0x00174320 File Offset: 0x00172520
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O.o_O0.().Rows.Count > 2)
			{
				this.Oo.__..o.OOOo. = this.O_0OO.o0O.();
			}
			this.O.o_O0.().Rows.Count = this.O.o_O0.().Rows.Fixed;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				foreach (Col col in this.Oo.__..Cols)
				{
					string text = col.Caption;
					if (dictionary.ContainsKey(text) || this.Oo.__..Cols.Contains(text))
					{
						text = col.Name;
					}
					dictionary.Add(col.Name, text);
				}
			}
			finally
			{
				IEnumerator<Col> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.O.o_O0.().Cols[1].DataMap = dictionary;
			if (Operators.CompareString(this.Oo.__..o.OOOo., "", true) > 0)
			{
				this.o0.OOo.(this.Oo.__..o.OOOo.);
			}
			this.O.o_O0.().AllowAddNew = true;
		}

		// Token: 0x060035C6 RID: 13766 RVA: 0x0017443C File Offset: 0x0017263C
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.O.o_O0.().AllowAddNew = false;
			this.O.o_O0.().Rows.Count = this.O.o_O0.().Rows.Fixed;
			foreach (string item in A_0.Split(this.O.o_O0.().ClipSeparators.Substring(1).ToCharArray()))
			{
				this.O.o_O0.().AddItem(item);
			}
			int num = this.O.o_O0.().Rows.Count - 1;
			int @fixed = this.O.o_O0.().Rows.Fixed;
			for (int j = num; j >= @fixed; j += -1)
			{
				if (!this.Oo.__..foxGrid.Cols.Contains(this.O.o_O0.()[j, 1].ToString()))
				{
					this.O.o_O0.().RemoveItem(j);
				}
			}
			this.O.o_O0.().AllowAddNew = true;
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x00174526 File Offset: 0x00172726
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			this.O.o_O0.()[A_1.Row, 0] = "And";
			this.O.o_O0.()[A_1.Row, 2] = "等于";
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x00174558 File Offset: 0x00172758
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O.o_O0.().Rows.Count > 2 && this.O.o_O0.().Row >= this.O.o_O0.().Rows.Fixed)
			{
				this.O.o_O0.().Rows.Remove(this.O.o_O0.().Row);
			}
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x001745B4 File Offset: 0x001727B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.O.o_O0.();
			if (Operators.CompareString(text, "", true) > 0)
			{
				Filter.OoO.ooo0Oo_00.(this.Oo.__., text, false);
				Main.O0.oOO00..Refresh();
			}
		}

		// Token: 0x060035CA RID: 13770 RVA: 0x001745F0 File Offset: 0x001727F0
		private string <<EMPTY_NAME>>()
		{
			int num;
			string result;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int num3 = this.O.o_O0.().Rows.Fixed;
				IL_1B:
				num2 = 3;
				string text = "";
				IL_24:
				num2 = 4;
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.Oo.__.);
				for (;;)
				{
					IL_61B:
					num2 = 6;
					if (num3 > this.O.o_O0.().Rows.Count - 1)
					{
						goto IL_636;
					}
					IL_38:
					num2 = 7;
					int @fixed = this.O.o_O0.().Cols.Fixed;
					int num4 = this.O.o_O0.().Cols.Count - 2;
					for (int i = @fixed; i <= num4; i++)
					{
						IL_62:
						num2 = 8;
						if (this.O.o_O0.()[num3, i] == null)
						{
							IL_75:
							num2 = 9;
							num3++;
							goto IL_61B;
						}
						IL_83:
						num2 = 11;
					}
					IL_92:
					num2 = 12;
					if (num3 > this.O.o_O0.().Rows.Fixed)
					{
						IL_A9:
						num2 = 13;
						text = text + " " + this.O.o_O0.()[num3, 0].ToString() + " ";
					}
					IL_D2:
					num2 = 14;
					string text2 = this.O.o_O0.()[num3, 1].ToString();
					IL_EA:
					num2 = 15;
					string str;
					if (flag)
					{
						IL_F1:
						num2 = 16;
						str = OooOOoOOo.O0Oo.o_0.(text2, this.Oo.__.);
					}
					else
					{
						IL_105:
						num2 = 18;
						str = "[" + text2 + "]";
					}
					IL_11B:
					num2 = 19;
					text += str;
					IL_129:
					num2 = 20;
					if (Operators.CompareString(this.O.o_O0.().GetDataDisplay(num3, 3), "", true) == 0)
					{
						IL_147:
						num2 = 21;
						if (Operators.CompareString(this.O.o_O0.()[num3, 2].ToString(), "等于", true) == 0)
						{
							IL_16A:
							num2 = 22;
							text += " Is Null";
						}
						else
						{
							IL_180:
							num2 = 24;
							if (Operators.CompareString(this.O.o_O0.()[num3, 2].ToString(), "不等于", true) == 0)
							{
								IL_1A6:
								num2 = 25;
								text += " Is Not Null";
							}
						}
					}
					else
					{
						IL_1BC:
						num2 = 27;
						if (this.O.o_O0.()[num3, 2].ToString().EndsWith("类似"))
						{
							IL_1E1:
							num2 = 28;
							string text3 = this.O.o_O0.()[num3, 3].ToString();
							IL_1F9:
							num2 = 29;
							if (Operators.CompareString(text3, "", true) > 0)
							{
								IL_20C:
								num2 = 30;
								string text4 = o00O_O.oo0.0o0_0.(5);
								IL_217:
								num2 = 31;
								text3 = text3.Replace("[*]", text4);
								IL_22A:
								num2 = 32;
								text3 = text3.Replace("*", "%");
								IL_240:
								num2 = 33;
								text3 = text3.Replace(text4, "[*]");
							}
							IL_253:
							num2 = 34;
							if (Operators.CompareString(this.O.o_O0.()[num3, 2].ToString(), "类似", true) == 0)
							{
								IL_276:
								num2 = 35;
								text = text + " Like '" + text3 + "'";
							}
							else
							{
								IL_293:
								num2 = 37;
								text = text + " Not Like '" + text3 + "'";
							}
						}
						else
						{
							IL_2B0:
							num2 = 39;
							if (Operators.CompareString(this.O.o_O0.()[num3, 2].ToString(), "包含", true) == 0)
							{
								IL_2D3:
								num2 = 40;
								text = text + " Like '%" + this.O.o_O0.()[num3, 3].ToString() + "%'";
							}
							else
							{
								IL_301:
								num2 = 42;
								if (Operators.CompareString(this.O.o_O0.()[num3, 2].ToString(), "不包含", true) == 0)
								{
									IL_324:
									num2 = 43;
									text = text + " Not Like '%" + this.O.o_O0.()[num3, 3].ToString() + "%'";
								}
								else
								{
									IL_352:
									num2 = 45;
									string left = this.O.o_O0.()[num3, 2].ToString();
									IL_36A:
									num2 = 47;
									if (Operators.CompareString(left, "等于", true) == 0)
									{
										IL_37C:
										num2 = 48;
										text += " = ";
									}
									else
									{
										IL_392:
										num2 = 50;
										if (Operators.CompareString(left, "不等于", true) == 0)
										{
											IL_3A4:
											num2 = 51;
											text += " <> ";
										}
										else
										{
											IL_3BA:
											num2 = 53;
											if (Operators.CompareString(left, "大于", true) == 0)
											{
												IL_3CC:
												num2 = 54;
												text += " > ";
											}
											else
											{
												IL_3DF:
												num2 = 56;
												if (Operators.CompareString(left, "不大于", true) == 0)
												{
													IL_3F1:
													num2 = 57;
													text += " <= ";
												}
												else
												{
													IL_404:
													num2 = 59;
													if (Operators.CompareString(left, "小于", true) == 0)
													{
														IL_416:
														num2 = 60;
														text += " < ";
													}
													else
													{
														IL_429:
														num2 = 62;
														if (Operators.CompareString(left, "不小于", true) == 0)
														{
															IL_43B:
															num2 = 63;
															text += " >= ";
														}
													}
												}
											}
										}
									}
									IL_44C:
									num2 = 64;
									DataCol dataCol = OO_00oOO.DataTables[this.Oo.__..View.oo_Oo_Oo._oo.().TableName].DataCols[text2];
									IL_47C:
									num2 = 65;
									if (dataCol.IsString)
									{
										IL_488:
										num2 = 66;
										text = text + "'" + this.O.o_O0.()[num3, 3].ToString() + "'";
									}
									else
									{
										IL_4B6:
										num2 = 68;
										if (dataCol.IsNumeric || dataCol.IsBoolean)
										{
											IL_4CB:
											num2 = 69;
											text += this.O.o_O0.()[num3, 3].ToString();
										}
										else
										{
											IL_4EF:
											num2 = 71;
											if (dataCol.IsDate)
											{
												IL_4FE:
												num2 = 72;
												DateTime dateTime;
												if (!DateTime.TryParse(this.O.o_O0.()[num3, 3].ToString(), out dateTime))
												{
													break;
												}
												IL_541:
												num2 = 75;
												string str2 = Strings.Format(dateTime, "MM/dd/yyyy HH:mm:ss");
												IL_557:
												num2 = 76;
												if (flag)
												{
													IL_561:
													num2 = 77;
													if (this.Oo.__..DataTable.SourceType == 1)
													{
														IL_577:
														num2 = 78;
														str2 = "#" + str2 + "#";
													}
													else
													{
														IL_58F:
														num2 = 80;
														if (this.Oo.__..DataTable.SourceType == 2)
														{
															IL_5A5:
															num2 = 81;
															str2 = "'" + str2 + "'";
														}
														else
														{
															IL_5BD:
															num2 = 83;
															if (this.Oo.__..DataTable.SourceType == 3)
															{
																IL_5D3:
																num2 = 84;
																str2 = "TO_DATE('" + str2 + "', 'MM/DD/YYYY HH24:MI:SS')";
															}
														}
													}
												}
												else
												{
													IL_5EB:
													num2 = 86;
													str2 = "#" + str2 + "#";
												}
												IL_601:
												num2 = 87;
												text += str2;
											}
										}
									}
									IL_60F:
									dataCol = null;
								}
							}
						}
					}
					IL_612:
					num2 = 89;
					num3++;
				}
				IL_51D:
				num2 = 73;
				MessageBox.Show("无效日期值!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_533:
				num2 = 74;
				result = "";
				goto IL_63C;
				IL_636:
				num2 = 91;
				result = text;
				IL_63C:
				goto IL_7FE;
				IL_641:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_7BF:
				goto IL_7F3;
				IL_7C1:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7D1:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_7C1;
			}
			IL_7F3:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7FE:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060035CB RID: 13771 RVA: 0x00174E20 File Offset: 0x00173020
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.o_O0.().Rows.Count = this.O.o_O0.().Rows.Fixed + 1;
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x00174E44 File Offset: 0x00173044
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				C1FlexGrid c1FlexGrid = this.O.o_O0.();
				IL_10:
				num2 = 3;
				if (c1FlexGrid.Col != 3 || c1FlexGrid.Row < c1FlexGrid.Rows.Fixed)
				{
					goto IL_35F;
				}
				IL_34:
				num2 = 4;
				string text = "";
				IL_3D:
				num2 = 5;
				if (c1FlexGrid.GetData(c1FlexGrid.Row, 1) == null)
				{
					goto IL_64;
				}
				IL_4E:
				num2 = 6;
				text = c1FlexGrid.GetData(c1FlexGrid.Row, 1).ToString();
				IL_64:
				num2 = 7;
				if (Operators.CompareString(text, "", true) == 0 || !this.Oo.__..Cols.Contains(text))
				{
					goto IL_35F;
				}
				IL_8F:
				num2 = 9;
				CellStyle cellStyle = c1FlexGrid.GetCellRange(c1FlexGrid.Row, 3).StyleNew;
				IL_AA:
				num2 = 10;
				Col col = this.Oo.__..Cols[text];
				IL_C1:
				num2 = 11;
				DataColumn dataColumn = this.Oo.__..DataTable.BaseTable.Columns[text];
				IL_E2:
				num2 = 12;
				cellStyle.ComboList = "";
				IL_F1:
				num2 = 13;
				cellStyle.EditMask = this.Oo.__..foxGrid.Cols[text].EditMask;
				IL_117:
				num2 = 14;
				cellStyle.Format = this.Oo.__..foxGrid.Cols[text].Format;
				IL_13D:
				num2 = 15;
				if (Operators.CompareString(col.ComboList, "", true) <= 0)
				{
					goto IL_197;
				}
				IL_155:
				num2 = 16;
				if (!col.AllowDirectType)
				{
					goto IL_181;
				}
				IL_161:
				num2 = 17;
				cellStyle.ComboList = "|" + col.ComboList;
				goto IL_35C;
				IL_181:
				num2 = 19;
				cellStyle.ComboList = col.ComboList;
				goto IL_35C;
				IL_197:
				num2 = 21;
				if (dataColumn.DataType != typeof(string) || dataColumn.MaxLength <= 0 || dataColumn.MaxLength >= 64)
				{
					goto IL_35C;
				}
				IL_1CB:
				num2 = 22;
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(this.Oo.__.);
				IL_1DB:
				num2 = 23;
				if (!flag)
				{
					goto IL_32C;
				}
				IL_1E5:
				num2 = 24;
				string str = OooOOoOOo.o._0_0o_.(this.Oo.__..DataTable._Adapter.SelectCommand.CommandText);
				IL_209:
				num2 = 25;
				text = OooOOoOOo.O0Oo.o_0.(text, this.Oo.__.);
				IL_21B:
				num2 = 26;
				string text2 = "Select distinct top 100 " + text + " from " + str;
				IL_233:
				num2 = 27;
				if (Operators.CompareString(this.Oo.__..DataTable.O._0_., "", true) <= 0)
				{
					goto IL_275;
				}
				IL_254:
				num2 = 28;
				text2 = text2 + " where " + this.Oo.__..DataTable.O._0_.;
				IL_275:
				num2 = 29;
				DataTable dataTable = new DataTable();
				IL_27F:
				num2 = 30;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text2, this.Oo.__..DataTable.frd_Connection);
				IL_29B:
				num2 = 31;
				oleDbDataAdapter.Fill(dataTable);
				IL_2A8:
				num2 = 32;
				StringBuilder stringBuilder = new StringBuilder();
				IL_2B2:
				num2 = 33;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_2D3:
					num2 = 34;
					stringBuilder.Append("|" + dataRow[0].ToString());
					IL_2F5:
					num2 = 35;
				}
				IL_301:
				num2 = 36;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_319:
				num2 = 37;
				cellStyle.ComboList = stringBuilder.ToString();
				goto IL_35C;
				IL_32C:
				num2 = 39;
				cellStyle.ComboList = "|" + this.Oo.__..DataTable.GetComboListString(text, "", "");
				IL_35C:
				cellStyle = null;
				IL_35F:
				goto IL_455;
				IL_364:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_416:
				goto IL_44A;
				IL_418:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_428:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_418;
			}
			IL_44A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_455:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x001752CC File Offset: 0x001734CC
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (A_1.Col == 3 && this.O.o_O0.().Editor != null)
			{
				string text = this.O.o_O0.().Editor.Text;
				text = text.Trim(new char[]
				{
					'\n',
					'\r'
				});
				this.O.o_O0.().Editor.Text = text;
			}
		}

		// Token: 0x060035CE RID: 13774 RVA: 0x00175328 File Offset: 0x00173528
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002(this.Oo.__., ExtendTablePropertyTypeEnum.AdvancedFilter).ShowDialog();
		}

		// Token: 0x060035CF RID: 13775 RVA: 0x0017533C File Offset: 0x0017353C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.O_0OO.o0O.();
			if (Operators.CompareString(text, "", true) > 0)
			{
				new O\u3002\u3000\u3002\u3002\u3000(this.Oo.__., text, ExtendTablePropertyTypeEnum.AdvancedFilter).ShowDialog();
			}
		}

		// Token: 0x060035D0 RID: 13776 RVA: 0x00175372 File Offset: 0x00173572
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OooOOoOOo.Oo._oOo0Oo__oo.(this.Oo.__.))
			{
				this.Oo.__..DataTable.O.ooO0O0.();
				return;
			}
			this.Oo.__..Filter = "";
			this.Oo.__..Grid.Refresh();
		}

		// Token: 0x060035D1 RID: 13777 RVA: 0x001753B4 File Offset: 0x001735B4
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (this.o0._o_oO..Position >= 0)
			{
				string text = ((DataRowView)this.o0._o_oO..Current)["Property"].ToString();
				if (Operators.CompareString(text, "", true) > 0)
				{
					this.o0.OOo.(text);
				}
			}
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x00175405 File Offset: 0x00173605
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040015A2 RID: 5538
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040015A3 RID: 5539
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040015A4 RID: 5540
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015A5 RID: 5541
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015A6 RID: 5542
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015A7 RID: 5543
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015A8 RID: 5544
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015A9 RID: 5545
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040015AA RID: 5546
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015AB RID: 5547
		internal Table <<EMPTY_NAME>>;

		// Token: 0x040015AC RID: 5548
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040015AD RID: 5549
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x040015AE RID: 5550
		private DataTable <<EMPTY_NAME>>;
	}
}
