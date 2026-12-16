using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000341 RID: 833
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3000\u3002 : Form
	{
		// Token: 0x060031FB RID: 12795 RVA: 0x00144B74 File Offset: 0x00142D74
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0oOO._o0000. != null)
				{
					this.o0oOO._o0000..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x00144BB4 File Offset: 0x00142DB4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oooO__O.o.(new C1FlexGrid());
			this.o__0_0.o_OO.(new C1Button());
			this.OO.o0_o_O0.(new C1Button());
			this.OoO._0oO_____.(new C1Button());
			this.oooO__O.o.(new C1Button());
			this.o0oOO._o0000.(new Label());
			this.o0oOO._o0000.(new C1CheckBox());
			((ISupportInitialize)this.oooO__O.o.()).BeginInit();
			base.SuspendLayout();
			this.oooO__O.o.().AllowDragging = AllowDraggingEnum.None;
			this.oooO__O.o.().AllowSorting = AllowSortingEnum.None;
			this.oooO__O.o.().ColumnInfo = "3,0,0,40,0,0,Columns:0{Width:92;Caption:\"名称\";}\t1{Width:94;Caption:\"类型\";Style:\"DataType:System.Int32;TextAlign:RightCenter;\";}\t2{Caption:\"候选值\";}\t";
			this.oooO__O.o.().ExtendLastCol = true;
			this.oooO__O.o.().Location = new Point(12, 12);
			this.oooO__O.o.().Name = "C1FlexGrid1";
			this.oooO__O.o.().Rows.Count = 1;
			this.oooO__O.o.().Rows.DefaultSize = 22;
			this.oooO__O.o.().Size = new Size(485, 222);
			this.oooO__O.o.().TabIndex = 0;
			this.o__0_0.o_OO.().Location = new Point(340, 298);
			this.o__0_0.o_OO.().Name = "btnOk";
			this.o__0_0.o_OO.().Size = new Size(75, 23);
			this.o__0_0.o_OO.().TabIndex = 1;
			this.o__0_0.o_OO.().Text = "确定";
			this.o__0_0.o_OO.().UseVisualStyleBackColor = true;
			this.O_000Oo.o_.().CausesValidation = false;
			this.O_000Oo.o_.().Location = new Point(421, 298);
			this.O_000Oo.o_.().Name = "btnCancel";
			this.O_000Oo.o_.().Size = new Size(75, 23);
			this.O_000Oo.o_.().TabIndex = 2;
			this.O_000Oo.o_.().Text = "取消";
			this.O_000Oo.o_.().UseVisualStyleBackColor = true;
			this.o.OooOo_O0___0.().Location = new Point(12, 298);
			this.o.OooOo_O0___0.().Name = "btnAdd";
			this.o.OooOo_O0___0.().Size = new Size(75, 23);
			this.o.OooOo_O0___0.().TabIndex = 3;
			this.o.OooOo_O0___0.().Text = "增加";
			this.o.OooOo_O0___0.().UseVisualStyleBackColor = true;
			this.o_0_0o._.().Location = new Point(93, 298);
			this.o_0_0o._.().Name = "btnDel";
			this.o_0_0o._.().Size = new Size(75, 23);
			this.o_0_0o._.().TabIndex = 4;
			this.o_0_0o._.().Text = "删除";
			this.o_0_0o._.().UseVisualStyleBackColor = true;
			this.oooO__O.o.().AutoSize = true;
			this.oooO__O.o.().Location = new Point(12, 246);
			this.oooO__O.o.().Name = "Label1";
			this.oooO__O.o.().Size = new Size(341, 12);
			this.oooO__O.o.().TabIndex = 5;
			this.oooO__O.o.().Text = "提示：候选值之间用符号\"|\"隔开，例如：华东|华北|华南|西北";
			this.oooO__O.o.().AutoSize = true;
			this.oooO__O.o.().Checked = true;
			this.oooO__O.o.().CheckState = CheckState.Checked;
			this.oooO__O.o.().Location = new Point(12, 269);
			this.oooO__O.o.().Name = "CheckBox1";
			this.oooO__O.o.().Size = new Size(96, 16);
			this.oooO__O.o.().TabIndex = 6;
			this.oooO__O.o.().Text = "记忆密码属性";
			this.oooO__O.o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(509, 333);
			base.Controls.Add(this.oooO__O.o.());
			base.Controls.Add(this.oooO__O.o.());
			base.Controls.Add(this.o_0_0o._.());
			base.Controls.Add(this.o.OooOo_O0___0.());
			base.Controls.Add(this.O_000Oo.o_.());
			base.Controls.Add(this.o__0_0.o_OO.());
			base.Controls.Add(this.oooO__O.o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.oOO...";
			base.ShowIcon = false;
			this.Text = "扩展用户属性设置";
			((ISupportInitialize)this.oooO__O.o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x0014503D File Offset: 0x0014323D
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o0oOO._o0000.;
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00145048 File Offset: 0x00143248
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			ValidateEditEventHandler value = new ValidateEditEventHandler(this.o.OooOo_O0___0.);
			C1FlexGrid c1FlexGrid = this.o0oOO._o0000.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.ValidateEdit -= value;
			}
			this.o0oOO._o0000. = A_0;
			c1FlexGrid = this.o0oOO._o0000.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.ValidateEdit += value;
			}
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x0014508B File Offset: 0x0014328B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oOO._o0000.;
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x00145094 File Offset: 0x00143294
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.OooOo_O0___0.);
			C1Button c1Button = this.o0oOO._o0000.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oOO._o0000. = A_0;
			c1Button = this.o0oOO._o0000.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x001450D7 File Offset: 0x001432D7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO0.0.;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x001450E0 File Offset: 0x001432E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0_0o._.);
			C1Button c1Button = this.oOO0.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOO0.0. = A_0;
			c1Button = this.oOO0.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x00145123 File Offset: 0x00143323
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.0o0OOO.;
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0014512C File Offset: 0x0014332C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_O0.oO0O_oOO.);
			C1Button c1Button = this.o_.0o0OOO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.0o0OOO. = A_0;
			c1Button = this.o_.0o0OOO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x0014516F File Offset: 0x0014336F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0o_oO.__oo__.;
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x00145178 File Offset: 0x00143378
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0_Oo._.);
			C1Button o_0o_oO.__oo__. = this.O_0o_oO.__oo__.;
			if (o_0o_oO.__oo__. != null)
			{
				o_0o_oO.__oo__..Click -= value;
			}
			this.O_0o_oO.__oo__. = A_0;
			o_0o_oO.__oo__. = this.O_0o_oO.__oo__.;
			if (o_0o_oO.__oo__. != null)
			{
				o_0o_oO.__oo__..Click += value;
			}
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x001451BB File Offset: 0x001433BB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0oOO._o0000.;
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x001451C3 File Offset: 0x001433C3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0oOO._o0000. = A_0;
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x001451CC File Offset: 0x001433CC
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o0oOO._o0000.;
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x001451D4 File Offset: 0x001433D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o0oOO._o0000. = A_0;
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x001451E0 File Offset: 0x001433E0
		public O\u3002\u3000\u3000\u3002(DataTable A_0)
		{
			base.Load += this.O_000Oo.o_.;
			base.FormClosed += this.o.OooOo_O0___0.;
			this.oooO__O.o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oooO__O.o.().Styles.SelectedColumnHeader.Clear();
			this.oooO__O.o.().Styles.Alternate.Clear();
			this.oooO__O.o.().Styles.Focus.Clear();
			this.oooO__O.o.().Styles.Focus.MergeWith(this.oooO__O.o.().Styles.Normal);
			this.oooO__O.o.().FocusRect = FocusRectEnum.Solid;
			this.o_o.0o__O_0oO. = A_0;
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x001452AC File Offset: 0x001434AC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.oooO__O.o.();
			c1FlexGrid.Rows.Count = c1FlexGrid.Rows.Count + 1;
			c1FlexGrid.Row = c1FlexGrid.Rows.Count - 1;
			c1FlexGrid[c1FlexGrid.Row, 1] = 0;
			c1FlexGrid.Focus();
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x00145307 File Offset: 0x00143507
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oooO__O.o.().Row > 0)
			{
				this.oooO__O.o.().Rows.Remove(this.oooO__O.o.().Row);
			}
			this.oooO__O.o.().Focus();
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x00145340 File Offset: 0x00143540
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			DataRow dataRow = null;
			try
			{
				foreach (object obj in this.o_o.0o__O_0oO..Rows)
				{
					DataRow dataRow2 = (DataRow)obj;
					if (Conversions.ToInteger(dataRow2["Type"]) == 7)
					{
						dataRow = dataRow2;
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (dataRow != null)
			{
				string text = dataRow["Config"].ToString();
				if (text.StartsWith("{") & text.EndsWith("}"))
				{
					this.oooO__O.o.().Checked = false;
					text = text.Trim(new char[]
					{
						'{',
						'}'
					});
				}
				foreach (string item in text.Split(new char[]
				{
					'\r'
				}))
				{
					this.oooO__O.o.().AddItem(item);
				}
			}
			this.oooO__O.o.().Col = 0;
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add(0, "字符型");
			listDictionary.Add(1, "数值型");
			listDictionary.Add(2, "日期型");
			listDictionary.Add(3, "逻辑型");
			listDictionary.Add(4, "密码型");
			this.oooO__O.o.().Cols[1].DataMap = listDictionary;
			this.oooO__O.o.().Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x001454DC File Offset: 0x001436DC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oooO__O.o.().Editor != null)
			{
				this.oooO__O.o.().FinishEditing(true);
			}
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x00145500 File Offset: 0x00143700
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num6;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataRow dataRow = null;
				IL_0B:
				num2 = 3;
				IEnumerator enumerator = this.o_o.0o__O_0oO..Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow2 = (DataRow)obj;
					IL_2F:
					num2 = 4;
					if (Conversions.ToInteger(dataRow2["Type"]) == 7)
					{
						IL_45:
						num2 = 5;
						dataRow = dataRow2;
						break;
					}
					IL_4C:
					num2 = 7;
				}
				IL_57:
				num2 = 8;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_6E:
				num2 = 9;
				this.oooO__O.o.().BeginUpdate();
				IL_7C:
				num2 = 10;
				if (dataRow != null)
				{
					goto IL_CC;
				}
				IL_82:
				num2 = 11;
				dataRow = this.o_o.0o__O_0oO..NewRow();
				IL_91:
				num2 = 12;
				dataRow["Name"] = "AttatchInfo";
				IL_A4:
				num2 = 13;
				dataRow["Type"] = UserTypeEnum.AttatchInfo;
				IL_B8:
				num2 = 14;
				this.o_o.0o__O_0oO..Rows.Add(dataRow);
				IL_CC:
				num2 = 15;
				if (this.oooO__O.o.().Rows.Count != 1)
				{
					goto IL_FA;
				}
				IL_E2:
				num2 = 16;
				dataRow["Config"] = "";
				goto IL_29A;
				IL_FA:
				num2 = 18;
				string text = "";
				IL_104:
				num2 = 19;
				int num3 = this.oooO__O.o.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_123:
					num2 = 20;
					if (this.oooO__O.o.().Rows[i][0] == null || Operators.CompareString(this.oooO__O.o.().Rows[i][0].ToString(), "", true) == 0)
					{
						IL_16A:
						num2 = 21;
						MessageBox.Show("请输入信息名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						IL_180:
						num2 = 22;
						this.oooO__O.o.().EndUpdate();
						goto IL_2B3;
					}
					IL_193:
					num2 = 25;
					if (Operators.CompareString(text, "", true) > 0)
					{
						IL_1A6:
						num2 = 26;
						text += "\r";
					}
					IL_1B7:
					num2 = 27;
					string text2 = "";
					IL_1C1:
					num2 = 28;
					int num4 = this.oooO__O.o.().Cols.Count - 1;
					for (int j = 0; j <= num4; j++)
					{
						IL_1DD:
						num2 = 29;
						if (Operators.CompareString(text2, "", true) > 0)
						{
							IL_1F0:
							num2 = 30;
							text2 += "\t";
						}
						IL_201:
						num2 = 31;
						if (this.oooO__O.o.().GetData(i, j) != null)
						{
							IL_215:
							num2 = 32;
							text2 += this.oooO__O.o.().GetData(i, j).ToString();
						}
						IL_235:
						num2 = 33;
					}
					IL_244:
					num2 = 34;
					text += text2;
					IL_252:
					num2 = 35;
				}
				IL_264:
				num2 = 36;
				if (this.oooO__O.o.().Checked)
				{
					goto IL_28A;
				}
				IL_274:
				num2 = 37;
				text = "{" + text + "}";
				IL_28A:
				num2 = 38;
				dataRow["Config"] = text;
				IL_29A:
				num2 = 39;
				OooOOoOOo.OoO_0_OoO_._.(this.o_o.0o__O_0oO., true);
				IL_2A9:
				num2 = 40;
				base.DialogResult = DialogResult.OK;
				IL_2B3:
				goto IL_3A9;
				IL_2B8:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_36A:
				goto IL_39E;
				IL_36C:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_37C:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_36C;
			}
			IL_39E:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3A9:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003211 RID: 12817 RVA: 0x001458DC File Offset: 0x00143ADC
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.oooO__O.o.();
			if (A_1.Col == 0 && Operators.CompareString(c1FlexGrid.Editor.Text, "", true) > 0)
			{
				int num = c1FlexGrid.Rows.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (i != A_1.Row && c1FlexGrid.GetData(i, 0) != null && Operators.CompareString(c1FlexGrid.GetData(i, 0).ToString(), c1FlexGrid.Editor.Text, true) == 0)
					{
						MessageBox.Show("存在同名项目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						A_1.Cancel = true;
					}
				}
			}
		}

		// Token: 0x06003212 RID: 12818 RVA: 0x0014597D File Offset: 0x00143B7D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400141F RID: 5151
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001420 RID: 5152
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001421 RID: 5153
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001422 RID: 5154
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001423 RID: 5155
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001424 RID: 5156
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001425 RID: 5157
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001426 RID: 5158
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001427 RID: 5159
		private DataTable <<EMPTY_NAME>>;
	}
}
